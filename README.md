# Skinet

A shop catalogue API. It serves a product list that can be paged, filtered by brand and type, sorted by name or price, and searched by text, plus the single product, brand and type endpoints a storefront needs. It comes with an Angular storefront in `client/` and a seeded database so there is something to look at on the first run.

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
| `client/` | Angular storefront |

The specification pattern is what keeps the querying readable: each list query is a small class in `Core/Specification` that says what to filter, include, order and page, and `SpecificationEvaluator` turns it into the EF Core query.

## Run it

You need SQL Server (the connection string defaults to a local instance with Windows authentication) and, for the client, Node.

```bash
cd API
dotnet run
```

On start the API applies any pending migrations and seeds the catalogue if the table is empty, so there is no separate setup step. The database name and connection string are in `API/appsettings.Development.json`.

```bash
cd client
npm install
npm start        # http://localhost:4200
```

CORS is already open for `http://localhost:4200` and `https://localhost:4200`.

## Built with

- ASP.NET Core Web API
- Entity Framework Core against SQL Server, code-first migrations
- A specification pattern over a generic repository for querying
- Angular and Tailwind CSS for the storefront
