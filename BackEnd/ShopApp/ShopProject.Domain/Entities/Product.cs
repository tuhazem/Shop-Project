using ShopProject.Domain.Exceptions;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopProject.Domain.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string Barcode { get; set; } = string.Empty;

        [ForeignKey(nameof(Category))]
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        [Timestamp]
        public byte[] RowVersion { get; set; } = [];

        public void DeductStock(int quantity)
        {
            if (quantity <= 0)
                throw new BadRequestException($"Deduct quantity must be greater than zero. Received: {quantity}");

            if (Stock < quantity)
                throw new InsufficientStockException(Id, Name, quantity, Stock);

            Stock -= quantity;
        }

        public void RestoreStock(int quantity)
        {
            if (quantity <= 0)
                throw new BadRequestException($"Restore quantity must be greater than zero. Received: {quantity}");

            Stock += quantity;
        }

        public void UpdateStock(int newStock)
        {
            if (newStock < 0)
                throw new BadRequestException("Stock cannot be negative.");

            Stock = newStock;
        }

        public void UpdateDetails(string name, string description, decimal price, string barcode, int categoryId)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new BadRequestException("Product name cannot be empty.");

            if (price < 0)
                throw new BadRequestException("Product price cannot be negative.");

            Name = name;
            Description = description ?? string.Empty;
            Price = price;
            Barcode = barcode ?? string.Empty;
            CategoryId = categoryId;
        }
    }
}
