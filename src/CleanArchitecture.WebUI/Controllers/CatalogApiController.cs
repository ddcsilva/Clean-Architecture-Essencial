using CleanArchitecture.Application.Commands;
using CleanArchitecture.Application.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CleanArchitecture.WebUI.Controllers;

[ApiController]
[Route("api")]
[Authorize(Policy = "ApiWrite")]
[CatalogErrors]
public class CatalogApiController(ICatalogQueries queries, CatalogCommands commands) : ControllerBase
{
    [AllowAnonymous, HttpGet("produtos")]
    public Task<ProductPage> Products(string? search, int? categoryId, StockFilter? stock, int page = 1) =>
        queries.ProductsAsync(search, categoryId, stock, page);

    [AllowAnonymous, HttpGet("produtos/{id:int}")]
    public async Task<ActionResult<ProductDto>> Product(int id) =>
        await queries.ProductAsync(id) is { } item ? item : NotFound();

    [HttpPost("produtos")]
    public async Task<IActionResult> CreateProduct(ProductInput input)
    {
        var id = await commands.SaveProductAsync(null, input);
        return CreatedAtAction(nameof(Product), new { id }, await queries.ProductAsync(id));
    }

    [HttpPut("produtos/{id:int}")]
    public async Task<IActionResult> UpdateProduct(int id, ProductInput input)
    {
        await commands.SaveProductAsync(id, input);
        return NoContent();
    }

    [HttpDelete("produtos/{id:int}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        await commands.DeleteProductAsync(id);
        return NoContent();
    }

    [AllowAnonymous, HttpGet("categorias")]
    public Task<IReadOnlyList<CategoryDto>> Categories() => queries.CategoriesAsync();

    [AllowAnonymous, HttpGet("categorias/{id:int}")]
    public async Task<ActionResult<CategoryDto>> Category(int id) =>
        await queries.CategoryAsync(id) is { } item ? item : NotFound();

    [HttpPost("categorias")]
    public async Task<IActionResult> CreateCategory(CategoryInput input)
    {
        var id = await commands.SaveCategoryAsync(null, input);
        return CreatedAtAction(nameof(Category), new { id }, await queries.CategoryAsync(id));
    }

    [HttpPut("categorias/{id:int}")]
    public async Task<IActionResult> UpdateCategory(int id, CategoryInput input)
    {
        await commands.SaveCategoryAsync(id, input);
        return NoContent();
    }

    [HttpDelete("categorias/{id:int}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        await commands.DeleteCategoryAsync(id);
        return NoContent();
    }
}

public sealed class CatalogErrorsAttribute : ExceptionFilterAttribute
{
    public override void OnException(ExceptionContext context)
    {
        if (context.Exception is CatalogException error)
        {
            var status = error is ItemNotFoundException ? 404 : 409;
            context.Result = new ObjectResult(new ProblemDetails { Detail = error.Message, Status = status })
            {
                StatusCode = status
            };
            context.ExceptionHandled = true;
        }
    }
}
