using MediatR;
using Microsoft.EntityFrameworkCore;
using ShopProject.Application.Common.Interfaces;
using ShopProject.Application.Common.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ShopProject.Application.Features.Customers.Queries
{
    public record GetAllCustomersQuery : IRequest<IEnumerable<CustomerDTO>>;

    public record GetCustomersWithPaginationQuery : IRequest<PagedResult<CustomerDTO>>
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SearchTerm { get; set; }
    }

    public class GetAllCustomersQueryHandler : 
        IRequestHandler<GetAllCustomersQuery, IEnumerable<CustomerDTO>>,
        IRequestHandler<GetCustomersWithPaginationQuery, PagedResult<CustomerDTO>>
    {
        private readonly IUnitOfWork _uow;

        public GetAllCustomersQueryHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<IEnumerable<CustomerDTO>> Handle(GetAllCustomersQuery request, CancellationToken cancellationToken)
        {
            var customers = await _uow.Customers.GetQueryable()
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new CustomerDTO
                {
                    Id = c.Id,
                    Name = c.Name,
                    Phone = c.Phone,
                    Email = c.Email,
                    Balance = c.Balance,
                    IsDeleted = c.IsDeleted
                })
                .ToListAsync(cancellationToken);

            return customers;
        }

        public async Task<PagedResult<CustomerDTO>> Handle(GetCustomersWithPaginationQuery request, CancellationToken cancellationToken)
        {
            var query = _uow.Customers.GetQueryable()
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var term = request.SearchTerm.Trim();
                query = query.Where(c => c.Name.Contains(term) || c.Phone.Contains(term) || (c.Email != null && c.Email.Contains(term)));
            }

            query = query.OrderBy(c => c.Name);

            var projectedQuery = query.Select(c => new CustomerDTO
            {
                Id = c.Id,
                Name = c.Name,
                Phone = c.Phone,
                Email = c.Email,
                Balance = c.Balance,
                IsDeleted = c.IsDeleted
            });

            return await PagedResult<CustomerDTO>.CreateAsync(projectedQuery, request.PageIndex, request.PageSize, cancellationToken);
        }
    }
}
