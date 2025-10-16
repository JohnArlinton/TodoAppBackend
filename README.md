# 📝 TodoList Backend API

<div align="center">

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![Entity Framework](https://img.shields.io/badge/Entity%20Framework-512BD4?style=for-the-badge&logo=microsoft&logoColor=white)
![JWT](https://img.shields.io/badge/JWT-000000?style=for-the-badge&logo=JSON%20web%20tokens&logoColor=white)
![Swagger](https://img.shields.io/badge/Swagger-85EA2D?style=for-the-badge&logo=swagger&logoColor=black)

*A modern, scalable TodoList API built with Clean Architecture principles*

</div>

## 🚀 Overview

TodoList Backend is a robust RESTful API built with **ASP.NET Core 9.0** following **Clean Architecture** and **CQRS** patterns. It provides comprehensive todo management functionality with user authentication, JWT-based security, and a well-structured domain-driven design.

### ✨ Key Features

- 🔐 **JWT Authentication & Authorization** - Secure user registration and login
- 📋 **Complete Todo Management** - Create, read, update, delete todo items
- 👤 **User Management** - User registration with ASP.NET Core Identity
- 🎯 **Priority System** - Low, Medium, High priority levels
- 📅 **Due Date Tracking** - Set and manage due dates for tasks
- 🔍 **Advanced Filtering** - Filter by completion status and priority
- 📊 **Clean Architecture** - Separation of concerns with Domain, Application, Infrastructure layers
- 🧪 **Comprehensive Testing** - Unit and integration tests across all layers
- 📖 **API Documentation** - Interactive Swagger/OpenAPI documentation
- 🏗️ **CQRS Pattern** - Command Query Responsibility Segregation with MediatR

## 🏗️ Architecture

This project follows **Clean Architecture** principles with clear separation of concerns:

```
📁 src/
├── 🎯 TodoListBackend.API/          # Presentation Layer
│   ├── Controllers/                 # API Controllers
│   ├── Common/                      # Common API utilities
│   └── Program.cs                   # Application entry point
├── 🧠 TodoListBackend.Application/  # Application Layer
│   ├── Features/                    # CQRS Commands & Queries
│   ├── DTOs/                        # Data Transfer Objects
│   ├── IRepositories/               # Repository interfaces
│   └── MappingProfile.cs            # AutoMapper configuration
├── 🏛️ TodoListBackend.Domain/       # Domain Layer
│   └── Entities/                    # Domain entities
└── 🔧 TodoListBackend.Infrastructure/ # Infrastructure Layer
    ├── Repositories/                # Repository implementations
    └── ApplicationDbContext.cs      # EF Core DbContext

📁 tests/                            # Test Projects
├── TodoListBackend.API.Tests/
├── TodoListBackend.Application.Tests/
├── TodoListBackend.Domain.Tests/
└── TodoListBackend.Infrastructure.Tests/
```

## 🛠️ Technology Stack

### Core Technologies
- **Framework**: ASP.NET Core 9.0
- **Language**: C# 12
- **Database**: SQL Server with Entity Framework Core 9.0
- **Authentication**: JWT Bearer tokens with ASP.NET Core Identity

### Key Libraries & Packages
- **MediatR** (11.1.0) - CQRS implementation
- **AutoMapper** (12.0.1) - Object-to-object mapping
- **FluentValidation** (12.0.0) - Input validation
- **Swashbuckle.AspNetCore** (9.0.6) - API documentation
- **xUnit** (2.6.1) - Testing framework

## 🚦 Getting Started

### Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (or SQL Server Express)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd TodoListBackend
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Configure application settings**
   
   Update `src/TodoListBackend.API/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=TodoListDb;Trusted_Connection=true;MultipleActiveResultSets=true"
     },
     "JwtSettings": {
       "SecretKey": "your-super-secret-key-here-minimum-32-characters",
       "Issuer": "TodoListBackend",
       "Audience": "TodoListBackend",
       "ExpirationInMinutes": 60
     }
   }
   ```

4. **Set up development environment**
   
   For development, update `src/TodoListBackend.API/appsettings.Development.json`:
   ```json
   {
     "Logging": {
       "LogLevel": {
         "Default": "Information",
         "Microsoft.AspNetCore": "Warning"
       }
     },
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=TodoListDb_Dev;Trusted_Connection=true;MultipleActiveResultSets=true"
     }
   }
   ```

5. **Install Entity Framework tools (if not already installed)**
   ```bash
   dotnet tool install --global dotnet-ef
   ```

6. **Apply database migrations**
   ```bash
   cd src/TodoListBackend.API
   dotnet ef database update
   ```

7. **Run the application**
   ```bash
   dotnet run
   ```
   
   Or for development with hot reload:
   ```bash
   dotnet watch run
   ```

### 🌐 Access Points

The API will be available at:
- **HTTP**: `http://localhost:5210`
- **HTTPS**: `https://localhost:7227`
- **Swagger UI**: `https://localhost:7227/swagger`

### 🔧 Environment Variables

For production deployment, consider using environment variables:

```bash
export ConnectionStrings__DefaultConnection="your-production-connection-string"
export JwtSettings__SecretKey="your-production-secret-key"
export ASPNETCORE_ENVIRONMENT="Production"
```

### 🐳 Docker Support (Optional)

Create a `Dockerfile` in the root directory:
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["src/TodoListBackend.API/TodoListBackend.API.csproj", "src/TodoListBackend.API/"]
RUN dotnet restore "src/TodoListBackend.API/TodoListBackend.API.csproj"
COPY . .
WORKDIR "/src/src/TodoListBackend.API"
RUN dotnet build "TodoListBackend.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "TodoListBackend.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TodoListBackend.API.dll"]
```

## 📚 API Documentation

### 🔐 Authentication Endpoints

#### Register User
```http
POST /api/auth/register
Content-Type: application/json

{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.doe@example.com",
  "password": "SecurePassword123!"
}
```

**Response:**
```json
{
  "success": true,
  "message": "Registration successful",
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "user": {
      "id": "user-guid",
      "firstName": "John",
      "lastName": "Doe",
      "email": "john.doe@example.com"
    }
  }
}
```

#### Login User
```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "john.doe@example.com",
  "password": "SecurePassword123!"
}
```

**Response:**
```json
{
  "success": true,
  "message": "Login successful",
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "user": {
      "id": "user-guid",
      "firstName": "John",
      "lastName": "Doe",
      "email": "john.doe@example.com"
    }
  }
}
```

### 📋 Todo Items Endpoints

#### Get All Todo Items
```http
GET /api/todoitems
Authorization: Bearer {token}

