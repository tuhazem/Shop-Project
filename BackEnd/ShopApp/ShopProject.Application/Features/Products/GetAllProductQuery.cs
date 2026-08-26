using MediatR;
using Microsoft.EntityFrameworkCore;
using ShopProject.Application.Common.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ShopProject.Application.Features.Products
{
    public record GetAllProductQuery : IRequest<IEnumerable<ProductShortDto>>;

    public class GetAllProductHandler : IRequestHandler<GetAllProductQuery, IEnumerable<ProductShortDto>>
    {
        private readonly IUnitOfWork _uow;

        public GetAllProductHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IEnumerable<ProductShortDto>> Handle(GetAllProductQuery request, CancellationToken cancellationToken)
        {
            var products = await _uow.Products.GetQueryable()
                .AsNoTracking()
                .OrderBy(p => p.Name)
                .Select(p => new ProductShortDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    Stock = p.Stock
                })
                .ToListAsync(cancellationToken);

            return products;
        }
    }
}
