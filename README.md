# Task Manager API

A RESTful API for managing tasks, built with **ASP.NET Core**, **Entity Framework Core**, and **Azure SQL Database**. This project is being developed in stages, starting with a clean CRUD foundation and growing into a production-style backend with authentication, testing, and deployment.

![.NET](https://img.shields.io/badge/.NET-11.0-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-512BD4?logo=dotnet&logoColor=white)
![Azure SQL](https://img.shields.io/badge/Azure%20SQL-0078D4?logo=microsoftazure&logoColor=white)
![Status](https://img.shields.io/badge/status-in%20development-orange)

---

## Table of Contents

- [Features](#features)
- [Tech Stack](#tech-stack)
- [Getting Started](#getting-started)
- [Configuration](#configuration)
- [API Endpoints](#api-endpoints)
- [Request and Response Examples](#request-and-response-examples)
- [Project Structure](#project-structure)
- [Roadmap](#roadmap)
- [What I'm Learning](#what-im-learning)
- [Author](#author)

---

## Features

- Full CRUD operations: create, read, update, and delete tasks
- Persistent storage in **Azure SQL Database** using Entity Framework Core
- Database schema managed through EF Core migrations
- Asynchronous data access with `async`/`await`
- Filter tasks by completion status using a query string
- Mark a task as completed or not completed with a single PATCH request
- Input validation with Data Annotations (a missing or empty title returns `400 Bad Request`)
- Correct HTTP status codes, including `201 Created` and `204 No Content`
- Helpful `404 Not Found` messages when a task ID does not exist
- Secrets kept out of source control with .NET User Secrets

---

## Tech Stack

| Area | Technology |
| --- | --- |
| Language | C# |
| Framework | ASP.NET Core Web API (controller-based) |
| ORM | Entity Framework Core |
| Database | Azure SQL Database |
| Validation | Data Annotations |
| API Testing | Postman |
| Version Control | Git and GitHub |

---

## Getting Started

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (11.0 or later)
- The EF Core command-line tool:

  ```bash
  dotnet tool install --global dotnet-ef
  ```

- An **Azure SQL Database** (the [free offer](https://learn.microsoft.com/azure/azure-sql/database/free-offer) works well for development)
- A code editor such as [Visual Studio](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)
- [Postman](https://www.postman.com/downloads/) for testing the endpoints

### Installation

1. **Clone the repository**

   ```bash
   git clone https://github.com/VamoK/TaskManagerAPI.git
   cd TaskManagerAPI/TaskManagerAPI
   ```

   Make sure you are in the folder that contains `TaskManagerAPI.csproj`.

2. **Restore dependencies**

   ```bash
   dotnet restore
   ```

3. **Configure the database connection** (see [Configuration](#configuration) below)

4. **Create the database tables**

   ```bash
   dotnet ef database update
   ```

5. **Run the application**

   ```bash
   dotnet run
   ```

6. **Test the API in Postman.** The terminal shows the URL the app is listening on, for example:

   ```
   https://localhost:7xxx
   ```

   Use that address as the base URL in Postman, for example `https://localhost:7xxx/api/tasks`.

---

## Configuration

The database connection string contains a password, so it is **not** stored in the repository. It is kept in [.NET User Secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) on your own machine.

From the project folder (the one containing `TaskManagerAPI.csproj`), run:

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=tcp:<your-server>.database.windows.net,1433;Initial Catalog=<your-database>;User ID=<your-login>;Password=<your-password>;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"
```

Replace the placeholders with your own Azure SQL details. You can copy the connection string from the **Connection strings** page of your database in the Azure portal.

**Azure notes:**

- Your IP address must be allowed in the SQL server's **Networking** firewall settings, otherwise connections are refused.
- A serverless database may pause when idle, so the first request after a quiet period can be slow. The app retries transient failures automatically.

---

## API Endpoints

Base route: `/api/tasks`

| Method | Endpoint | Description | Responses |
| --- | --- | --- | --- |
| `GET` | `/api/tasks` | Get all tasks | `200 OK` |
| `GET` | `/api/tasks?completed=true` | Get tasks filtered by completion status (`true` or `false`) | `200 OK` |
| `GET` | `/api/tasks/{id}` | Get a single task by ID | `200 OK`, `404 Not Found` |
| `POST` | `/api/tasks` | Create a new task | `201 Created`, `400 Bad Request` |
| `PUT` | `/api/tasks/{id}` | Update a task's title and description | `200 OK`, `400 Bad Request`, `404 Not Found` |
| `PATCH` | `/api/tasks/{id}?completed=true` | Set a task's completion status | `200 OK`, `404 Not Found` |
| `DELETE` | `/api/tasks/{id}` | Delete a task | `204 No Content`, `404 Not Found` |

---

## Request and Response Examples

### Create a task

**Request**

```http
POST /api/tasks
Content-Type: application/json

{
  "title": "Learn Entity Framework Core",
  "description": "Connect the API to Azure SQL"
}
```

**Response** `201 Created`

```json
{
  "id": 1,
  "title": "Learn Entity Framework Core",
  "description": "Connect the API to Azure SQL",
  "isCompleted": false,
  "createdAt": "2026-12-11T18:30:00Z"
}
```

### Filter tasks by status

**Request**

```http
GET /api/tasks?completed=false
```

**Response** `200 OK`

```json
[
  {
    "id": 1,
    "title": "Learn Entity Framework Core",
    "description": "Connect the API to Azure SQL",
    "isCompleted": false,
    "createdAt": "2026-12-11T18:30:00Z"
  }
]
```

### Mark a task as completed

**Request**

```http
PATCH /api/tasks/1?completed=true
```

**Response** `200 OK`

```json
{
  "id": 1,
  "title": "Learn Entity Framework Core",
  "description": "Connect the API to Azure SQL",
  "isCompleted": true,
  "createdAt": "2026-12-11T18:30:00Z"
}
```

### Delete a task

**Request**

```http
DELETE /api/tasks/1
```

**Response** `204 No Content`

### Task not found

**Request**

```http
GET /api/tasks/99
```

**Response** `404 Not Found`

```
Task not found. Please verify the task ID and search again
```

### Validation error

**Request**

```http
POST /api/tasks
Content-Type: application/json

{
  "title": ""
}
```

**Response** `400 Bad Request`

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Title": ["Title is required"]
  }
}
```

---

## Project Structure

```
TaskManagerAPI/
├── Controllers/
│   └── TasksController.cs    # HTTP endpoints for tasks
├── Data/
│   └── AppDbContext.cs       # EF Core database context
├── Migrations/               # EF Core migration history
├── Models/
│   └── TaskItem.cs           # Task entity with validation rules
├── Properties/
│   └── launchSettings.json   # Local run configuration
├── appsettings.json          # Application configuration (no secrets)
├── Program.cs                # Application entry point and service setup
└── TaskManagerAPI.csproj     # Project file
```

---

## Roadmap

- [x] Full CRUD endpoints
- [x] Model validation
- [x] Filter tasks by completion status
- [x] PATCH endpoint to update completion status
- [x] DELETE endpoint
- [x] Return `201 Created` from the POST endpoint
- [x] Entity Framework Core with Azure SQL Database
- [x] Async data access and EF Core migrations
- [ ] Categories with a one-to-many relationship
- [ ] DTOs and a service layer
- [ ] User registration and login with JWT authentication
- [ ] Pagination and sorting
- [ ] Global error handling and structured logging (Serilog)
- [ ] Unit tests with xUnit
- [ ] Docker support
- [ ] CI/CD pipeline with GitHub Actions
- [ ] Cloud deployment (Azure)

---

## What I'm Learning

This project is part of my journey to becoming a full backend developer. Key concepts practised so far:

- How routing works in ASP.NET Core (`[Route]`, `[HttpGet]`, route vs query parameters)
- Why a leading `/` in a route template overrides the controller's base route
- Model binding and automatic validation with `[ApiController]`
- Nullable reference types and how they affect validation
- Choosing the right HTTP status codes for each operation
- Dependency injection and registering services before `builder.Build()`
- Entity Framework Core: `DbContext`, `DbSet`, migrations, and `SaveChangesAsync()`
- Connecting to Azure SQL Database and managing firewall rules
- Keeping secrets out of source control with User Secrets

---

## Author

**Vamokuhle Khumalo**

- GitHub: [@VamoK](https://github.com/VamoK)
- LinkedIn: [Vamokuhle Khumalo](https://linkedin.com/in/vamokuhle-khumalo-4a2004259)
