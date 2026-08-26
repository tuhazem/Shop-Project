using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopProject.Application.Common.Interfaces;
using ShopProject.Application.Features.Products;
using System;
using System.Threading.Tasks;

namespace ShopProject.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ActionController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IUnitOfWork _uow;
        private readonly IExcelService _excelService;

        public ActionController(IMediator mediator, IExcelService excelService, IUnitOfWork uow)
        {
            _mediator = mediator;
            _excelService = excelService;
            _uow = uow;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("download-inventory")]
        public async Task<IActionResult> DownloadInventory()
        {
            var products = await _mediator.Send(new GetAllProductQuery());
            var fileContent = _excelService.GenerateProductsReport(products);

            string fileName = $"Inventory_{DateTime.UtcNow:yyyyMMdd_HHmm}.xlsx";
            return File(
                fileContent,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName
            );
        }

        [HttpGet("order-invoice/{orderId:int}")]
        public async Task<IActionResult> DownloadInvoice(int orderId)
        {
            var order = await _uow.Orders.GetQueryable()
                .Include(o => o.Customer)
                .Include(o => o.Discount)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null) return NotFound(new { Message = $"Order with ID {orderId} not found." });

            var pdfFile = _excelService.GeneratePdfInvoice(order);
            return File(pdfFile, "application/pdf", $"Invoice_{orderId}.pdf");
        }
    }
}
