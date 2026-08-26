using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopProject.Application.Common.DTOs;
using ShopProject.Application.Common.Models;
using ShopProject.Application.Features.Dashboard;
using System.Threading.Tasks;

namespace ShopProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AdminController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("dashboard-status")]
        public async Task<ActionResult<Result<DashboardStatsDto>>> GetDashboardStatus()
        {
            var status = await _mediator.Send(new GetDashboardStatsQuery());
            return Ok(Result<DashboardStatsDto>.Success(status));
        }
    }
}
