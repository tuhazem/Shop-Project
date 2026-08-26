using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ShopProject.Application.Common.Interfaces;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ShopProject.Application.Features.Categories.Queries
{
    public record GetCategoriesQuery : IRequest<List<CategoryDTO>>;

    public class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, List<CategoryDTO>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly ICacheService _cacheService;

        public GetCategoriesQueryHandler(IApplicationDbContext context, IMapper mapper, ICacheService cacheService)
        {
            _context = context;
            _mapper = mapper;
            _cacheService = cacheService;
        }

        public async Task<List<CategoryDTO>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
        {
            return await _cacheService.GetOrCreateAsync("categories_all", async () =>
            {
                return await _context.Categories
                    .AsNoTracking()
                    .ProjectTo<CategoryDTO>(_mapper.ConfigurationProvider)
                    .ToListAsync(cancellationToken);
            }, cancellationToken: cancellationToken);
        }
    }
}
