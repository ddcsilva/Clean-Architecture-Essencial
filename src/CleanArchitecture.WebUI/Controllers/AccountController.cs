using CleanArchitecture.WebUI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitecture.WebUI.Controllers;

[AutoValidateAntiforgeryToken]
[Route("conta")]
public class AccountController(UserManager<IdentityUser> users, SignInManager<IdentityUser> signIn) : Controller
{
    [HttpGet("entrar")]
    public IActionResult Login(string? returnUrl) => Form(false, returnUrl, new Credentials());

    [HttpGet("cadastro")]
    public IActionResult Register(string? returnUrl) => Form(true, returnUrl, new Credentials());

    [HttpPost("entrar")]
    public async Task<IActionResult> Login(Credentials input, string? returnUrl)
    {
        if (ModelState.IsValid)
        {
            var result = await signIn.PasswordSignInAsync(input.Email, input.Password, false, lockoutOnFailure: true);
            if (result.Succeeded)
                return Back(returnUrl);
            ModelState.AddModelError("", result.IsLockedOut
                ? "Muitas tentativas. Tente de novo em alguns minutos."
                : "E-mail ou senha incorretos.");
        }
        return Form(false, returnUrl, input);
    }

    [HttpPost("cadastro")]
    public async Task<IActionResult> Register(Credentials input, string? returnUrl)
    {
        if (ModelState.IsValid)
        {
            var user = new IdentityUser { Email = input.Email, UserName = input.Email };
            var result = await users.CreateAsync(user, input.Password);
            if (result.Succeeded)
            {
                await signIn.SignInAsync(user, isPersistent: false);
                return Back(returnUrl);
            }
            ModelState.AddModelError("", result.Errors.Any(e => e.Code.StartsWith("Password"))
                ? "Confira os requisitos da senha."
                : "Não foi possível cadastrar esse e-mail. Confira os dados ou tente entrar.");
        }
        return Form(true, returnUrl, input);
    }

    [HttpPost("sair")]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();
        return Redirect("/");
    }

    private IActionResult Form(bool register, string? returnUrl, Credentials input)
    {
        ViewData["Register"] = register;
        ViewData["ReturnUrl"] = returnUrl;
        return View("Credentials", input);
    }

    private IActionResult Back(string? url) => LocalRedirect(Url.IsLocalUrl(url) ? url! : "/");

    [Route("/erro")]
    [IgnoreAntiforgeryToken]
    public IActionResult Error() => Problem("Não foi possível processar a solicitação.");
}
