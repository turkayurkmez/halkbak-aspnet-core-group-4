using ECommerce.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController(IOrderService orderService) : ControllerBase
    {
        [HttpPost]
        [Authorize(Policy = "MinimumAge16")]
        public async Task<IActionResult> CreateOrder()
        {
          await  orderService.CreateOrder();
          return Ok();
            
        }
    }
}
