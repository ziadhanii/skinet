# Skinet

An e-commerce web application built with an ASP.NET Core (.NET 8) backend following Clean Architecture and an Angular 18 frontend.

## Technologies Used

- **Backend:**
  - .NET 8 / ASP.NET Core Web API
  - Entity Framework Core 8 (SQL Server)
- **Frontend:**
  - Angular 18 & TypeScript
  - Angular Material
  - Tailwind CSS
  - RxJS

## Project Structure

- `API/` — ASP.NET Core Web API entry point, controllers, and configuration
- `Core/` — Domain entities, interfaces, and specifications
- `Infrastructure/` — Data access (EF Core DbContext, migrations, seed data) and repository implementations
- `client/` — Angular 18 single-page application

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js](https://nodejs.org/) & npm
- SQL Server

### Backend

```bash
cd API
dotnet restore
dotnet ef database update
dotnet run
```

### Frontend

```bash
cd client
npm install
npm start
```
