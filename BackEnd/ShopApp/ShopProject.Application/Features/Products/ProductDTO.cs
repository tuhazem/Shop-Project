namespace ShopProject.Application.Features.Products
{
    public record ProductDTO(
        int Id, 
        string Name, 
        string Description, 
        decimal Price, 
        int CategoryId,
        string CategoryName, 
        int Stock,
        string Barcode
    );
}
