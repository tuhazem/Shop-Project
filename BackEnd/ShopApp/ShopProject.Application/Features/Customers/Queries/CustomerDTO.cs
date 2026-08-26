namespace ShopProject.Application.Features.Customers.Queries
{
    public class CustomerDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Email { get; set; }
        public decimal Balance { get; set; }
        public bool IsDeleted { get; set; }
    }
}
