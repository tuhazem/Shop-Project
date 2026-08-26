using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopProject.Application.Common.Models;
using ShopProject.Application.Features.Customers.Commands;
using ShopProject.Application.Features.Customers.Queries;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ShopProject.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CustomerController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult<Result<int>>> Create([FromBody] CreateCustomerCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(Result<int>.Success(result, "Customer created successfully.", 201));
        }

        [HttpGet("all")]
        public async Task<ActionResult<Result<IEnumerable<CustomerDTO>>>> GetAll()
        {
            var result = await _mediator.Send(new GetAllCustomersQuery());
            return Ok(Result<IEnumerable<CustomerDTO>>.Success(result));
        }

        [HttpGet]
        public async Task<ActionResult<Result<PagedResult<CustomerDTO>>>> GetPaged([FromQuery] GetCustomersWithPaginationQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(Result<PagedResult<CustomerDTO>>.Success(result));
        }

        [HttpGet("search")]
        public async Task<ActionResult<Result<CustomerDTO>>> GetCustomer([FromQuery] int? id, [FromQuery] string? name)
        {
            var query = new GetCustomerByIdOrNameQuery { Id = id, Name = name };
            var result = await _mediator.Send(query);
            return Ok(Result<CustomerDTO>.Success(result));
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<Result<bool>>> Update(int id, [FromBody] UpdateCustomerCommand command)
        {
            if (id != command.Id)
            {
                return BadRequest(Result<bool>.Failure("Id in URL does not match Id in request body."));
            }

            var result = await _mediator.Send(command);
            return Ok(Result<bool>.Success(result, "Customer updated successfully."));
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Result<bool>>> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteCustomerCommand(id));
            return Ok(Result<bool>.Success(result, "Customer deleted successfully."));
        }

        [HttpPost("{id:int}/restore")]
        public async Task<ActionResult<Result<bool>>> Restore(int id)
        {
            var result = await _mediator.Send(new RestoreCustomerCommand(id));
            return Ok(Result<bool>.Success(result, "Customer restored successfully."));
        }
    }
}