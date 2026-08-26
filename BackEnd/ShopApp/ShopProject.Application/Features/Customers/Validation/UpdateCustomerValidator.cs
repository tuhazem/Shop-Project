using FluentValidation;
using Microsoft.EntityFrameworkCore;
using ShopProject.Application.Common.Interfaces;
using ShopProject.Application.Features.Customers.Commands;
using System.Threading;
using System.Threading.Tasks;

namespace ShopProject.Application.Features.Customers.Validation
{
    public class UpdateCustomerValidator : AbstractValidator<UpdateCustomerCommand>
    {
        private readonly IUnitOfWork _uow;

        public UpdateCustomerValidator(IUnitOfWork uow)
        {
            _uow = uow;

            RuleFor(c => c.Id).GreaterThan(0).WithMessage("Valid Customer Id is required.");

            RuleFor(c => c.Name)
                .NotEmpty().WithMessage("Customer Name is required.")
                .MaximumLength(100).WithMessage("Customer Name should be less than 100 characters.");

            RuleFor(c => c.Email)
                .EmailAddress().When(x => !string.IsNullOrEmpty(x.Email)).WithMessage("Invalid email format.")
                .MustAsync(BeUniqueEmail).WithMessage("This email is already registered to another customer.");

            RuleFor(c => c.Phone)
                .NotEmpty().WithMessage("Customer Phone is required.")
                .Matches(@"^\+?[0-9]{8,15}$").WithMessage("Invalid phone number format.")
                .MustAsync(BeUniquePhone).WithMessage("This phone number is already registered to another customer.");
        }

        private async Task<bool> BeUniquePhone(UpdateCustomerCommand command, string phone, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(phone)) return true;
            return !await _uow.Customers.GetQueryable()
                .AnyAsync(c => c.Phone == phone.Trim() && c.Id != command.Id, ct);
        }

        private async Task<bool> BeUniqueEmail(UpdateCustomerCommand command, string? email, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(email)) return true;
            return !await _uow.Customers.GetQueryable()
                .AnyAsync(c => c.Email == email.Trim() && c.Id != command.Id, ct);
        }
    }
}
