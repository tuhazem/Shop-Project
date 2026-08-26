using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ShopProject.Application.Common.Interfaces;
using ShopProject.Domain.Entities;
using ShopProject.Domain.Exceptions;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ShopProject.Application.Features.Discount.Commands
{
    public record CreateDiscountCommand(
        string Code, 
        decimal Percentage, 
        DateTime ExpiryDate, 
        int? MaxUsageCount = null
    ) : IRequest<int>;

    public class CreateDiscountCommandValidator : AbstractValidator<CreateDiscountCommand>
    {
        public CreateDiscountCommandValidator(IUnitOfWork uow)
        {
            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Coupon code is required.")
                .MaximumLength(50).WithMessage("Coupon code must be under 50 characters.")
                .MustAsync(async (code, ct) =>
                {
                    var exists = await uow.Discount.GetQueryable().AnyAsync(d => d.Code.ToUpper() == code.Trim().ToUpper(), ct);
                    return !exists;
                }).WithMessage("A discount coupon with this code already exists.");

            RuleFor(x => x.Percentage)
                .GreaterThan(0).WithMessage("Percentage must be greater than 0.")
                .LessThanOrEqualTo(100).WithMessage("Percentage cannot exceed 100%.");

            RuleFor(x => x.ExpiryDate)
                .GreaterThan(DateTime.UtcNow).WithMessage("Expiry date must be in the future.");

            RuleFor(x => x.MaxUsageCount)
                .GreaterThan(0).When(x => x.MaxUsageCount.HasValue)
                .WithMessage("Max usage count must be greater than 0.");
        }
    }

    public class CreateDiscountCommandHandler : IRequestHandler<CreateDiscountCommand, int>
    {
        private readonly IUnitOfWork _uow;

        public CreateDiscountCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<int> Handle(CreateDiscountCommand request, CancellationToken cancellationToken)
        {
            // Normalize percentage: if sent as 15 (for 15%), convert to 0.15
            decimal normalizedPercentage = request.Percentage > 1 ? request.Percentage / 100m : request.Percentage;

            var discount = new Domain.Entities.Discount
            {
                Code = request.Code.Trim().ToUpperInvariant(),
                Percentage = normalizedPercentage,
                ExpiryDate = request.ExpiryDate,
                Active = true,
                MaxUsageCount = request.MaxUsageCount ?? int.MaxValue,
                CurrentUsageCount = 0
            };

            await _uow.Discount.AddAsync(discount, cancellationToken);
            await _uow.CompleteAsync(cancellationToken);

            return discount.Id;
        }
    }
}
