# Skinet

Skinet is an ASP.NET Core API for a shop catalogue. It supports paging, filtering by brand and type, sorting by name or price, and text search. The project also includes single-product, brand, and type endpoints, plus seeded data for SQL Server.

## Endpoints

| Method | Route | What it does |
| --- | --- | --- |
| GET | `/api/products` | Product list. Query: `pageIndex` (1-based, default 1), `pageSize` (default 6, max 50), `brands` and `types` (comma-separated), `sort` (`name` or `price`, `-` prefix for descending), `search` |
| GET | `/api/products/{id}` | One product, or 404 |
| POST | `/api/products` | Create a product |
| PUT | `/api/products/{id}` | Update a product |
| DELETE | `/api/products/{id}` | Delete a product |
| GET | `/api/products/brands` | The distinct brand names |
| GET | `/api/products/types` | The distinct type names |
| GET | `/api/buggy/*` | Deliberate 400/401/404/500 responses for testing the error shape |

Errors come back as a `ProblemDetails` body from a single exception middleware, so a client sees the same JSON shape whichever endpoint failed.

## Layout

| Directory | What lives there |
| --- | --- |
| `Core/` | Entities, repository and specification interfaces, and the specifications that build each query |
| `Infrastructure/` | `StoreContext`, the EF Core migrations, the generic repository, the specification evaluator, and the seed data in `Data/SeedData/products.json` |
| `API/` | The web host, controllers, CORS setup and the exception middleware |

The specification pattern is what keeps the querying readable: each list query is a small class in `Core/Specification` that says what to filter, include, order and page, and `SpecificationEvaluator` turns it into the EF Core query.

## Run it

You need the .NET 11 SDK and SQL Server. The development connection string is in `API/appsettings.Development.json`.

```bash
cd API
dotnet run
```

On start the API applies any pending migrations and seeds the catalogue if the table is empty, so there is no separate setup step. The database name and connection string are in `API/appsettings.Development.json`.

### Run it with Docker

The API and its SQL Server come up together, with nothing else installed:

```bash
cp .env.example .env      # then set SQL_SA_PASSWORD
docker compose up
```

The API answers on <http://localhost:8080> (`/api/products`), and on first start it applies the migrations and seeds the catalogue from `Infrastructure/Data/SeedData/products.json`, which ships inside the image.

The database service is provided by the compose stack; run docker compose up to start it.

## Built with

- ASP.NET Core Web API
- Entity Framework Core against SQL Server, code-first migrations
- A specification pattern over a generic repository for querying
