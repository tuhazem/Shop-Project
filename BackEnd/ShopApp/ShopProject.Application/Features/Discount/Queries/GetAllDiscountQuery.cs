using MediatR;
using Microsoft.EntityFrameworkCore;
using ShopProject.Application.Common.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ShopProject.Application.Features.Discount.Queries
{
    public record GetAllDiscountQuery : IRequest<IEnumerable<DiscountDto>>;

    public class GetAllDiscountQueryHandler : IRequestHandler<GetAllDiscountQuery, IEnumerable<DiscountDto>>
    {
        private readonly IUnitOfWork _uow;

        public GetAllDiscountQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IEnumerable<DiscountDto>> Handle(GetAllDiscountQuery request, CancellationToken cancellationToken)
        {
            var discounts = await _uow.Discount.GetQueryable()
                .AsNoTracking()
                .OrderByDescending(d => d.Id)
                .Select(d => new DiscountDto
                {
                    Id = d.Id,
                    Code = d.Code,
                    Percentage = d.Percentage,
                    ExpiryDate = d.ExpiryDate,
                    IsActive = d.Active,
                    MaxUsageCount = d.MaxUsageCount,
                    CurrentUsageCount = d.CurrentUsageCount
                })
                .ToListAsync(cancellationToken);

            return discounts;
        }
    }
}
