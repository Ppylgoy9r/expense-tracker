# TCS SplitWise Generator

ASP.NET Core MVC application for creating shared-expense groups, recording expenses, calculating balances, and generating a settlement plan. Data is stored in PostgreSQL through EF Core and Npgsql. The frontend uses Razor views and vanilla CSS only.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (recommended) or a local PostgreSQL instance
- Optional: a modern browser to open the site

## Install & run locally

### Option 1: Run with Docker Compose (recommended)

1. Start the PostgreSQL container:

   ```bash
   docker compose up -d
   ```

2. Restore and run the app:

   ```bash
   dotnet restore
   dotnet run
   ```

3. Open the application in your browser:

   - `http://localhost:5221`
   - `https://localhost:7221`

### Option 2: Run with a local PostgreSQL server

1. Ensure PostgreSQL is running locally and matches the connection string in `appsettings.json`:

   ```json
   {
     "ConnectionStrings": {
       "Postgres": "Host=localhost;Port=5432;Database=tcs_splitwise_generator;Username=postgres;Password=postgres"
     }
   }
   ```

2. Restore and run the app:

   ```bash
   dotnet restore
   dotnet run
   ```

3. Open the browser at:

   - `http://localhost:5221`
   - `https://localhost:7221`

### Notes

- The app will auto-create the database tables on first startup.
- If you get an HTTPS trust warning, run:

  ```bash
  dotnet dev-certs https --trust
  ```

- If you want to use a different database or credentials, update `appsettings.json` before running.

## Project structure

- `Controllers/` - MVC controllers
- `Data/` - Entity Framework Core database context and seed data
- `Models/` - domain models for groups, members, expenses, and shares
- `Services/` - business logic for settlement generation
- `Views/` - Razor pages for the UI
- `wwwroot/` - static files, CSS, and JavaScript
