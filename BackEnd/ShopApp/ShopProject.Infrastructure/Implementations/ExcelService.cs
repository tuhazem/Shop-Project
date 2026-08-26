using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ShopProject.Application.Common.Interfaces;
using ShopProject.Application.Features.Products;
using ShopProject.Domain.Entities;
using System;
using System.Collections.Generic;
using System.IO;

namespace ShopProject.Infrastructure.Implementations
{
    public class ExcelService : IExcelService
    {
        public byte[] GenerateProductsReport(IEnumerable<ProductShortDto> products)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Inventory Report");

            worksheet.Cell(1, 1).Value = "Product Name";
            worksheet.Cell(1, 2).Value = "Price (EGP)";
            worksheet.Cell(1, 3).Value = "Quantity In Stock";

            var headerRow = worksheet.Row(1);
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#3f51b5");
            headerRow.Style.Font.FontColor = XLColor.White;

            int currentRow = 2;
            foreach (var item in products)
            {
                worksheet.Cell(currentRow, 1).Value = item.Name;
                worksheet.Cell(currentRow, 2).Value = item.Price;
                worksheet.Cell(currentRow, 3).Value = item.Stock;

                if (item.Stock < 5)
                {
                    worksheet.Cell(currentRow, 3).Style.Font.FontColor = XLColor.Red;
                    worksheet.Cell(currentRow, 3).Style.Font.Bold = true;
                }

                currentRow++;
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        public byte[] GeneratePdfInvoice(Order order)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(1, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header().Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("SHOP APP").FontSize(20).SemiBold().FontColor(Colors.Blue.Medium);
                            col.Item().Text($"Date: {order.OrderDate:yyyy-MM-dd HH:mm} UTC");
                            col.Item().Text($"Invoice #: {order.Id}");
                            if (!string.IsNullOrWhiteSpace(order.Customer?.Name))
                            {
                                col.Item().Text($"Customer: {order.Customer.Name}");
                            }
                        });
                    });

                    page.Content().PaddingVertical(10).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(30);
                            columns.RelativeColumn();
                            columns.ConstantColumn(50);
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellStyle).Text("#");
                            header.Cell().Element(CellStyle).Text("Product");
                            header.Cell().Element(CellStyle).Text("Qty");
                            header.Cell().Element(CellStyle).Text("Price");
                            header.Cell().Element(CellStyle).Text("Total");

                            static IContainer CellStyle(IContainer container) =>
                                container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Black);
                        });

                        int i = 1;
                        foreach (var item in order.OrderItems)
                        {
                            table.Cell().Element(Padding).Text($"{i++}");
                            table.Cell().Element(Padding).Text(item.Product?.Name ?? $"Product #{item.ProductId}");
                            table.Cell().Element(Padding).Text($"{item.Quantity}");
                            table.Cell().Element(Padding).Text($"{item.UnitPrice} EGP");
                            table.Cell().Element(Padding).Text($"{item.Quantity * item.UnitPrice} EGP");

                            static IContainer Padding(IContainer container) => container.PaddingVertical(5);
                        }
                    });

                    page.Footer().Column(col =>
                    {
                        col.Item().AlignCenter().Text("Thank you for shopping with us!").FontSize(10).Italic();
                        if (order.Discount != null)
                        {
                            var rate = order.Discount.Percentage > 1 ? order.Discount.Percentage : order.Discount.Percentage * 100;
                            col.Item().AlignRight().Text($"Discount Applied ({order.Discount.Code}): -{rate}% ({order.DiscountAmount} EGP)").FontColor(Colors.Green.Medium);
                        }
                        col.Item().AlignRight().Text($"Total Paid: {order.TotalPrice} EGP").FontSize(16).Bold();
                    });
                });
            });

            return document.GeneratePdf();
        }
    }
}
