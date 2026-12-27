using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using CleanArchitecture.Application.Queries;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace CleanArchitecture.IntegrationTests;

public sealed class CatalogTests : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"catalog-{Guid.NewGuid():N}.db");
    private readonly WebApplicationFactory<Program> _app;
    private readonly HttpClient _client;

    public CatalogTests()
    {
        _app = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseSetting("ConnectionStrings:DefaultConnection", $"Data Source={_path};Pooling=False;Foreign Keys=True"));
        _client = _app.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        Assert.True(File.Exists(_path));
    }

    [Fact]
    public async Task Catalog_FiltersByStockCategoryAndCode_AndPaginates()
    {
        var html = await _client.GetStringAsync("/");
        Assert.Contains("Fone de ouvido", html);
        var next = await _client.GetFromJsonAsync<ProductPage>("/api/produtos?page=2");
        Assert.Equal(2, next!.Items.Count);
        var low = await _client.GetFromJsonAsync<ProductPage>("/api/produtos?categoryId=2&stock=Low");
        Assert.Equal(7, Assert.Single(low!.Items).Id);
        var camera = await _client.GetFromJsonAsync<ProductPage>("/api/produtos?search=CAMERA");
        Assert.Equal(7, Assert.Single(camera!.Items).Id);
        var code = await _client.GetFromJsonAsync<ProductPage>("/api/produtos?search=%230008");
        Assert.Equal(8, Assert.Single(code!.Items).Id);
    }

    [Fact]
    public async Task AnonymousWrite_RedirectsBrowser_ButApiRequiresBearer()
    {
        var page = await _client.GetAsync("/produtos/novo");
        Assert.Equal(HttpStatusCode.Redirect, page.StatusCode);
        Assert.Contains("/conta/entrar", page.Headers.Location?.ToString());
        var api = await _client.DeleteAsync("/api/produtos/1");
        Assert.Equal(HttpStatusCode.Unauthorized, api.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await _client.PostAsync("/conta/entrar", null)).StatusCode);
    }

    [Fact]
    public async Task AuthenticatedCrud_PersistsPrices_AndProtectsPopulatedCategories()
    {
        await AuthenticateAsync();
        var category = await _client.PostAsJsonAsync("/api/categorias", new { name = "Livros" });
        Assert.Equal(HttpStatusCode.Created, category.StatusCode);
        var categoryId = (await category.Content.ReadFromJsonAsync<CategoryDto>())!.Id;
        var categoryUrl = category.Headers.Location!;
        var product = new { name = "Manual de C#", description = "Livro técnico", price = 39.99m, stock = 7, categoryId };
        var created = await _client.PostAsJsonAsync("/api/produtos", product);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var url = created.Headers.Location!;
        Assert.Equal(HttpStatusCode.Conflict, (await _client.DeleteAsync(categoryUrl)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await _client.PutAsJsonAsync(url, product with { price = 52.50m })).StatusCode);
        Assert.Equal(52.50m, (await _client.GetFromJsonAsync<ProductDto>(url))!.Price);
        Assert.Equal(HttpStatusCode.NoContent, (await _client.DeleteAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync(url)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await _client.DeleteAsync(categoryUrl)).StatusCode);
    }

    [Fact]
    public async Task InvalidChanges_AreRejectedWithoutMutatingTheCatalog()
    {
        await AuthenticateAsync();
        var item = new { name = "Cabo USB", description = "Cabo de 2 metros", price = 25m, stock = 4, categoryId = 2 };
        var negative = await _client.PostAsJsonAsync("/api/produtos", item with { stock = -1 });
        Assert.Equal(HttpStatusCode.BadRequest, negative.StatusCode);
        var orphan = await _client.PostAsJsonAsync("/api/produtos", item with { categoryId = 500 });
        Assert.Equal(HttpStatusCode.Conflict, orphan.StatusCode);
        var duplicate = await _client.PostAsJsonAsync("/api/categorias", new { name = "  ELETRÔNICOS " });
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.DeleteAsync("/api/produtos/999")).StatusCode);
        Assert.Equal(8, (await _client.GetFromJsonAsync<ProductPage>("/api/produtos"))!.Total);
    }

    private async Task AuthenticateAsync()
    {
        var credentials = new { email = "teste@example.org", password = $"Teste!8{Guid.NewGuid():N}" };
        (await _client.PostAsJsonAsync("/api/conta/register", credentials)).EnsureSuccessStatusCode();
        var login = await _client.PostAsJsonAsync("/api/conta/login", credentials);
        login.EnsureSuccessStatusCode();
        var token = (await login.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("accessToken").GetString();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    public void Dispose()
    {
        _client.Dispose();
        _app.Dispose();
        File.Delete(_path);
    }
}
