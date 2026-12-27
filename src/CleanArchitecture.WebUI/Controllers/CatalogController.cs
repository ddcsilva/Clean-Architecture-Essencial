using CleanArchitecture.Application.Commands;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitecture.WebUI.Controllers;

[Authorize(Policy = "WebWrite")]
[AutoValidateAntiforgeryToken]
public abstract class CatalogController : Controller
{
    protected async Task<IActionResult> SaveAsync(Func<Task> save, Func<Task<IActionResult>> showForm)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await save();
                TempData["Success"] = "Alterações salvas.";
                return RedirectToAction("Index");
            }
            catch (ItemNotFoundException) { return NotFound(); }
            catch (CatalogException exception) { ModelState.AddModelError("", exception.Message); }
        }
        return await showForm();
    }

    protected async Task<IActionResult> RemoveAsync(Func<Task> delete)
    {
        try
        {
            await delete();
            TempData["Success"] = "Registro excluído.";
        }
        catch (ItemNotFoundException) { return NotFound(); }
        catch (CatalogException exception) { TempData["Error"] = exception.Message; }
        return RedirectToAction("Index");
    }
}
