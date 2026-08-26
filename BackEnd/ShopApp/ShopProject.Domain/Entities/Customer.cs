using ShopProject.Domain.Exceptions;

namespace ShopProject.Domain.Entities
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }
        public decimal Balance { get; set; }
        public bool IsDeleted { get; set; } = false;

        public void DebitBalance(decimal amount)
        {
            if (amount <= 0)
                throw new BadRequestException("Debit amount must be greater than zero.");

            if (Balance < amount)
                throw new BadRequestException($"Customer balance ({Balance:C}) is insufficient for amount ({amount:C}).");

            Balance -= amount;
        }

        public void CreditBalance(decimal amount)
        {
            if (amount <= 0)
                throw new BadRequestException("Credit amount must be greater than zero.");

            Balance += amount;
        }
    }
}
