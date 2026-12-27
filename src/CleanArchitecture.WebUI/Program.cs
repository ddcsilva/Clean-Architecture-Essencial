using CleanArchitecture.Infra.IoC;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Configure a conexão DefaultConnection."));
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("WebWrite", policy => policy
        .AddAuthenticationSchemes(IdentityConstants.ApplicationScheme).RequireAuthenticatedUser())
    .AddPolicy("ApiWrite", policy => policy
        .AddAuthenticationSchemes(IdentityConstants.BearerScheme).RequireAuthenticatedUser());
builder.Services.ConfigureApplicationCookie(options => options.LoginPath = "/conta/entrar");
builder.Services.AddControllersWithViews(options =>
{
    options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor((_, _) => "Confira o valor informado.");
    options.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(_ => "Preencha este campo.");
});

var app = builder.Build();
await app.Services.MigrateCatalogAsync();
app.UseRequestLocalization(new RequestLocalizationOptions()
    .SetDefaultCulture("pt-BR")
    .AddSupportedCultures("pt-BR")
    .AddSupportedUICultures("pt-BR"));
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/erro");
    app.UseHsts();
    app.UseHttpsRedirection();
}
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGroup("/api/conta").MapIdentityApi<IdentityUser>();
app.Run();

public partial class Program;
