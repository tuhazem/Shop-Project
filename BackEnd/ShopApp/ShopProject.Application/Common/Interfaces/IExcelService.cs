using ShopProject.Application.Features.Products;
using ShopProject.Domain.Entities;
using System.Collections.Generic;

namespace ShopProject.Application.Common.Interfaces
{
    public interface IExcelService
    {
        byte[] GenerateProductsReport(IEnumerable<ProductShortDto> products);
        byte[] GeneratePdfInvoice(Order order);
    }
}
