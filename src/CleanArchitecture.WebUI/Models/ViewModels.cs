using System.ComponentModel.DataAnnotations;
using CleanArchitecture.Application.Queries;

namespace CleanArchitecture.WebUI.Models;

public record CatalogView(ProductPage Results, IReadOnlyList<CategoryDto> Categories, string? Search,
    int? CategoryId, StockFilter? Stock);

public record DeleteView(string Name, string Kind, int Id);

public class Credentials
{
    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Informe a senha.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";
}
