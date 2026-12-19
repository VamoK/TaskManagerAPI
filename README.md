# Task Manager API

A secure RESTful API for managing tasks and categories, built with **ASP.NET Core**, **Entity Framework Core**, **Azure SQL Database**, and **JWT authentication**. This project is being developed in stages, starting with a clean CRUD foundation and growing into a production-style backend with per-user data, testing, and deployment.

![.NET](https://img.shields.io/badge/.NET-11.0-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-512BD4?logo=dotnet&logoColor=white)
![Azure SQL](https://img.shields.io/badge/Azure%20SQL-0078D4?logo=microsoftazure&logoColor=white)
![JWT](https://img.shields.io/badge/Auth-JWT-000000?logo=jsonwebtokens&logoColor=white)
![Status](https://img.shields.io/badge/status-in%20development-orange)

---

## Table of Contents

- [Features](#features)
- [Tech Stack](#tech-stack)
- [Architecture](#architecture)
- [Getting Started](#getting-started)
- [Configuration](#configuration)
- [Authentication](#authentication)
- [Data Model](#data-model)
- [API Endpoints](#api-endpoints)
- [Request and Response Examples](#request-and-response-examples)
- [Postman Collection](#postman-collection)
- [Project Structure](#project-structure)
- [Roadmap](#roadmap)
- [What I'm Learning](#what-im-learning)
- [Author](#author)

---

## Features

- **User registration and login** with JWT (JSON Web Token) authentication
- **Secure password storage**: passwords are salted and hashed, never stored in plain text
- Protected endpoints: tasks and categories require a valid token (`401 Unauthorized` without one)
- Full CRUD operations for **tasks** and **categories**
- One-to-many relationship: a category has many tasks, and a task can optionally belong to one category
- **Service layer** that keeps business logic out of the controllers, with interfaces registered through dependency injection
- Persistent storage in **Azure SQL Database** using Entity Framework Core
- Database schema managed through EF Core migrations
- **DTOs** (Data Transfer Objects) separate what clients send and receive from the database entities, which prevents over-posting and circular JSON references
- Asynchronous data access with `async`/`await`
- Filter tasks by completion status using a query string
- Mark a task as completed or not completed with a single PATCH request
- Input validation with Data Annotations (a missing or empty title returns `400 Bad Request`)
- Referential checks: assigning a task to a category that does not exist returns `400 Bad Request`
- Deleting a category keeps its tasks (their category is set to `null`)
- Correct HTTP status codes, including `201 Created`, `204 No Content`, `401 Unauthorized`, and `409 Conflict`
- Secrets (database password and JWT signing key) kept out of source control with .NET User Secrets

---

## Tech Stack

| Area | Technology |
| --- | --- |
| Language | C# |
| Framework | ASP.NET Core Web API (controller-based) |
| ORM | Entity Framework Core |
| Database | Azure SQL Database |
| Authentication | JWT Bearer tokens, ASP.NET Core `PasswordHasher` |
| Validation | Data Annotations |
| API Testing | Postman |
| Version Control | Git and GitHub |

---

## Architecture

The API follows a layered design, so each class has one job:

```
Client (Postman)
      │
      ▼
 Middleware    ← Authentication: reads the JWT and works out who is calling
      │
      ▼
 Controllers   ← HTTP only: read the request, call a service, choose the status code
      │
      ▼
  Services     ← Business logic: validation rules, password hashing, token creation, mapping to DTOs
      │
      ▼
 AppDbContext  ← Data access: Entity Framework Core talking to Azure SQL
```

- **Controllers** never touch the database. They depend on service interfaces (`ITaskService`, `ICategoryService`, `IAuthService`).
- **Services** know nothing about HTTP. They report outcomes through return values (`null`, `bool`, or a `TaskResult`), and the controller turns those into `200`, `400`, `401`, `404`, or `409`.
- Services are registered with `AddScoped`, so one instance is created per request, matching the lifetime of the `DbContext`.
- Because controllers depend on interfaces, services can be replaced with fakes in unit tests.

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

3. **Configure the database connection and JWT key** (see [Configuration](#configuration) below)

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

   Register a user, log in to get a token, and send it as a Bearer token on every other request (see [Authentication](#authentication)).

---

## Configuration

Two values are secrets and are **not** stored in the repository. They are kept in [.NET User Secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) on your own machine:

1. The database connection string (it contains a password)
2. The JWT signing key (anyone who has it could forge tokens)

From the project folder (the one containing `TaskManagerAPI.csproj`), run:

```bash
dotnet user-secrets init

dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=tcp:<your-server>.database.windows.net,1433;Initial Catalog=<your-database>;User ID=<your-login>;Password=<your-password>;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"

dotnet user-secrets set "Jwt:Key" "<a long random string of at least 32 characters>"
```

Replace the placeholders with your own values. You can copy the connection string from the **Connection strings** page of your database in the Azure portal.

The non-secret JWT settings live in `appsettings.json`:

```json
"Jwt": {
  "Issuer": "TaskManagerAPI",
  "Audience": "TaskManagerAPIUsers",
  "ExpiryMinutes": 60
}
```

**Azure notes:**

- Your IP address must be allowed in the SQL server's **Networking** firewall settings, otherwise connections are refused.
- A serverless database may pause when idle, so the first request after a quiet period can be slow. The app retries transient failures automatically.

---

## Authentication

The API uses **JWT bearer authentication**.

1. **Register** with `POST /api/auth/register` (or **log in** with `POST /api/auth/login`). The response contains a token.
2. Send the token in the `Authorization` header of every request to `/api/tasks` and `/api/categories`:

   ```
   Authorization: Bearer <your-token>
   ```

3. Tokens expire after the number of minutes set in `Jwt:ExpiryMinutes` (60 by default). After that, log in again.

**How passwords are handled:** passwords are hashed with ASP.NET Core's `PasswordHasher` (salted, one-way) before being saved. The original password is never stored. Emails are stored in lowercase, a unique database index prevents duplicate accounts, and login returns the same error for a wrong email or a wrong password so the API does not reveal which emails are registered.

---

## Data Model

```
Category (1) ────────< (many) TaskItem

User (accounts for logging in)
```

| Entity | Fields |
| --- | --- |
| **TaskItem** | `Id`, `Title` (required, max 100), `Description`, `IsCompleted`, `CreatedAt`, `CategoryId` (optional) |
| **Category** | `Id`, `Name` (required, max 50) |
| **User** | `Id`, `Email` (required, unique), `PasswordHash`, `CreatedAt` |

Deleting a category does not delete its tasks. Their `CategoryId` is set to `null`.

---

## API Endpoints

### Authentication (public)

Base route: `/api/auth`

| Method | Endpoint | Description | Responses |
| --- | --- | --- | --- |
| `POST` | `/api/auth/register` | Create an account and receive a token | `200 OK`, `400 Bad Request`, `409 Conflict` |
| `POST` | `/api/auth/login` | Log in and receive a token | `200 OK`, `401 Unauthorized` |

### Tasks (requires a token)

Base route: `/api/tasks`

| Method | Endpoint | Description | Responses |
| --- | --- | --- | --- |
| `GET` | `/api/tasks` | Get all tasks (includes category name) | `200 OK`, `401 Unauthorized` |
| `GET` | `/api/tasks?completed=true` | Get tasks filtered by completion status (`true` or `false`) | `200 OK`, `401 Unauthorized` |
| `GET` | `/api/tasks/{id}` | Get a single task by ID | `200 OK`, `401 Unauthorized`, `404 Not Found` |
| `POST` | `/api/tasks` | Create a new task | `201 Created`, `400 Bad Request`, `401 Unauthorized` |
| `PUT` | `/api/tasks/{id}` | Update a task's title, description, and category | `200 OK`, `400 Bad Request`, `401 Unauthorized`, `404 Not Found` |
| `PATCH` | `/api/tasks/{id}?completed=true` | Set a task's completion status | `200 OK`, `401 Unauthorized`, `404 Not Found` |
| `DELETE` | `/api/tasks/{id}` | Delete a task | `204 No Content`, `401 Unauthorized`, `404 Not Found` |

### Categories (requires a token)

Base route: `/api/categories`

| Method | Endpoint | Description | Responses |
| --- | --- | --- | --- |
| `GET` | `/api/categories` | Get all categories | `200 OK`, `401 Unauthorized` |
| `GET` | `/api/categories/{id}` | Get a single category by ID | `200 OK`, `401 Unauthorized`, `404 Not Found` |
| `POST` | `/api/categories` | Create a new category | `201 Created`, `400 Bad Request`, `401 Unauthorized` |
| `PUT` | `/api/categories/{id}` | Rename a category | `200 OK`, `400 Bad Request`, `401 Unauthorized`, `404 Not Found` |
| `DELETE` | `/api/categories/{id}` | Delete a category (its tasks are kept) | `204 No Content`, `401 Unauthorized`, `404 Not Found` |

---

## Request and Response Examples

### Register

**Request**

```http
POST /api/auth/register
Content-Type: application/json

{
  "email": "you@example.com",
  "password": "MyPassword123"
}
```

**Response** `200 OK`

```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "expiresAt": "2026-12-19T19:30:00Z"
}
```

### Log in

**Request**

```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "you@example.com",
  "password": "MyPassword123"
}
```

**Response** `200 OK` (same shape as register)

**Wrong email or password** returns `401 Unauthorized`:

```
Invalid email or password
```

**Email already registered** returns `409 Conflict`:

```
An account with this email already exists
```

### Calling a protected endpoint

**Request**

```http
GET /api/tasks
Authorization: Bearer eyJhbGciOiJIUzI1NiIs...
```

Without the header (or with an expired or invalid token), the API returns `401 Unauthorized`.

### Create a category

**Request**

```http
POST /api/categories
Authorization: Bearer <token>
Content-Type: application/json

{
  "name": "Work"
}
```

**Response** `201 Created`

```json
{
  "id": 1,
  "name": "Work"
}
```

### Create a task in a category

**Request**

```http
POST /api/tasks
Authorization: Bearer <token>
Content-Type: application/json

{
  "title": "Finish quarterly report",
  "description": "Send to the team by Friday",
  "categoryId": 1
}
```

**Response** `201 Created`

```json
{
  "id": 1,
  "title": "Finish quarterly report",
  "description": "Send to the team by Friday",
  "isCompleted": false,
  "createdAt": "2026-12-19T18:30:00Z",
  "categoryId": 1,
  "categoryName": "Work"
}
```

Fields such as `id`, `isCompleted`, and `createdAt` cannot be set by the client. They are controlled by the API.

### Filter tasks by status

**Request**

```http
GET /api/tasks?completed=false
Authorization: Bearer <token>
```

**Response** `200 OK`

```json
[
  {
    "id": 1,
    "title": "Finish quarterly report",
    "description": "Send to the team by Friday",
    "isCompleted": false,
    "createdAt": "2026-12-19T18:30:00Z",
    "categoryId": 1,
    "categoryName": "Work"
  }
]
```

### Update a task

**Request**

```http
PUT /api/tasks/1
Authorization: Bearer <token>
Content-Type: application/json

{
  "title": "Finish quarterly report",
  "description": "Send to the whole department",
  "categoryId": 1
}
```

**Response** `200 OK`

```json
{
  "id": 1,
  "title": "Finish quarterly report",
  "description": "Send to the whole department",
  "isCompleted": false,
  "createdAt": "2026-12-19T18:30:00Z",
  "categoryId": 1,
  "categoryName": "Work"
}
```

### Mark a task as completed

**Request**

```http
PATCH /api/tasks/1?completed=true
Authorization: Bearer <token>
```

**Response** `200 OK`

```json
{
  "id": 1,
  "title": "Finish quarterly report",
  "description": "Send to the whole department",
  "isCompleted": true,
  "createdAt": "2026-12-19T18:30:00Z",
  "categoryId": 1,
  "categoryName": "Work"
}
```

### Delete a task

**Request**

```http
DELETE /api/tasks/1
Authorization: Bearer <token>
```

**Response** `204 No Content`

### Category does not exist

**Request**

```http
POST /api/tasks
Authorization: Bearer <token>
Content-Type: application/json

{
  "title": "Plan holiday",
  "categoryId": 999
}
```

**Response** `400 Bad Request`

```
Category does not exist
```

### Task not found

**Request**

```http
GET /api/tasks/99
Authorization: Bearer <token>
```

**Response** `404 Not Found`

```
Task not found. Please verify the task ID and search again
```

### Validation error

**Request**

```http
POST /api/tasks
Authorization: Bearer <token>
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

## Postman Collection

A ready-made Postman collection is included in the `postman/` folder.

1. Import `postman/TaskManagerAPI.postman_collection.json` into Postman.
2. Set the `baseUrl` collection variable to the address shown in your terminal when the app runs (for example `https://localhost:7103`).
3. Run **Register** or **Login** first. The collection stores the returned token in a `token` variable, and the other requests use it automatically.

---

## Project Structure

```
TaskManagerAPI/
├── Controllers/
│   ├── AuthController.cs         # Public register and login endpoints
│   ├── TasksController.cs        # HTTP endpoints for tasks (requires a token)
│   └── CategoriesController.cs   # HTTP endpoints for categories (requires a token)
├── Services/
│   ├── IAuthService.cs           # Authentication service contract
│   ├── AuthService.cs            # Registration, login, password hashing, JWT creation
│   ├── ITaskService.cs           # Task service contract
│   ├── TaskService.cs            # Task business logic and data access
│   ├── TaskResult.cs             # Result type reporting success or the kind of failure
│   ├── ICategoryService.cs       # Category service contract
│   └── CategoryService.cs        # Category business logic and data access
├── Data/
│   └── AppDbContext.cs           # EF Core database context and relationships
├── Dtos/
│   ├── TaskRequestDto.cs         # Request/response shapes (task and category DTOs)
│   └── AuthDtos.cs               # Register, login, and token response DTOs
├── Migrations/                   # EF Core migration history
├── Models/
│   ├── TaskItem.cs               # Task entity with validation rules
│   ├── Category.cs               # Category entity
│   └── User.cs                   # User entity (email and password hash)
├── postman/                      # Postman collection
├── Properties/
│   └── launchSettings.json       # Local run configuration
├── appsettings.json              # Application configuration (no secrets)
├── Program.cs                    # Application entry point, service registration, auth setup
└── TaskManagerAPI.csproj         # Project file
```

---

## Roadmap

- [x] Full CRUD endpoints for tasks
- [x] Model validation
- [x] Filter tasks by completion status
- [x] PATCH endpoint to update completion status
- [x] Entity Framework Core with Azure SQL Database
- [x] Async data access and EF Core migrations
- [x] Categories with a one-to-many relationship
- [x] DTOs for requests and responses
- [x] Service layer (business logic separated from controllers)
- [x] User registration and login with JWT authentication
- [ ] Users only see their own tasks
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
- Why every action needs its own route template or HTTP attribute to avoid ambiguous matches
- Model binding and automatic validation with `[ApiController]`
- Nullable reference types and how they affect validation
- Choosing the right HTTP status codes for each operation
- Dependency injection: interfaces, `AddScoped`, and registering services before `builder.Build()`
- Layered architecture: keeping controllers, services, and data access separate
- Reporting different failure types from a service with a result type
- Entity Framework Core: `DbContext`, `DbSet`, migrations, and `SaveChangesAsync()`
- Building a query once and executing it once, instead of querying the database twice
- Modelling one-to-many relationships and configuring delete behaviour
- Loading related data with `.Include()`
- Using DTOs to control exactly what an API accepts and returns
- Authentication vs authorization, and why middleware order matters (`UseAuthentication` before `UseAuthorization`)
- Hashing passwords instead of storing them, and why a JWT is signed but not encrypted
- Protecting endpoints with `[Authorize]` and JWT bearer tokens
- Connecting to Azure SQL Database and managing firewall rules
- Keeping secrets out of source control with User Secrets

---

## Author

**Vamokuhle Khumalo**

- GitHub: [@VamoK](https://github.com/VamoK)
- LinkedIn: [Vamokuhle Khumalo](https://linkedin.com/in/vamokuhle-khumalo-4a2004259)
