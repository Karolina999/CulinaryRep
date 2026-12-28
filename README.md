# Culinary Planner API

The REST API behind Culinary Planner, a web application for planning meals, sharing recipes and making shopping lists. It is the backend of my engineering thesis (2023).

The web application is in a separate repository: [culinary-front](https://github.com/Karolina999/culinary-front).

## Features

- Endpoints for recipes, meal plans, shopping lists, favourite recipes and reviews
- Login with JWT tokens and passwords hashed with BCrypt
- Recipe ratings calculated from user reviews
- Interactive documentation in Swagger

## Tech stack

- C# and ASP.NET Core 6 Web API
- Entity Framework Core 6 and SQL Server
- AutoMapper
- JWT Bearer authentication and BCrypt
- Swagger (Swashbuckle)

## How it works

- **Repository pattern.** Controllers use interfaces, and the database queries live in separate repositories.
- **Code first.** The database is described with C# classes. Entity Framework Core creates the tables and saves every change as a migration.
- **Separate API models.** AutoMapper turns database models into DTOs, so the shape of the API does not depend on the shape of the tables.
- **Login.** `POST /api/User/SignIn` returns a token in the `jwt` header. It is valid for seven days and is sent back as `Authorization: Bearer <token>`.
- **Access.** Reading recipes is public. Changing data requires signing in, and recipes, plans, shopping lists and reviews can be changed only by their owner.

## Database

```mermaid
erDiagram
    Users ||--o{ Recipes : adds
    Users ||--o{ Planners : has
    Users ||--o{ ShoppingLists : has
    Users ||--o{ UserComments : writes
    Users ||--o{ WatchedRecipes : saves
    Recipes ||--o{ Steps : has
    Recipes ||--o{ ProductFromRecipes : needs
    Recipes ||--o{ UserComments : gets
    Recipes ||--o{ WatchedRecipes : "saved as"
    Recipes ||--o{ PlannerRecipes : "planned as"
    Planners ||--o{ PlannerRecipes : contains
    Planners ||--o{ ProductFromPlanners : contains
    ShoppingLists ||--o{ ProductFromLists : contains
    Ingredients ||--o{ ProductFromRecipes : "used in"
    Ingredients ||--o{ ProductFromPlanners : "used in"
    Ingredients ||--o{ ProductFromLists : "used in"
```

## Getting started

Requires the .NET 6 SDK and SQL Server LocalDB, which comes with Visual Studio on Windows. For another SQL Server, change `ConnectionStrings:SqlServer` in `appsettings.json`.

```bash
cd culinaryApp/culinaryApp
dotnet tool install --global dotnet-ef --version "6.*"
dotnet dev-certs https --trust
dotnet ef database update
dotnet run
```

The API starts at `https://localhost:7193`, the address used by the web application. Swagger is at https://localhost:7193/swagger.

A new database is empty. Add ingredients first, because recipes, plans and shopping lists are built from them. In Swagger, create an account with `POST /api/User`, sign in with `POST /api/User/SignIn`, paste the token from the `jwt` header into Authorize and use `POST /api/Ingredient`.

## Structure

Inside `culinaryApp/culinaryApp`:

- `Controllers` – endpoints, one controller for each resource
- `Interfaces` and `Repository` – database queries
- `Models` and `Configurations` – tables and their settings
- `Data` – database context and migrations
- `Dto` and `Helper` – API models and their mapping
- `Authentication` – creating login tokens
