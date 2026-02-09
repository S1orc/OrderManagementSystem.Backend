using AutoMapper;
using OrderManagementSystem.Business.Dtos;
using OrderManagementSystem.Data.Entities;
using OrderManagementSystem.Data.Repositories;
using System.Text.RegularExpressions;

namespace OrderManagementSystem.Business.Services
{
    public interface ICustomerService
    {
        Task<CustomerDto> GetByIdAsync(Guid id);
        Task<CustomerDto> GetByCodeAsync(string code);
        Task<IEnumerable<CustomerDto>> GetAllAsync();
        Task<CustomerDto> CreateAsync(CreateCustomerDto dto);
        Task<CustomerDto> UpdateAsync(Guid id, CreateCustomerDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<CustomerWithOrdersDto> GetCustomerWithOrdersAsync(Guid customerId);
    }

    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CustomerService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CustomerDto> GetByIdAsync(Guid id)
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(id);
            return _mapper.Map<CustomerDto>(customer);
        }

        public async Task<CustomerDto> GetByCodeAsync(string code)
        {
            var customer = await _unitOfWork.Customers.GetByCodeAsync(code);
            return _mapper.Map<CustomerDto>(customer);
        }

        public async Task<IEnumerable<CustomerDto>> GetAllAsync()
        {
            var customers = await _unitOfWork.Customers.GetAllAsync();
            return _mapper.Map<IEnumerable<CustomerDto>>(customers);
        }

        public async Task<CustomerDto> CreateAsync(CreateCustomerDto dto)
        {
            // Валидация формата кода (XXXX-ГГГГ)
            if (!Regex.IsMatch(dto.Code, @"^\d{4}-\d{4}$"))
                throw new ArgumentException("Неверный формат кода. Должен быть XXXX-ГГГГ");

            var existingCustomer = await _unitOfWork.Customers.GetByCodeAsync(dto.Code);
            if (existingCustomer != null)
                throw new InvalidOperationException("Заказчик с таким кодом уже существует");

            var customer = _mapper.Map<Customer>(dto);
            await _unitOfWork.Customers.AddAsync(customer);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<CustomerDto>(customer);
        }

        public async Task<CustomerDto> UpdateAsync(Guid id, CreateCustomerDto dto)
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(id);
            if (customer == null)
                throw new KeyNotFoundException("Заказчик не найден");

            // Проверка формата кода
            if (!Regex.IsMatch(dto.Code, @"^\d{4}-\d{4}$"))
                throw new ArgumentException("Неверный формат кода");

            if (customer.Code != dto.Code)
            {
                var existingCustomer = await _unitOfWork.Customers.GetByCodeAsync(dto.Code);
                if (existingCustomer != null)
                    throw new InvalidOperationException("Заказчик с таким кодом уже существует");
            }

            _mapper.Map(dto, customer);
            _unitOfWork.Customers.Update(customer);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<CustomerDto>(customer);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(id);
            if (customer == null) return false;

            // Проверка на наличие связанных заказов
            var hasOrders = await _unitOfWork.Orders.ExistsAsync(o => o.CustomerId == id);
            if (hasOrders)
                throw new InvalidOperationException("Невозможно удалить заказчика с существующими заказами");

            _unitOfWork.Customers.Remove(customer);
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<CustomerWithOrdersDto> GetCustomerWithOrdersAsync(Guid customerId)
        {
            var customer = await _unitOfWork.Customers.GetCustomerWithOrdersAsync(customerId);
            if (customer == null) return null;

            return _mapper.Map<CustomerWithOrdersDto>(customer);
        }
    }
}