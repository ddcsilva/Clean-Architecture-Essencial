using System.Globalization;
using CleanArchitecture.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Infra.Data.Context;

public class ApplicationDbContext : IdentityDbContext
{
    private static readonly CompareInfo Portuguese = CultureInfo.GetCultureInfo("pt-BR").CompareInfo;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
        // O LOWER nativo do SQLite não cobre as letras acentuadas do português.
        var connection = (SqliteConnection)Database.GetDbConnection();
        connection.CreateFunction<string, string, bool>(nameof(MatchesName), MatchesName, isDeterministic: true);
        connection.CreateCollation("PT_BR", (left, right) => Portuguese.Compare(left, right, CompareOptions.IgnoreCase));
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();

    public static bool MatchesName(string name, string term) =>
        Portuguese.IndexOf(name, term, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.HasDbFunction(typeof(ApplicationDbContext).GetMethod(nameof(MatchesName))!);
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
