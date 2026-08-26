using MediatR;
using ShopProject.Application.Common.Interfaces;
using ShopProject.Domain.Entities;
using ShopProject.Domain.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace ShopProject.Application.Features.Customers.Commands.Handlers
{
    public class DeleteCustomerHandler : IRequestHandler<DeleteCustomerCommand, bool>
    {
        private readonly IUnitOfWork _uow;

        public DeleteCustomerHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<bool> Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
        {
            var customer = await _uow.Customers.GetByIdAsync(request.Id, cancellationToken);
            if (customer == null || customer.IsDeleted)
            {
                throw new NotFoundException(nameof(Customer), request.Id);
            }

            customer.IsDeleted = true;
            _uow.Customers.Update(customer);
            await _uow.CompleteAsync(cancellationToken);

            return true;
        }
    }
}