# Optional query parameters:
GET /api/todoitems?isCompleted=false&priority=2
```

**Response:**
```json
{
  "success": true,
  "message": "Success",
  "data": [
    {
      "id": "todo-guid",
      "title": "Complete project documentation",
      "description": "Write comprehensive README and API docs",
      "isCompleted": false,
      "priority": 2,
      "dueDate": "2024-12-31T23:59:59Z",
      "createdAt": "2024-01-15T10:30:00Z",
      "updatedAt": null,
      "completedAt": null
    }
  ]
}
```

#### Get Todo Item by ID
```http
GET /api/todoitems/{id}
Authorization: Bearer {token}
```

#### Create Todo Item
```http
POST /api/todoitems
Authorization: Bearer {token}
Content-Type: application/json

{
  "title": "Complete project documentation",
  "description": "Write comprehensive README and API docs",
  "priority": 2,
  "dueDate": "2024-12-31T23:59:59Z"
}
```

**Response:**
```json
{
  "success": true,
  "message": "Todo item created successfully",
  "data": {
    "id": "new-todo-guid",
    "title": "Complete project documentation",
    "description": "Write comprehensive README and API docs",
    "isCompleted": false,
    "priority": 2,
    "dueDate": "2024-12-31T23:59:59Z",
    "createdAt": "2024-01-15T10:30:00Z",
    "updatedAt": null,
    "completedAt": null
  }
}
```

#### Update Todo Item
```http
PUT /api/todoitems/{id}
Authorization: Bearer {token}
Content-Type: application/json

{
  "title": "Updated title",
  "description": "Updated description",
  "isCompleted": true,
  "priority": 3,
  "dueDate": "2024-12-31T23:59:59Z"
}
```

#### Delete Todo Item
```http
DELETE /api/todoitems/{id}
Authorization: Bearer {token}
```

**Response:**
```json
{
  "success": true,
  "message": "Todo item deleted successfully",
  "data": null
}
```

### 📊 Data Models

#### TodoItem Model
```json
{
  "id": "guid",
  "title": "string (required)",
  "description": "string (optional)",
  "isCompleted": "boolean",
  "priority": "integer (1=Low, 2=Medium, 3=High)",
  "dueDate": "datetime (optional)",
  "createdAt": "datetime",
  "updatedAt": "datetime (optional)",
  "completedAt": "datetime (optional)"
}
```

#### User Model
```json
{
  "id": "string",
  "firstName": "string",
  "lastName": "string",
  "email": "string",
  "createdAt": "datetime",
  "lastLoginAt": "datetime (optional)"
}
```

### 🔍 Query Parameters

| Parameter | Type | Description | Example |
|-----------|------|-------------|---------|
| `isCompleted` | boolean | Filter by completion status | `?isCompleted=false` |
| `priority` | integer | Filter by priority level | `?priority=2` |

### 📝 Usage Examples

#### Complete Workflow Example

1. **Register a new user:**
```bash
curl -X POST "https://localhost:7227/api/auth/register" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "John",
    "lastName": "Doe", 
    "email": "john.doe@example.com",
    "password": "SecurePassword123!"
  }'
