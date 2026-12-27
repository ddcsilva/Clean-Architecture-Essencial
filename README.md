# Clean Architecture Essencial

![C#](https://img.shields.io/badge/C%23-57606A?style=flat)
![.NET 10](https://img.shields.io/badge/.NET%2010-57606A?style=flat)
![SQLite](https://img.shields.io/badge/SQLite-57606A?style=flat)
[![Build and tests](https://github.com/ddcsilva/Clean-Architecture-Essencial/actions/workflows/ci.yml/badge.svg)](https://github.com/ddcsilva/Clean-Architecture-Essencial/actions/workflows/ci.yml)

**Acervo** is a product catalog for tracking stock, updating prices and managing categories. You can find products that need restocking in the ASP.NET Core MVC interface or query the same catalog through the REST API.

[Getting started](#getting-started) · [API usage](#api-usage) · [Technical decisions](#technical-decisions) · [Tests](#tests)

![Acervo showing product search, category and stock filters, prices in Brazilian reais, and edit and delete controls](docs/catalogo.png)

## Features

- Search by name or product code, filter by category and stock level, and open a product to see its details.
- Spot low stock at a glance. **Estoque baixo** means one to five units remain. **Esgotado** means none remain.
- Sign in to create, edit or delete products and categories. Move or remove a category’s products before deleting it.

## Tech stack

| Component | Technology | Role |
| --- | --- | --- |
| Web and API | C#, .NET 10, ASP.NET Core MVC | Render Razor views and serve JSON endpoints |
| Storage | Entity Framework Core, SQLite | Apply migrations, query the catalog and persist changes |
| Accounts | ASP.NET Core Identity | Authenticate browser sessions with cookies and API writes with bearer tokens |
| Tests | xUnit, ASP.NET Core Test Host | Check domain rules and exercise HTTP requests against temporary databases |

<a id="executar-localmente"></a>

## Getting started

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and Git. Run these commands from the directory where you want to clone the project.

```sh
git clone https://github.com/ddcsilva/Clean-Architecture-Essencial.git
cd Clean-Architecture-Essencial
dotnet run --project src/CleanArchitecture.WebUI
```

Open [localhost:5184](http://localhost:5184). On first startup, EF Core applies the migrations and creates `src/CleanArchitecture.WebUI/catalogo.db` with three categories and eight products. Git ignores this file. Set `ConnectionStrings__DefaultConnection` to use a different SQLite connection string.

The interface is in Brazilian Portuguese. Search for `camera` to find **Câmera instantânea** or `#0008` to find **Fone de ouvido**. To edit the catalog, choose **Entrar → Criar conta**. There are no preset passwords.

> **Local demo only.** Anyone can register, and every account can modify the shared catalog. Restrict registration and write access before making the app publicly accessible.

<a id="api-rest"></a>

## API usage

With the app running, open another terminal and request products with low stock.

```sh
curl 'http://localhost:5184/api/produtos?stock=Low'
```

With the sample data, the API returns HTTP 200. The `items` array contains **Câmera instantânea** (4 units) and **Garrafa térmica** (3 units).

| Resource | List or create (`GET`, `POST`) | Read, update or delete (`GET`, `PUT`, `DELETE`) |
| --- | --- | --- |
| Products | `/api/produtos` | `/api/produtos/{id}` |
| Categories | `/api/categorias` | `/api/categorias/{id}` |

The product list accepts `search`, `categoryId`, `stock` (`Available`, `Low` or `Empty`) and `page`. Each page contains up to six products.

Catalog reads are public. To write, send your account’s `email` and `password` as JSON to `POST /api/conta/login`. Use the returned `accessToken` in the `Authorization: Bearer <token>` header.

The [request examples](docs/catalogo.http) cover sign-in and the full product lifecycle. To run them with the REST Client extension for VS Code, set `ACERVO_EMAIL` and `ACERVO_PASSWORD` in the editor’s environment.

<a id="arquitetura"></a>

## Technical decisions

**Separate queries and commands, share one database.** Acervo uses CQRS so that the [read queries](src/CleanArchitecture.Infra.Data/CatalogQueries.cs) can project just the fields the interface and API need. [Write commands](src/CleanArchitecture.Application/Commands/CatalogCommands.cs) use repositories and enforce the same domain rules for both clients.

For example, both clients block the deletion of a category that still contains products. The web interface asks you to move or remove those products first. The API returns HTTP 409. The [foreign key mapping](src/CleanArchitecture.Infra.Data/EntitiesConfiguration/ProductConfiguration.cs) also prevents cascading deletes.

| Project | Responsibility |
| --- | --- |
| [Domain](src/CleanArchitecture.Domain) | Entities, validation rules and repository interfaces |
| [Application](src/CleanArchitecture.Application) | Commands, query contracts and data transfer objects |
| [Infra.Data](src/CleanArchitecture.Infra.Data) | Queries, repositories, mappings, migrations and Identity storage |
| [Infra.IoC](src/CleanArchitecture.Infra.IoC) | Service registration and infrastructure configuration |
| [WebUI](src/CleanArchitecture.WebUI) | MVC and API controllers, Razor views and authentication |

<a id="testes"></a>

## Tests

Run the suite from the repository root.

```sh
dotnet test --configuration Release
```

[Domain tests](tests/CleanArchitecture.Domain.Tests) check product and category rules. [Integration tests](tests/CleanArchitecture.IntegrationTests) use temporary SQLite databases to verify authentication, filtering, pagination and writes through HTTP. [GitHub Actions](.github/workflows/ci.yml) builds the solution and runs the suite on pushes to `main` and on pull requests.

<a id="referências"></a>

## Origin and credits

I started Acervo during José Carlos Macoratti’s [Clean Architecture Essencial – ASP.NET Core com C#](https://www.udemy.com/course/clean-architecture-essencial-asp-net-core-com-c/) course. For this portfolio version, I migrated the project from .NET 5 to .NET 10, retained the original entities and domain tests, and completed the product and category workflows.

I used [Macoratti’s CQRS example](https://github.com/macoratti/CleanArch_CQRS_MediatR) and [vitorpcruz’s implementation of the course project](https://github.com/vitorpcruz/cleanarchmvc) to compare how each project organizes its layers.
