using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopProject.Application.Common.Models;
using ShopProject.Application.Features.Categories;
using ShopProject.Application.Features.Categories.Commands;
using ShopProject.Application.Features.Categories.Queries;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ShopProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CategoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<Result<List<CategoryDTO>>>> GetAll()
        {
            var result = await _mediator.Send(new GetCategoriesQuery());
            return Ok(Result<List<CategoryDTO>>.Success(result));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Result<CategoryDTO>>> GetById(int id)
        {
            var result = await _mediator.Send(new GetCategoryByIdQuery(id));
            return Ok(Result<CategoryDTO>.Success(result));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<Result<int>>> Create([FromBody] CreateCategoryCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(Result<int>.Success(result, "Category created successfully.", 201));
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<Result<bool>>> Update(int id, [FromBody] UpdateCategoryCommand command)
        {
            if (id != command.Id)
            {
                return BadRequest(Result<bool>.Failure("Id in URL does not match Id in request body."));
            }

            var result = await _mediator.Send(command);
            return Ok(Result<bool>.Success(result, "Category updated successfully."));
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Result>> Delete(int id)
        {
            await _mediator.Send(new DeleteCategoryCommand(id));
            return Ok(Result.Success("Category deleted successfully."));
        }
    }
}
