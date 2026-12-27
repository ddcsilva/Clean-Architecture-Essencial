using System.Linq.Expressions;
using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Application.Queries;
using CleanArchitecture.Infra.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Infra.Data;

public sealed class CatalogQueries(ApplicationDbContext db) : ICatalogQueries
{
    private static readonly Expression<Func<Category, CategoryDto>> CategoryProjection =
        c => new CategoryDto(c.Id, c.Name, c.Products.Count);

    private static readonly Expression<Func<Product, ProductDto>> ProductProjection =
        p => new ProductDto(p.Id, p.Name, p.Description, p.Price, p.Stock, p.Image, p.CategoryId, p.Category.Name);

    public async Task<IReadOnlyList<CategoryDto>> CategoriesAsync() =>
        await db.Categories.OrderBy(c => EF.Functions.Collate(c.Name, "PT_BR"))
            .Select(CategoryProjection).ToListAsync();

    public Task<CategoryDto?> CategoryAsync(int id) =>
        db.Categories.Where(c => c.Id == id)
            .Select(CategoryProjection).SingleOrDefaultAsync();

    public Task<ProductDto?> ProductAsync(int id) => db.Products.Where(p => p.Id == id)
        .Select(ProductProjection).SingleOrDefaultAsync();

    public async Task<ProductPage> ProductsAsync(string? search, int? categoryId, StockFilter? stock, int page)
    {
        const int size = 6;
        var query = db.Products.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            int.TryParse(term.TrimStart('#'), out var code);
            query = query.Where(p => ApplicationDbContext.MatchesName(p.Name, term) || p.Id == code);
        }
        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId);
        query = stock switch
        {
            StockFilter.Empty => query.Where(p => p.Stock == 0),
            StockFilter.Low => query.Where(p => p.Stock > 0 && p.Stock <= 5),
            StockFilter.Available => query.Where(p => p.Stock > 5),
            _ => query
        };
        var count = await query.CountAsync();
        page = Math.Clamp(page, 1, Math.Max(1, (count + size - 1) / size));
        var items = await query.OrderByDescending(p => p.Id).Skip((page - 1) * size).Take(size)
            .Select(ProductProjection).ToListAsync();
        return new ProductPage(items, count, page, size);
    }
}
