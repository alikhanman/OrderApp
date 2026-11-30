using Microsoft.AspNetCore.Mvc;
using OrderApp.Server.Services;
public record PlaceOrderRequest(string Email);
namespace OrderApp.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly OrderService _orderService;

        public OrdersController(OrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        public IActionResult Place([FromBody] PlaceOrderRequest request)
        {
            try
            {
                _orderService.PlaceOrder(request.Email);
                return Ok(new { message = "Order placed", request.Email });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
