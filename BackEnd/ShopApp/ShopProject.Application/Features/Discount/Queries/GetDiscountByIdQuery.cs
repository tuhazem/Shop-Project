using MediatR;
using ShopProject.Application.Common.Interfaces;
using ShopProject.Domain.Entities;
using ShopProject.Domain.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace ShopProject.Application.Features.Discount.Queries
{
    public record GetDiscountByIdQuery(int Id) : IRequest<DiscountDto>;

    public class GetDiscountByIdQueryHandler : IRequestHandler<GetDiscountByIdQuery, DiscountDto>
    {
        private readonly IUnitOfWork _uow;

        public GetDiscountByIdQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<DiscountDto> Handle(GetDiscountByIdQuery request, CancellationToken cancellationToken)
        {
            var discount = await _uow.Discount.GetByIdAsync(request.Id, cancellationToken);
            if (discount == null)
            {
                throw new NotFoundException(nameof(Discount), request.Id);
            }

            return new DiscountDto
            {
                Id = discount.Id,
                Code = discount.Code,
                Percentage = discount.Percentage,
                ExpiryDate = discount.ExpiryDate,
                IsActive = discount.Active,
                MaxUsageCount = discount.MaxUsageCount,
                CurrentUsageCount = discount.CurrentUsageCount
            };
        }
    }
}