```

2. **Login and get token:**
```bash
curl -X POST "https://localhost:7227/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john.doe@example.com",
    "password": "SecurePassword123!"
  }'
```

3. **Create a todo item:**
```bash
curl -X POST "https://localhost:7227/api/todoitems" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Learn ASP.NET Core",
    "description": "Complete the tutorial series",
    "priority": 2,
    "dueDate": "2024-12-31T23:59:59Z"
  }'
```

4. **Get all todo items:**
```bash
curl -X GET "https://localhost:7227/api/todoitems" \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

### 🚨 Error Responses

All endpoints return consistent error responses:

```json
{
  "success": false,
  "message": "Error description",
  "data": null
}
```

Common HTTP status codes:
- `200` - Success
- `400` - Bad Request (validation errors)
- `401` - Unauthorized (invalid/missing token)
- `403` - Forbidden (insufficient permissions)
- `404` - Not Found
- `500` - Internal Server Error

## 🧪 Testing

The project includes comprehensive testing across all layers of the Clean Architecture.

### 🏃‍♂️ Running Tests

**Run all tests:**
```bash
dotnet test
```

**Run tests with detailed output:**
```bash
dotnet test --verbosity normal
```

**Run tests with coverage:**
```bash
dotnet test --collect:"XPlat Code Coverage"
```

**Run specific test project:**
```bash
dotnet test tests/TodoListBackend.API.Tests/
dotnet test tests/TodoListBackend.Application.Tests/
dotnet test tests/TodoListBackend.Domain.Tests/
dotnet test tests/TodoListBackend.Infrastructure.Tests/
```

### 📊 Test Coverage

Generate and view coverage reports:
```bash
# Install report generator tool
dotnet tool install -g dotnet-reportgenerator-globaltool

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"

# Generate HTML report
reportgenerator -reports:"**/coverage.cobertura.xml" -targetdir:"coverage-report" -reporttypes:Html

# Open coverage report
start coverage-report/index.html  # Windows
open coverage-report/index.html   # macOS
```

### 🧪 Test Structure

#### **Unit Tests**
- **Domain Tests**: Test business logic and domain entities
- **Application Tests**: Test CQRS handlers, validators, and services
- **Infrastructure Tests**: Test repository implementations and data access

#### **Integration Tests**
- **API Tests**: Test complete request/response cycles
- **Database Tests**: Test Entity Framework configurations and migrations

### 📝 Test Categories

| Test Project | Purpose | Coverage |
|--------------|---------|----------|
| `TodoListBackend.Domain.Tests` | Domain entities and business rules | Entity validation, business logic |
| `TodoListBackend.Application.Tests` | Application services and CQRS | Commands, queries, validators |
| `TodoListBackend.Infrastructure.Tests` | Data access and external services | Repositories, DbContext |
| `TodoListBackend.API.Tests` | API endpoints and controllers | HTTP requests, authentication |

### 🔧 Test Configuration

The tests use the following frameworks and tools:
- **xUnit** - Primary testing framework
- **Microsoft.AspNetCore.Mvc.Testing** - Integration testing
- **Microsoft.EntityFrameworkCore.InMemory** - In-memory database for testing
- **Moq** - Mocking framework (if used)

### 📋 Writing Tests

#### Example Unit Test
```csharp
[Fact]
public void TodoItem_ShouldSetCreatedAt_WhenCreated()
{
    // Arrange & Act
    var todoItem = new TodoItem();
    
    // Assert
    Assert.NotEqual(default(DateTime), todoItem.CreatedAt);
    Assert.True(todoItem.CreatedAt <= DateTime.UtcNow);
}
```

