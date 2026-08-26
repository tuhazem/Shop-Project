using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ShopProject.Application.Common.Interfaces;
using ShopProject.Domain.Entities;
using ShopProject.Domain.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace ShopProject.Application.Features.Products.Commands
{
    public record UpdateProductCommand : IRequest<bool>
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public decimal Price { get; init; }
        public int CategoryId { get; init; }
        public int Stock { get; init; }
        public string Barcode { get; init; } = string.Empty;
    }

    public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
    {
        public UpdateProductCommandValidator(IApplicationDbContext context)
        {
            RuleFor(p => p.Id).GreaterThan(0).WithMessage("Valid Product Id is required.");
            RuleFor(p => p.Name).NotEmpty().MaximumLength(100).WithMessage("Product Name is required and must be under 100 characters.");
            RuleFor(p => p.Price).GreaterThan(0).WithMessage("Price must be greater than 0.");
            RuleFor(p => p.Stock).GreaterThanOrEqualTo(0).WithMessage("Stock cannot be negative.");
            RuleFor(p => p.CategoryId).GreaterThan(0).MustAsync((id, ct) => context.Categories.AnyAsync(c => c.Id == id, ct))
                .WithMessage("Valid CategoryId is required.");
        }
    }

    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, bool>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICacheService _cacheService;

        public UpdateProductCommandHandler(IApplicationDbContext context, ICacheService cacheService)
        {
            _context = context;
            _cacheService = cacheService;
        }

        public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var entity = await _context.Products.FindAsync(new object[] { request.Id }, cancellationToken);

            if (entity == null)
            {
                throw new NotFoundException(nameof(Product), request.Id);
            }

            entity.UpdateDetails(request.Name, request.Description, request.Price, request.Barcode, request.CategoryId);
            entity.UpdateStock(request.Stock);

            await _context.SaveChangesAsync(cancellationToken);
            await _cacheService.RemoveByPrefixAsync("products_", cancellationToken);

            return true;
        }
    }
}
