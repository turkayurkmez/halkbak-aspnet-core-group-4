using System.Runtime.InteropServices;
using ECommerce.API.Exceptions;
using ECommerce.API.Options;
using ECommerce.Application;
using ECommerce.Application.Auth;
using ECommerce.Application.Features.Product.Commands;
using ECommerce.Application.Notifications;
using ECommerce.Application.Requests;
using ECommerce.Application.Services;
using ECommerce.Domain;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {

        private readonly ShopOptions shopOptions;
        private readonly IProductService productService;
        private readonly IValidator<CreateProductRequest> createValidator;
        private readonly IMediator mediator;
        public ProductsController(IOptions<ShopOptions> options, IProductService productService, IValidator<CreateProductRequest> validator, IMediator mediator)
        {
            shopOptions = options.Value;
            this.productService = productService;
            this.createValidator = validator;
            this.mediator = mediator;
        }
        //action: Bir isteğin gideceği en son nokta (api için endpoint) - eğer controller kullanılıyorsa - o controller'ın action'udur.
        //bu action, 404, HTML, Json, File döndürebileceğine göre IActionResult bunların hepsini temsil ediyor demektir.
        [HttpGet]
        [Authorize(Policy = "EmailRequired")] //Sadece bu poliçe'ye uyan kişiler ürünleri görebilir.
        public async Task<IActionResult> Get()
        {
            //controller, productService'in ne yaptığını biliyor mu?
            var request = new GetProductsRequest();
            var products = await mediator.Send(request);

            return Ok(products);
        }

        [HttpGet("product-summary")]
        public async Task<IActionResult> GetProjection()
        {
            var products = await productService.GetProductsWithProjection();
            return Ok(products);
        }


        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {

            var product = await productService.GetProductByIdAsync(id) ;

            if (product is null)
            {
                throw new NotFoundException($"Ürün bulunamadı: {id}");
            }
                         
         
            return Ok(product);
        }

        [Authorize( Roles = AppRoles.Admin)]
        [HttpPost("add")]
        public async Task<IActionResult> Create(CreateProductRequest product)
        {
            //Artık mediator.Send() önce behavior'a gönderecek ve hiçbir yazılımcı aşağdaki kodu 
            //endpoint içinde yazmak zorunda kalmayacak.
            // var validation = await createValidator.ValidateAsync(product);
            // if (!validation.IsValid)
            // {
            
            //     return BadRequest(validation.Errors.Select(e=>new {e.PropertyName, e.ErrorMessage}));
            // }
            var created = await mediator.Send(product);
            var productCreated = new ProductCreatedNotification(created.Id, created.Name);
            //DEMO: publish ile bildirim yapıldı.
            await mediator.Publish(productCreated);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);

        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Product product)
        {
            if (id != product.Id)
            {
                return BadRequest(new {message = "Güncelleme talebi hatalı!"});
            }

            if (!await productService.IsExistsAsync(id))
            {
                return NotFound(new { message = $"{id} id'li ürün bulunamadı " });
            }
            await productService.UpdateAsync(product);
            return NoContent();
        }

        [HttpGet("from-category/{id:int}")]
        public async Task<IActionResult> GetByCategory(int id)
        {
            var products = await productService.GetProductsByCategory(id);            
            return Ok(products);
        }

        [HttpGet("info")]
        public IActionResult GetInfo()
        {

            return Ok(shopOptions);
        }
    }
}
