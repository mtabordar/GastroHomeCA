# GastroHomeCA

A Clean Architecture web application for product management and shopping trip tracking, built with ASP.NET Core Minimal APIs, React, and SQLite.

## Tech Stack

- **Backend:** ASP.NET Core 10.0, Minimal APIs, Entity Framework Core (SQLite), MediatR (CQRS), FluentValidation, .NET Aspire (orchestration)
- **Frontend:** React 19, Vite, NSwag (Auto-generated API client), ESLint 9
- **Architecture:** Clean Architecture / Onion Architecture
- **API Documentation:** Scalar (OpenAPI/Swagger)

## Getting Started

### Prerequisites

- .NET 10.0 SDK (see `global.json`)
- Node.js 18+ (for the React client)
- Git

### Installation

```bash
# Restore dependencies
dotnet restore

# Build the solution
dotnet build

# Run the application
dotnet run --project src/AppHost
```

The Aspire dashboard will open automatically in your browser.

### Running the Client

```bash
cd src/Web/ClientApp
npm install
npm run dev
```

## Current Features

- **Product Management:** CRUD operations for products (create, edit, delete) with barcode support and duplicate barcode validation
- **API Documentation:** Scalar OpenAPI UI at `/scalar`

## Planned Features

- **Shopping Lists:** Create shopping lists, add products, mark as purchased (scaffolded in `src/Application/ShoppingLists`, not yet implemented)
- Price history, shopping trips, purchase history, smart recommendations (see [docs/Plan.md](docs/Plan.md))

## References

- [Clean Architecture Website](https://cleanarchitecture.jasontaylor.dev)
- [Clean.Architecture.Solution.Template](https://github.com/jasontaylordev/CleanArchitecture)
- [ASP.NET Core Minimal APIs](https://learn.microsoft.com/en-us/aspnet/core/tutorials/minimal-apis)
- [MediatR Documentation](https://github.com/jasontaylordev/MediatR)
- [FluentValidation](https://fluentvalidation.net/)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)

## Contributing

For detailed architecture, design patterns, coding standards, and commands, see [Agents.md](Agents.md).

---

*Last Updated: Current Session*
