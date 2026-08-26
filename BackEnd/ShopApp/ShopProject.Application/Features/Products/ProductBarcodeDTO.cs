namespace ShopProject.Application.Features.Products
{
    public class ProductBarcodeDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string Barcode { get; set; } = string.Empty;
    }
}
