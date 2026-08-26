using AutoMapper;
using MediatR;
using ShopProject.Application.Common.Interfaces;
using ShopProject.Domain.Entities;
using ShopProject.Domain.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace ShopProject.Application.Features.Customers.Commands.Handlers
{
    public class UpdateCustomerHandler : IRequestHandler<UpdateCustomerCommand, bool>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public UpdateCustomerHandler(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<bool> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
        {
            var customer = await _uow.Customers.GetByIdAsync(request.Id, cancellationToken);
            if (customer == null || customer.IsDeleted)
            {
                throw new NotFoundException(nameof(Customer), request.Id);
            }

            _mapper.Map(request, customer);
            _uow.Customers.Update(customer);
            await _uow.CompleteAsync(cancellationToken);

            return true;
        }
    }
}
