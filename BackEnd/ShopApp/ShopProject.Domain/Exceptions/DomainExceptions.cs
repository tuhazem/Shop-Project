using System;

namespace ShopProject.Domain.Exceptions
{
    public class DomainException : Exception
    {
        public DomainException(string message) : base(message) { }
        public DomainException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class NotFoundException : DomainException
    {
        public NotFoundException(string entityName, object key)
            : base($"Entity '{entityName}' with key ({key}) was not found.") { }

        public NotFoundException(string message) : base(message) { }
    }

    public class InsufficientStockException : DomainException
    {
        public int ProductId { get; }
        public string ProductName { get; }
        public int RequestedQuantity { get; }
        public int AvailableStock { get; }

        public InsufficientStockException(int productId, string productName, int requestedQuantity, int availableStock)
            : base($"Product '{productName}' (ID: {productId}) has insufficient stock. Requested: {requestedQuantity}, Available: {availableStock}.")
        {
            ProductId = productId;
            ProductName = productName;
            RequestedQuantity = requestedQuantity;
            AvailableStock = availableStock;
        }
    }

    public class ConcurrencyConflictException : DomainException
    {
        public ConcurrencyConflictException(string message) : base(message) { }
        public ConcurrencyConflictException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class BadRequestException : DomainException
    {
        public BadRequestException(string message) : base(message) { }
    }

    public class ForbiddenAccessException : DomainException
    {
        public ForbiddenAccessException() : base("You do not have permission to access this resource.") { }
        public ForbiddenAccessException(string message) : base(message) { }
    }
}