#### Example Integration Test
```csharp
[Fact]
public async Task GetTodoItems_ShouldReturnUserTodos_WhenAuthenticated()
{
    // Arrange
    var client = _factory.CreateClient();
    var token = await GetAuthTokenAsync();
    client.DefaultRequestHeaders.Authorization = 
        new AuthenticationHeaderValue("Bearer", token);
    
    // Act
    var response = await client.GetAsync("/api/todoitems");
    
    // Assert
    response.EnsureSuccessStatusCode();
    var content = await response.Content.ReadAsStringAsync();
    var result = JsonSerializer.Deserialize<ApiResponse<List<TodoItemDto>>>(content);
    Assert.True(result.Success);
}
```

## 🔧 Development Workflow

### 🚀 Development Environment Setup

1. **Install required tools:**
   ```bash
   # Install .NET 9.0 SDK
   # Install Entity Framework CLI tools
   dotnet tool install --global dotnet-ef
   
   # Install code coverage tools
   dotnet tool install -g dotnet-reportgenerator-globaltool
   ```

2. **IDE Setup:**
   - **Visual Studio 2022** (recommended) with ASP.NET Core workload
   - **VS Code** with C# extension
   - **JetBrains Rider**

### 🔄 Development Process

#### **Feature Development**
1. Create feature branch from `main`
2. Implement feature following Clean Architecture principles
3. Write comprehensive tests
4. Update documentation if needed
5. Submit pull request

#### **Code Quality Standards**
- Follow C# coding conventions
- Maintain test coverage above 80%
- Use meaningful commit messages
- Document public APIs
- Follow SOLID principles

### 🏗️ Build and Deployment

#### **Local Development**
```bash
# Build solution
dotnet build

# Run with hot reload
dotnet watch run --project src/TodoListBackend.API

# Run tests continuously
dotnet watch test
```

#### **Production Build**
```bash
# Build for production
dotnet build --configuration Release

# Publish application
dotnet publish src/TodoListBackend.API --configuration Release --output ./publish

# Run published application
dotnet ./publish/TodoListBackend.API.dll
```

### 🔍 Code Analysis

#### **Static Analysis**
```bash
# Run code analysis
dotnet build --verbosity normal

# Format code
dotnet format

# Security analysis (if configured)
dotnet list package --vulnerable
```

#### **Performance Profiling**
- Use Visual Studio Diagnostic Tools
- Monitor with Application Insights (in production)
- Profile database queries with EF Core logging

### 📦 Package Management

The project uses **Central Package Management** with `Directory.Packages.props`:

```bash
# Add new package
dotnet add package PackageName

# Update packages
dotnet restore

# List packages
dotnet list package
```

### 🔄 Database Migrations

#### **Development Workflow**
```bash
# Add new migration
dotnet ef migrations add MigrationName --project src/TodoListBackend.Infrastructure --startup-project src/TodoListBackend.API

# Update database
dotnet ef database update --project src/TodoListBackend.Infrastructure --startup-project src/TodoListBackend.API

# Remove last migration (if not applied)
dotnet ef migrations remove --project src/TodoListBackend.Infrastructure --startup-project src/TodoListBackend.API

# Generate SQL script
dotnet ef migrations script --project src/TodoListBackend.Infrastructure --startup-project src/TodoListBackend.API
```

### 🐛 Debugging

#### **API Debugging**
- Use Swagger UI at `/swagger` for interactive testing
- Enable detailed logging in `appsettings.Development.json`
- Use Visual Studio debugger or VS Code debugging

#### **Database Debugging**
- Enable EF Core query logging
- Use SQL Server Profiler or Azure Data Studio
- Check migration history: `dotnet ef migrations list`

### 📈 Performance Monitoring

#### **Local Development**
- Use built-in ASP.NET Core logging
- Monitor with dotnet-counters: `dotnet-counters monitor --process-id <PID>`

#### **Production**
- Application Insights integration
- Health checks endpoint
- Custom metrics and telemetry

## 📊 Project Structure Details

### Domain Layer
- **TodoItem**: Core todo entity with properties like Title, Description, Priority, DueDate
- **User**: Extended IdentityUser with additional properties

### Application Layer
- **Commands**: Create, Update, Delete operations
- **Queries**: Read operations with filtering
- **DTOs**: Data transfer objects for API communication
- **Validators**: FluentValidation rules for input validation

### Infrastructure Layer
- **Repositories**: Data access implementations
- **DbContext**: Entity Framework configuration
- **Dependency Injection**: Service registration

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add some amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- Built with [ASP.NET Core](https://docs.microsoft.com/en-us/aspnet/core/)
- Inspired by Clean Architecture principles
- Following CQRS pattern with MediatR

## 👨‍💻 Author

**John Arlinton**

---

<div align="center">
Made with ❤️ using ASP.NET Core 9.0
</div>