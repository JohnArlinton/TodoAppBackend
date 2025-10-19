# TodoList Backend API

A clean ASP.NET Core 9.0 Web API for managing todo items following simple, maintainable patterns.

## Prerequisites
- .NET 9.0 SDK
- SQL Server (LocalDB works) if you plan to run migrations

## Quick Start

1. Restore dependencies:
   ```bash
   dotnet restore
   ```

2. Apply database migrations (recommended for first run):
   ```bash
   cd src/TodoListBackend.API
   dotnet ef database update
   cd ../..
   ```

3. Run the API:
   ```bash
   dotnet run --project src/TodoListBackend.API
   ```

4. Optional: Run with hot reload during development:
   ```bash
   dotnet watch run --project src/TodoListBackend.API
   ```

- Swagger UI is available at `/swagger` on the printed localhost port.
- URLs are shown in the console when the app starts.

## Running Tests

- Run all test projects:
  ```bash
  dotnet test
  ```

- Run a specific test project:
  ```bash
  dotnet test tests/TodoListBackend.API.Tests/
  dotnet test tests/TodoListBackend.Application.Tests/
  dotnet test tests/TodoListBackend.Domain.Tests/
  dotnet test tests/TodoListBackend.Infrastructure.Tests/
  ```

## Author
John Arlinton