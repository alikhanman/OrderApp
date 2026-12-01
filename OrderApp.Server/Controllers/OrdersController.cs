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
        private readonly OrderLookupService _orderLookupService;

        public OrdersController(OrderService orderService, OrderLookupService orderLookupService)
        {
            _orderService = orderService;
            _orderLookupService = orderLookupService;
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

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetSummary(int id, CancellationToken cancellationToken)
        {
            try
            {
                var summary = await _orderLookupService.GetOrderSummaryAsync(id, cancellationToken);
                return Ok(new { summary });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
            catch (ArgumentOutOfRangeException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
