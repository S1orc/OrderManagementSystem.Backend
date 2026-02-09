using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderManagementSystem.Business.Dtos;
using OrderManagementSystem.Business.Services;
using OrderManagementSystem.Data.Enums;
using System.Security.Claims;

namespace OrderManagementSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<IActionResult> GetOrders([FromQuery] OrderStatus? status = null)
        {
            try
            {
                var userId = GetCurrentUserId();

                var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;
                if (!Enum.TryParse<UserRole>(roleClaim, out var userRole))
                    return Forbid();

                IEnumerable<OrderDto> orders;

                if (userRole == UserRole.Manager)
                {
                    // Менеджер видит все заказы
                    orders = status.HasValue
                        ? await _orderService.GetByStatusAsync(status.Value)
                        : await GetAllOrdersForManager();
                }
                else if (userRole == UserRole.Customer)
                {
                    var customerId = GetCurrentCustomerId();
                    if (!customerId.HasValue)
                        return Forbid();

                    orders = await _orderService.GetByCustomerAsync(customerId.Value);

                    if (status.HasValue)
                    {
                        orders = orders.Where(o => o.Status == status.Value);
                    }
                }
                else
                {
                    return Forbid();
                }

                return Ok(orders);
            }
            catch
            {
                return StatusCode(500, new { message = "Внутренняя ошибка сервера" });
            }
        }


        private async Task<IEnumerable<OrderDto>> GetAllOrdersForManager()
        {
            // Получаем заказы по всем статусам
            var allOrders = new List<OrderDto>();

            var newOrders = await _orderService.GetByStatusAsync(OrderStatus.New);
            var inProgressOrders = await _orderService.GetByStatusAsync(OrderStatus.InProgress);
            var completedOrders = await _orderService.GetByStatusAsync(OrderStatus.Completed);

            allOrders.AddRange(newOrders);
            allOrders.AddRange(inProgressOrders);
            allOrders.AddRange(completedOrders);

            return allOrders;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var order = await _orderService.GetByIdAsync(id);
                if (order == null)
                    return NotFound(new { message = "Заказ не найден" });

                // Проверка прав
                var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
                if (userRole == "Customer")
                {
                    var customerId = GetCurrentCustomerId();
                    if (!customerId.HasValue || order.Customer.Id != customerId.Value)
                        return Forbid();
                }

                return Ok(order);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Внутренняя ошибка сервера" });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
        {
            var customerId = GetCurrentCustomerId();
            if (!customerId.HasValue)
                return Unauthorized();

            var order = await _orderService.CreateOrderAsync(dto, customerId.Value);
            return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
        }



        [HttpPost("manager")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> CreateOrderByManager([FromBody] CreateOrderByManagerDto dto)
        {
            try
            {
                if (dto.CustomerId == Guid.Empty)
                    return BadRequest(new { message = "CustomerId обязателен" });

                var order = await _orderService.CreateOrderByManagerAsync(dto);

                return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "Внутренняя ошибка сервера" });
            }
        }


        [HttpPut("{id}/status")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> UpdateOrderStatus(Guid id, [FromBody] UpdateOrderStatusDto statusDto)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (!userId.HasValue)
                    return Unauthorized();

                var order = await _orderService.UpdateOrderStatusAsync(id, statusDto, userId.Value);
                return Ok(order);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Внутренняя ошибка сервера" });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> CancelOrder(Guid id)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (!userId.HasValue)
                    return Unauthorized();

                var result = await _orderService.CancelOrderAsync(id, userId.Value);
                if (!result)
                    return NotFound(new { message = "Заказ не найден" });

                return NoContent();
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Внутренняя ошибка сервера" });
            }
        }

        [HttpDelete("{id}/force")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> DeleteOrder(Guid id)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (!userId.HasValue)
                    return Unauthorized();

                var result = await _orderService.DeleteOrderAsync(id, userId.Value);
                if (!result)
                    return NotFound(new { message = "Заказ не найден" });

                return NoContent();
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Внутренняя ошибка сервера" });
            }
        }

        [HttpGet("number/{orderNumber}")]
        public async Task<IActionResult> GetByNumber(int orderNumber)
        {
            try
            {
                var order = await _orderService.GetByNumberAsync(orderNumber);
                if (order == null)
                    return NotFound(new { message = "Заказ не найден" });

                // Проверка прав
                var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
                if (userRole == "Customer")
                {
                    var customerId = GetCurrentCustomerId();
                    if (!customerId.HasValue || order.Customer.Id != customerId.Value)
                        return Forbid();
                }

                return Ok(order);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Внутренняя ошибка сервера" });
            }
        }

        // Вспомогательные методы
        private Guid? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst("sub") ?? User.FindFirst(ClaimTypes.NameIdentifier);
            return userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId) ? userId : null;
        }

        private Guid? GetCurrentCustomerId()
        {
            var customerIdClaim = User.FindFirst("CustomerId");
            return customerIdClaim != null && Guid.TryParse(customerIdClaim.Value, out var customerId) ? customerId : null;
        }
    }
}