using CleanArchitecture.Application.Commands;
using CleanArchitecture.Application.Queries;
using CleanArchitecture.WebUI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitecture.WebUI.Controllers;

[Route("categorias")]
public class CategoriesController(ICatalogQueries queries, CatalogCommands commands) : CatalogController
{
    [AllowAnonymous, HttpGet]
    public async Task<IActionResult> Index() => View(await queries.CategoriesAsync());

    [HttpGet("nova")]
    public IActionResult Create() => View("Form", new CategoryInput());

    [HttpGet("{id:int}/editar")]
    public async Task<IActionResult> Edit(int id) =>
        await queries.CategoryAsync(id) is { } item
            ? View("Form", new CategoryInput { Name = item.Name }) : NotFound();

    [HttpPost("nova")]
    public Task<IActionResult> Create(CategoryInput input) => Save(null, input);

    [HttpPost("{id:int}/editar")]
    public Task<IActionResult> Edit([FromRoute] int id, CategoryInput input) => Save(id, input);

    private Task<IActionResult> Save(int? id, CategoryInput input) =>
        SaveAsync(() => commands.SaveCategoryAsync(id, input),
            () => Task.FromResult<IActionResult>(View("Form", input)));

    [HttpGet("{id:int}/excluir")]
    public async Task<IActionResult> Delete(int id) =>
        await queries.CategoryAsync(id) is { } item
            ? View(new DeleteView(item.Name, "categoria", id)) : NotFound();

    [HttpPost("{id:int}/excluir")]
    public Task<IActionResult> ConfirmDelete([FromRoute] int id) =>
        RemoveAsync(() => commands.DeleteCategoryAsync(id));
}
