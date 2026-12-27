# Clean Architecture Essencial

[![Build e testes](https://github.com/ddcsilva/Clean-Architecture-Essencial/actions/workflows/ci.yml/badge.svg)](https://github.com/ddcsilva/Clean-Architecture-Essencial/actions/workflows/ci.yml)

Comecei a desenvolver o **Acervo** no curso [Clean Architecture Essencial – ASP.NET Core com C#](https://www.udemy.com/course/clean-architecture-essencial-asp-net-core-com-c/), de José Carlos Macoratti. O catálogo usa **C# e ASP.NET Core MVC** para gerenciar produtos, categorias, preços e estoque. A interface web e a API REST compartilham os mesmos casos de uso e gravam os dados em SQLite com Entity Framework Core.

Nesta versão de portfólio, migrei o projeto do .NET 5 para o .NET 10, preservei as entidades e os testes do curso e completei os fluxos de cadastro.

![Catálogo com busca, filtros por categoria e estoque, preços em reais e ações de edição](docs/catalogo.png)

## Executar localmente

Com o [SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) instalado, use os comandos abaixo.

```bash
git clone https://github.com/ddcsilva/Clean-Architecture-Essencial.git
cd Clean-Architecture-Essencial
dotnet run --project src/CleanArchitecture.WebUI
```

Abra [localhost:5184](http://localhost:5184). Na primeira execução, o EF Core aplica as migrações e cria `src/CleanArchitecture.WebUI/catalogo.db` com três categorias e oito produtos. O arquivo fica fora do Git. Para usar outro caminho, configure `ConnectionStrings__DefaultConnection`.

- **Explorar** · Busque por nome ou código, como `camera` ou `#0008`. Clique no produto para abrir os detalhes.
- **Editar** · Selecione **Entrar → Criar conta**. A aplicação usa ASP.NET Core Identity e não inclui senhas predefinidas.
- **Conferir o estoque** · Produtos com uma a cinco unidades aparecem com estoque baixo. Com zero unidades, aparecem como esgotados.

O cadastro é aberto para demonstração local. Todas as contas podem alterar o mesmo catálogo. Antes de expor a aplicação na internet, restrinja o cadastro e as permissões de escrita.

## Arquitetura

A solução separa consultas e comandos (CQRS) usando um único banco. Na leitura, o EF Core projeta apenas os campos dos DTOs. Na escrita, os comandos usam os repositórios e as regras das entidades.

| Projeto em `src/` | Responsabilidade |
| --- | --- |
| [Domain](src/CleanArchitecture.Domain) | Entidades, validações e contratos dos repositórios |
| [Application](src/CleanArchitecture.Application) | Comandos de cadastro, contratos de consulta e DTOs |
| [Infra.Data](src/CleanArchitecture.Infra.Data) | Consultas, repositórios, mapeamentos, migrações e persistência do Identity |
| [Infra.IoC](src/CleanArchitecture.Infra.IoC) | Registro dos serviços e configuração da infraestrutura |
| [WebUI](src/CleanArchitecture.WebUI) | Controllers MVC e REST, páginas Razor e autenticação |

Um exemplo é a exclusão de uma categoria. O [comando](src/CleanArchitecture.Application/Commands/CatalogCommands.cs) verifica se ainda há produtos vinculados. Se houver, a página orienta o usuário a movê-los e a API retorna HTTP 409. O [mapeamento do relacionamento](src/CleanArchitecture.Infra.Data/EntitiesConfiguration/ProductConfiguration.cs) também impede a exclusão em cascata.

## API REST

Consulte os produtos com estoque baixo pelo terminal.

```bash
curl 'http://localhost:5184/api/produtos?stock=Low'
```

| Recurso | Listar e criar com GET e POST | Consultar, atualizar e excluir com GET, PUT e DELETE |
| --- | --- | --- |
| Produtos | `/api/produtos` | `/api/produtos/{id}` |
| Categorias | `/api/categorias` | `/api/categorias/{id}` |

A listagem de produtos aceita `search`, `categoryId`, `stock` (`Available`, `Low` ou `Empty`) e `page`. Cada página traz até seis produtos.

As consultas são públicas. Para gravar, envie o e-mail e a senha da conta em JSON para `POST /api/conta/login` e use o `accessToken` retornado no cabeçalho `Authorization: Bearer <token>`. O [arquivo de requisições](docs/catalogo.http) inclui exemplos para a extensão REST Client do VS Code. Defina `ACERVO_EMAIL` e `ACERVO_PASSWORD` no ambiente do editor.

## Testes

```bash
dotnet test --configuration Release
```

Os [testes de domínio](tests/CleanArchitecture.Domain.Tests) verificam as regras de produtos e categorias. Os [testes de integração](tests/CleanArchitecture.IntegrationTests) usam bancos SQLite temporários e exercitam o servidor HTTP, a autenticação, os filtros e as operações de escrita. O [GitHub Actions](.github/workflows/ci.yml) executa a suíte a cada push na branch principal e em pull requests.

## Referências

Além da [ementa do curso](https://www.udemy.com/course/clean-architecture-essencial-asp-net-core-com-c/), consultei o [exemplo de CQRS do Macoratti](https://github.com/macoratti/CleanArch_CQRS_MediatR) e a [implementação do curso em vitorpcruz/cleanarchmvc](https://github.com/vitorpcruz/cleanarchmvc) para comparar a divisão das camadas. Esta é uma implementação pessoal do projeto de estudo.
