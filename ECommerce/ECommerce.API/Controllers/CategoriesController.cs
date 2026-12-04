using ECommerce.Application.Requests;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryRequest request)
        {
            var response = await mediator.Send(request);
            return CreatedAtAction(nameof(Get),routeValues:new {id= response.Id}, response);
        }

        [HttpGet]
        public async Task<IActionResult> Get(int id)
        {
            return Ok();
        }
    }
}
