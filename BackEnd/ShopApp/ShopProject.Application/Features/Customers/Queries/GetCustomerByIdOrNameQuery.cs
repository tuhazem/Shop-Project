using MediatR;
using Microsoft.EntityFrameworkCore;
using ShopProject.Application.Common.Interfaces;
using ShopProject.Domain.Entities;
using ShopProject.Domain.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace ShopProject.Application.Features.Customers.Queries
{
    public class GetCustomerByIdOrNameQuery : IRequest<CustomerDTO>
    {
        public int? Id { get; set; }
        public string? Name { get; set; }
    }

    public class GetCustomerByIdOrNameHandler : IRequestHandler<GetCustomerByIdOrNameQuery, CustomerDTO>
    {
        private readonly IUnitOfWork _uow;

        public GetCustomerByIdOrNameHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<CustomerDTO> Handle(GetCustomerByIdOrNameQuery request, CancellationToken cancellationToken)
        {
            Customer? customer = null;

            if (request.Id.HasValue)
            {
                customer = await _uow.Customers.GetByIdAsync(request.Id.Value, cancellationToken);
            }
            else if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var name = request.Name.Trim();
                customer = await _uow.Customers.GetQueryable()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.Name.Contains(name), cancellationToken);
            }
            else
            {
                throw new BadRequestException("Either Customer Id or Name must be provided.");
            }

            if (customer == null)
            {
                throw new NotFoundException(nameof(Customer), request.Id.HasValue ? (object)request.Id.Value : (object)request.Name!);
            }

            return new CustomerDTO
            {
                Id = customer.Id,
                Name = customer.Name,
                Phone = customer.Phone,
                Email = customer.Email,
                Balance = customer.Balance,
                IsDeleted = customer.IsDeleted
            };
        }
    }
}
