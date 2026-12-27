using System.ComponentModel.DataAnnotations;
using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.Interfaces;

namespace CleanArchitecture.Application.Commands;

public sealed class CategoryInput
{
    [Required(ErrorMessage = "Informe o nome.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Use entre 3 e 100 caracteres no nome.")]
    public string Name { get; set; } = "";
}

public sealed class ProductInput
{
    [Required(ErrorMessage = "Informe o nome.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Use entre 3 e 100 caracteres no nome.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Informe a descrição.")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "Use entre 5 e 200 caracteres na descrição.")]
    public string Description { get; set; } = "";

    [Required(ErrorMessage = "Informe o preço.")]
    [Range(typeof(decimal), "0", "99999999.99", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "Informe um preço de R$ 0,00 a R$ 99.999.999,99.")]
    public decimal? Price { get; set; }

    [Required(ErrorMessage = "Informe o estoque.")]
    [Range(0, int.MaxValue, ErrorMessage = "O estoque não pode ser negativo.")]
    public int? Stock { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Escolha uma categoria.")]
    public int CategoryId { get; set; }

    [RegularExpression("^[a-z0-9-]{1,40}$", ErrorMessage = "Escolha uma ilustração válida.")]
    public string? Image { get; set; }
}

public class CatalogException(string message) : Exception(message);
public class ItemNotFoundException() : CatalogException("Registro não encontrado.");

public sealed class CatalogCommands(IProductRepository products, ICategoryRepository categories)
{
    public async Task<int> SaveCategoryAsync(int? id, CategoryInput input)
    {
        var name = input.Name.Trim();
        if (name.Length < 3)
            throw new CatalogException("Use pelo menos 3 caracteres no nome.");
        if (await categories.NameExistsAsync(name, id))
            throw new CatalogException("Já existe uma categoria com esse nome.");

        if (id is null)
            return (await categories.CreateAsync(new Category(name))).Id;

        var category = await categories.GetByIdAsync(id.Value) ?? throw new ItemNotFoundException();
        category.Update(name);
        return (await categories.UpdateAsync(category)).Id;
    }

    public async Task DeleteCategoryAsync(int id)
    {
        var category = await categories.GetByIdAsync(id) ?? throw new ItemNotFoundException();
        if (await categories.HasProductsAsync(id))
            throw new CatalogException("Mova ou exclua os produtos desta categoria antes de removê-la.");
        await categories.RemoveAsync(category);
    }

    public async Task<int> SaveProductAsync(int? id, ProductInput input)
    {
        var name = input.Name.Trim();
        var description = input.Description.Trim();
        if (name.Length < 3 || description.Length < 5)
            throw new CatalogException("Use pelo menos 3 caracteres no nome e 5 na descrição.");
        if (input.Price is not decimal price || decimal.Round(price, 2) != price)
            throw new CatalogException("Informe um preço com até duas casas decimais.");
        if (input.Stock is not int stock)
            throw new CatalogException("Informe o estoque.");
        if (await categories.GetByIdAsync(input.CategoryId) is null)
            throw new CatalogException("Escolha uma categoria existente.");

        if (id is null)
        {
            var product = new Product(name, description, price, stock, input.Image) { CategoryId = input.CategoryId };
            return (await products.CreateAsync(product)).Id;
        }

        var existing = await products.GetByIdAsync(id.Value) ?? throw new ItemNotFoundException();
        existing.Update(name, description, price, stock, input.Image, input.CategoryId);
        return (await products.UpdateAsync(existing)).Id;
    }

    public async Task DeleteProductAsync(int id)
    {
        var product = await products.GetByIdAsync(id) ?? throw new ItemNotFoundException();
        await products.RemoveAsync(product);
    }
}
