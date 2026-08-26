using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopProject.Application.Common.Models;
using ShopProject.Application.Features.Products;
using ShopProject.Application.Features.Products.Commands;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ShopProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<Result<PagedResult<ProductDTO>>>> GetAll([FromQuery] GetProductsWithPaginationQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(Result<PagedResult<ProductDTO>>.Success(result));
        }

        [HttpGet("all")]
        public async Task<ActionResult<Result<IEnumerable<ProductShortDto>>>> GetAllSimple()
        {
            var result = await _mediator.Send(new GetAllProductQuery());
            return Ok(Result<IEnumerable<ProductShortDto>>.Success(result));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Result<ProductDTO>>> GetProductById(int id)
        {
            var result = await _mediator.Send(new GetProductByIdQuery(id));
            return Ok(Result<ProductDTO>.Success(result));
        }

        [HttpGet("barcode/{barcode}")]
        public async Task<ActionResult<Result<ProductBarcodeDTO>>> GetProductByBarcode(string barcode)
        {
            var result = await _mediator.Send(new GetProductByBarcodeQuery(barcode));
            return Ok(Result<ProductBarcodeDTO>.Success(result));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<Result<int>>> Create([FromBody] CreateProductCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(Result<int>.Success(result, "Product created successfully.", 201));
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<Result<bool>>> UpdateProductById(int id, [FromBody] UpdateProductCommand command)
        {
            if (id != command.Id)
            {
                return BadRequest(Result<bool>.Failure("Id in URL does not match Id in request body."));
            }

            var result = await _mediator.Send(command);
            return Ok(Result<bool>.Success(result, "Product updated successfully."));
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Result<bool>>> DeleteProduct(int id)
        {
            var result = await _mediator.Send(new DeleteProductCommand(id));
            return Ok(Result<bool>.Success(result, "Product deleted successfully."));
        }
    }
}
