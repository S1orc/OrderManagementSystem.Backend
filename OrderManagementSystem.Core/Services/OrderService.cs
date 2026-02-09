using AutoMapper;
using OrderManagementSystem.Business.Dtos;
using OrderManagementSystem.Data.Entities;
using OrderManagementSystem.Data.Enums;
using OrderManagementSystem.Data.Repositories;

namespace OrderManagementSystem.Business.Services
{
    public interface IOrderService
    {
        Task<OrderDto> GetByIdAsync(Guid id);
        Task<OrderDto> GetByNumberAsync(int orderNumber);
        Task<IEnumerable<OrderDto>> GetByCustomerAsync(Guid customerId);
        Task<IEnumerable<OrderDto>> GetByStatusAsync(OrderStatus status);
        Task<OrderDto> CreateOrderAsync(CreateOrderDto dto, Guid customerId);
        Task<OrderDto> CreateOrderByManagerAsync(CreateOrderByManagerDto dto);
        Task<OrderDto> UpdateOrderStatusAsync(Guid orderId, UpdateOrderStatusDto dto, Guid managerId);
        Task<bool> CancelOrderAsync(Guid orderId, Guid userId);
        Task<bool> DeleteOrderAsync(Guid orderId, Guid userId);
    }

    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public OrderService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<OrderDto> GetByIdAsync(Guid id)
        {
            var order = await _unitOfWork.Orders.GetOrderWithDetailsAsync(id);
            return _mapper.Map<OrderDto>(order);
        }

        public async Task<OrderDto> GetByNumberAsync(int orderNumber)
        {
            var order = await _unitOfWork.Orders.GetOrderByNumberWithDetailsAsync(orderNumber);
            return _mapper.Map<OrderDto>(order);
        }

        public async Task<IEnumerable<OrderDto>> GetByCustomerAsync(Guid customerId)
        {
            var orders = await _unitOfWork.Orders.GetOrdersByCustomerWithDetailsAsync(customerId);
            return _mapper.Map<IEnumerable<OrderDto>>(orders);
        }

        public async Task<IEnumerable<OrderDto>> GetByStatusAsync(OrderStatus status)
        {
            var orders = await _unitOfWork.Orders.GetOrdersByStatusWithDetailsAsync(status);
            return _mapper.Map<IEnumerable<OrderDto>>(orders);
        }

        private async Task<OrderDto> CreateOrderInternalAsync(Guid customerId, List<CreateOrderItemDto> items)
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(customerId);
            if (customer == null)
                throw new KeyNotFoundException("Заказчик не найден");

            if (items == null || !items.Any())
                throw new ArgumentException("Заказ должен содержать хотя бы один товар");

            var orderItems = new List<OrderItem>();
            decimal totalAmount = 0;

            foreach (var itemDto in items)
            {
                var product = await _unitOfWork.Products.GetByIdAsync(itemDto.ProductId);
                if (product == null)
                    throw new KeyNotFoundException($"Товар {itemDto.ProductId} не найден");

                if (itemDto.ItemsCount <= 0)
                    throw new ArgumentException("Количество должно быть больше 0");

                var orderItem = new OrderItem
                {
                    ProductId = product.Id,
                    ItemsCount = itemDto.ItemsCount,
                    ItemPrice = product.Price
                };

                orderItems.Add(orderItem);
                totalAmount += orderItem.ItemsCount * orderItem.ItemPrice;
            }

            if (customer.Discount.HasValue && customer.Discount > 0)
                totalAmount *= (1 - customer.Discount.Value / 100);

            var lastOrderNumber = (await _unitOfWork.Orders.GetAllAsync())
                .OrderByDescending(o => o.OrderNumber)
                .Select(o => o.OrderNumber)
                .FirstOrDefault();

            var order = new Order
            {
                CustomerId = customerId,
                OrderDate = DateTime.UtcNow,
                OrderNumber = lastOrderNumber == 0 ? 1000 : lastOrderNumber + 1,
                Status = OrderStatus.New,
                OrderItems = orderItems
            };

            await _unitOfWork.Orders.AddAsync(order);
            await _unitOfWork.CompleteAsync();

            return await GetByIdAsync(order.Id);
        }

        public async Task<OrderDto> CreateOrderAsync(CreateOrderDto dto, Guid customerId)
        {
            return await CreateOrderInternalAsync(customerId, dto.Items);
        }

        public async Task<OrderDto> CreateOrderByManagerAsync(CreateOrderByManagerDto dto)
        {
            return await CreateOrderInternalAsync(dto.CustomerId, dto.Items);
        }

        public async Task<OrderDto> UpdateOrderStatusAsync(Guid orderId, UpdateOrderStatusDto dto, Guid managerId)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            if (order == null) throw new KeyNotFoundException("Заказ не найден");

            var manager = await _unitOfWork.Users.GetByIdAsync(managerId);
            if (manager?.Role != UserRole.Manager)
                throw new UnauthorizedAccessException("Только менеджер может изменять статус заказа");

            switch (dto.Status)
            {
                case OrderStatus.InProgress:
                    if (order.Status != OrderStatus.New)
                        throw new InvalidOperationException(
                            "Можно подтверждать только заказы со статусом 'Новый'");

                    if (!dto.ShipmentDate.HasValue)
                        throw new ArgumentException(
                            "Для подтверждения заказа должна быть указана дата доставки");

                    if (dto.ShipmentDate.Value <= DateTime.UtcNow)
                        throw new ArgumentException(
                            "Дата доставки должна быть в будущем");

                    order.ShipmentDate = dto.ShipmentDate;
                    break;

                case OrderStatus.Completed:
                    if (order.Status != OrderStatus.InProgress)
                        throw new InvalidOperationException(
                            "Можно завершить только заказы со статусом 'Выполняется'");

                    if (dto.ShipmentDate.HasValue)
                        order.ShipmentDate = dto.ShipmentDate;
                    break;

                default:
                    throw new ArgumentException($"Недопустимый статус: {dto.Status}");
            }

            order.Status = dto.Status;
            _unitOfWork.Orders.Update(order);
            await _unitOfWork.CompleteAsync();

            return await GetByIdAsync(order.Id);
        }

        public async Task<bool> CancelOrderAsync(Guid orderId, Guid userId)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            if (order == null) return false;

            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            bool isOwner = user?.CustomerId == order.CustomerId;
            bool isManager = user?.Role == UserRole.Manager;

            if (!isOwner && !isManager)
                throw new UnauthorizedAccessException("Нет прав для отмены этого заказа");

            if (order.Status == OrderStatus.Completed)
                throw new InvalidOperationException("Нельзя отменить выполненный заказ");

            _unitOfWork.Orders.Remove(order);
            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<bool> DeleteOrderAsync(Guid orderId, Guid userId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user?.Role != UserRole.Manager)
                throw new UnauthorizedAccessException("Только менеджер может удалять заказы");

            return await CancelOrderAsync(orderId, userId);
        }
    }
}