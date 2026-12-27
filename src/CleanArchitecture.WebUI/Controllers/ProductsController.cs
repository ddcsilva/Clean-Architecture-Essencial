using CleanArchitecture.Application.Commands;
using CleanArchitecture.Application.Queries;
using CleanArchitecture.WebUI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitecture.WebUI.Controllers;

[Route("produtos")]
public class ProductsController(ICatalogQueries queries, CatalogCommands commands) : CatalogController
{
    [AllowAnonymous, HttpGet("/")]
    public async Task<IActionResult> Index(string? search, int? categoryId, StockFilter? stock, int page = 1)
    {
        var result = await queries.ProductsAsync(search, categoryId, stock, page);
        return View(new CatalogView(result, await queries.CategoriesAsync(), search, categoryId, stock));
    }

    [AllowAnonymous, HttpGet("{id:int}")]
    public async Task<IActionResult> Details(int id) =>
        await queries.ProductAsync(id) is { } item ? View(item) : NotFound();

    [HttpGet("novo")]
    public Task<IActionResult> Create() => Form(new ProductInput());

    [HttpGet("{id:int}/editar")]
    public async Task<IActionResult> Edit(int id)
    {
        if (await queries.ProductAsync(id) is not { } item)
            return NotFound();
        return await Form(new ProductInput
        {
            Name = item.Name, Description = item.Description, Price = item.Price,
            Stock = item.Stock, Image = item.Image, CategoryId = item.CategoryId
        });
    }

    [HttpPost("novo")]
    public Task<IActionResult> Create(ProductInput input) =>
        SaveAsync(() => commands.SaveProductAsync(null, input), () => Form(input));

    [HttpPost("{id:int}/editar")]
    public Task<IActionResult> Edit([FromRoute] int id, ProductInput input) =>
        SaveAsync(() => commands.SaveProductAsync(id, input), () => Form(input));

    [HttpGet("{id:int}/excluir")]
    public async Task<IActionResult> Delete(int id) =>
        await queries.ProductAsync(id) is { } item
            ? View(new DeleteView(item.Name, "produto", id)) : NotFound();

    [HttpPost("{id:int}/excluir")]
    public Task<IActionResult> ConfirmDelete([FromRoute] int id) =>
        RemoveAsync(() => commands.DeleteProductAsync(id));

    private async Task<IActionResult> Form(ProductInput input)
    {
        ViewData["Categories"] = await queries.CategoriesAsync();
        return View("Form", input);
    }
}
