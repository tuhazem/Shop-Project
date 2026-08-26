using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopProject.Application.Common.Models;
using ShopProject.Application.Features.Discount;
using ShopProject.Application.Features.Discount.Commands;
using ShopProject.Application.Features.Discount.Queries;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ShopProject.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DiscountController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DiscountController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<Result<int>>> CreateDiscount([FromBody] CreateDiscountCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(Result<int>.Success(result, "Discount created successfully.", 201));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<ActionResult<Result<IEnumerable<DiscountDto>>>> GetAllDiscounts()
        {
            var result = await _mediator.Send(new GetAllDiscountQuery());
            return Ok(Result<IEnumerable<DiscountDto>>.Success(result));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Result<DiscountDto>>> GetDiscountById(int id)
        {
            var result = await _mediator.Send(new GetDiscountByIdQuery(id));
            return Ok(Result<DiscountDto>.Success(result));
        }
    }
}
