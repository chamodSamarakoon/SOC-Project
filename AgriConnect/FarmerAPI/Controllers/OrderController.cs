using AgriConnect.Dto;
using FarmerAPI.Repositories.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnect.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderRepository _orderRepository;
        public OrderController(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }
        [HttpGet("GetOrderDetails")]
        public IActionResult GetOrderDetails()
        {
            var orderDetails = _orderRepository.GetOrderDetails();
            return Ok(orderDetails);
        }
        [HttpPost("AddOrder")]
        public IActionResult AddOrder([FromBody] OrderDto orders)
        {
            var result = _orderRepository.AddOrder(orders);
            return Ok(result);
        }
        [HttpPut("UpdateOrder")]
        public IActionResult UpdateOrder([FromBody] OrderUpdateDto order)
        {
            if (order == null || order.OrderID <= 0)
                return BadRequest("Invalid order data.");

            var result = _orderRepository.UpdateOrder(order);
            if (result == "Order not found.")
                return NotFound(result);

            return Ok(result);
        }
    }
}
