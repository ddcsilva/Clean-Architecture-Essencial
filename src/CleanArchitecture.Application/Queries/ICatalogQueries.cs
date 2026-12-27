namespace CleanArchitecture.Application.Queries;

public record CategoryDto(int Id, string Name, int ProductCount);
public record ProductDto(int Id, string Name, string Description, decimal Price, int Stock,
    string? Image, int CategoryId, string CategoryName);

public record ProductPage(IReadOnlyList<ProductDto> Items, int Total, int Page, int PageSize)
{
    public int Pages => Math.Max(1, (int)Math.Ceiling((double)Total / PageSize));
}

public enum StockFilter { Available, Low, Empty }

public interface ICatalogQueries
{
    Task<ProductPage> ProductsAsync(string? search, int? categoryId, StockFilter? stock, int page);
    Task<ProductDto?> ProductAsync(int id);
    Task<IReadOnlyList<CategoryDto>> CategoriesAsync();
    Task<CategoryDto?> CategoryAsync(int id);
}
