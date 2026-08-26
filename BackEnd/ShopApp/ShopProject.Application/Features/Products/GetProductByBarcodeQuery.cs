using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ShopProject.Application.Common.Interfaces;
using ShopProject.Domain.Entities;
using ShopProject.Domain.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace ShopProject.Application.Features.Products
{
    public record GetProductByBarcodeQuery(string Barcode) : IRequest<ProductBarcodeDTO>;

    public class GetProductByBarcodeHandler : IRequestHandler<GetProductByBarcodeQuery, ProductBarcodeDTO>
    {
        private readonly IUnitOfWork _uow;

        public GetProductByBarcodeHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<ProductBarcodeDTO> Handle(GetProductByBarcodeQuery request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Barcode))
            {
                throw new BadRequestException("Barcode must not be empty.");
            }

            var product = await _uow.Products.GetQueryable()
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Barcode == request.Barcode.Trim(), cancellationToken);

            if (product == null)
            {
                throw new NotFoundException(nameof(Product), request.Barcode);
            }

            return new ProductBarcodeDTO
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Stock = product.Stock,
                Barcode = product.Barcode
            };
        }
    }
}
