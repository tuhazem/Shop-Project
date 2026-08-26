using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ShopProject.Application.Common.Interfaces;
using ShopProject.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace ShopProject.Application.Features.Categories.Commands
{
    public record CreateCategoryCommand : IRequest<int>
    {
        public string Name { get; set; } = string.Empty;
    }

    public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
    {
        public CreateCategoryCommandValidator(IApplicationDbContext context)
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Category Name is required.")
                .MaximumLength(100).WithMessage("Category Name must be under 100 characters.")
                .MustAsync(async (name, ct) =>
                {
                    var exists = await context.Categories.AnyAsync(c => c.Name.ToUpper() == name.Trim().ToUpper(), ct);
                    return !exists;
                }).WithMessage("A category with this name already exists.");
        }
    }

    public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, int>
    {
        private readonly IApplicationDbContext _context;
        private readonly ICacheService _cacheService;

        public CreateCategoryCommandHandler(IApplicationDbContext context, ICacheService cacheService)
        {
            _context = context;
            _cacheService = cacheService;
        }

        public async Task<int> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var entity = new Category
            {
                Name = request.Name.Trim()
            };

            await _context.Categories.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            await _cacheService.RemoveAsync("categories_all", cancellationToken);

            return entity.Id;
        }
    }
}
