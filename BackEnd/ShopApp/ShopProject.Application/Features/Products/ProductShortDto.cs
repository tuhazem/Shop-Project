namespace ShopProject.Application.Features.Products
{
    public class ProductShortDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }

    // Retain typo class name as alias for backward compatibility
    public class ProdctShortDTO : ProductShortDto
    {
    }
}
