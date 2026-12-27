namespace CleanArchitecture.WebUI.Models;

public static class Illustrations
{
    public static readonly Dictionary<string, string> Options = new()
    {
        ["box"] = "Caixa", ["headphones"] = "Fone", ["camera"] = "Câmera",
        ["journal"] = "Espiral", ["bag"] = "Mochila", ["mouse"] = "Mouse",
        ["bottle"] = "Garrafa", ["notebook"] = "Caderno", ["pen"] = "Caneta"
    };

    public static string File(string? key) => key != null && Options.ContainsKey(key) ? key : "box";
}
