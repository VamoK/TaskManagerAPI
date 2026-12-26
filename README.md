# Task Manager API

A secure, multi-user RESTful API for managing tasks and categories, built with **ASP.NET Core**, **Entity Framework Core**, **Azure SQL Database**, and **JWT authentication**. It is containerised with **Docker**, covered by automated tests, and built and tested automatically with **GitHub Actions**. This project is being developed in stages, starting with a clean CRUD foundation and growing into a production-style backend with cloud deployment.

![CI](https://github.com/VamoK/TaskManagerAPI/actions/workflows/ci.yml/badge.svg)
![.NET](https://img.shields.io/badge/.NET-11.0-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-512BD4?logo=dotnet&logoColor=white)
![Azure SQL](https://img.shields.io/badge/Azure%20SQL-0078D4?logo=microsoftazure&logoColor=white)
![JWT](https://img.shields.io/badge/Auth-JWT-000000?logo=jsonwebtokens&logoColor=white)
![Serilog](https://img.shields.io/badge/Logging-Serilog-3C873A)
![xUnit](https://img.shields.io/badge/Tests-xUnit-5E2D91)
![Docker](https://img.shields.io/badge/Docker-2496ED?logo=docker&logoColor=white)
![Status](https://img.shields.io/badge/status-in%20development-orange)

---

## Table of Contents

- [Features](#features)
- [Tech Stack](#tech-stack)
- [Architecture](#architecture)
- [Getting Started](#getting-started)
- [Running with Docker](#running-with-docker)
- [Configuration](#configuration)
- [Authentication](#authentication)
- [Error Handling and Logging](#error-handling-and-logging)
- [Testing](#testing)
- [Continuous Integration](#continuous-integration)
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
- **Per-user data isolation**: every task and every category belongs to the user who created it, and users can only read, update, or delete their own
- **Secure password storage**: passwords are salted and hashed, never stored in plain text
- Protected endpoints: tasks and categories require a valid token (`401 Unauthorized` without one)
- Full CRUD operations for **tasks** and **categories**
- **Pagination, sorting, and search** on task lists, with a capped page size and a whitelist of sortable fields
- **Continuous integration with GitHub Actions**: every push and pull request is built and tested on a clean machine, and the Docker image is built only if the tests pass
- **Docker support**: a multi-stage `Dockerfile` and a `docker-compose.yml` run the API in a container as a non-root user, with secrets supplied through environment variables
- **Global exception handling**: unexpected errors return a clean `500` response with a trace ID, and the details go to the log
- **Structured logging with Serilog** to the console and to daily rolling log files
- **Automated unit tests (xUnit)** that verify the ownership rules against an in-memory SQLite database
- One-to-many relationship: a category has many tasks, and a task can optionally belong to one of its owner's categories
- A task can only be assigned to a category owned by the same user
- **Service layer** that keeps business logic out of the controllers, with interfaces registered through dependency injection
- Persistent storage in **Azure SQL Database** using Entity Framework Core
- Database schema managed through EF Core migrations
- **DTOs** (Data Transfer Objects) separate what clients send and receive from the database entities, which prevents over-posting and circular JSON references
- Asynchronous data access with `async`/`await`
- Filter tasks by completion status using a query string
- Mark a task as completed or not completed with a single PATCH request
- Input validation with Data Annotations (a missing or empty title returns `400 Bad Request`)
- Referential checks: assigning a task to a category that does not exist (or belongs to someone else) returns `400 Bad Request`
- Deleting a category keeps its tasks (their category is set to `null`)
- Correct HTTP status codes, including `201 Created`, `204 No Content`, `401 Unauthorized`, and `409 Conflict`
- Secrets (database password and JWT signing key) kept out of source control with .NET User Secrets and a git-ignored `.env` file

---

## Tech Stack

| Area | Technology |
| --- | --- |
| Language | C# |
| Framework | ASP.NET Core Web API (controller-based) |
| ORM | Entity Framework Core |
| Database | Azure SQL Database |
| Authentication | JWT Bearer tokens, ASP.NET Core `PasswordHasher` |
| Logging | Serilog (console and rolling file) |
| Validation | Data Annotations |
| Containers | Docker, Docker Compose |
| CI | GitHub Actions |
| Unit Testing | xUnit, EF Core with in-memory SQLite |
| API Testing | Postman |
| Version Control | Git and GitHub |

---

## Architecture

The API follows a layered design, so each class has one job:

```
Client (Postman)
      │
      ▼
 Exception handler + request logging   ← Catches unhandled errors, logs every request
      │
      ▼
 Authentication middleware             ← Reads the JWT and works out who is calling
      │
      ▼
 Controllers   ← HTTP only: read the request and the user ID from the token,
      │           call a service, choose the status code
      ▼
  Services     ← Business logic: ownership rules, validation, paging and sorting,
      │           password hashing, token creation, mapping to DTOs
      ▼
 AppDbContext  ← Data access: Entity Framework Core talking to Azure SQL
```

- **Controllers** never touch the database. They depend on service interfaces (`ITaskService`, `ICategoryService`, `IAuthService`).
- **Services** know nothing about HTTP. They report outcomes through return values (`null`, `bool`, or a `TaskResult`), and the controller turns those into `200`, `400`, `401`, `404`, or `409`.
- Task and category services receive the **current user's ID** on every call and filter every query by it, so the ownership rule cannot be forgotten in a single endpoint.
- Services are registered with `AddScoped`, so one instance is created per request, matching the lifetime of the `DbContext`.
- Because the business rules live in services (not controllers), they can be tested directly without a web server.
- The whole application runs unchanged inside a Docker container.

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
- Optional: [Docker Desktop](https://www.docker.com/products/docker-desktop/) to run the API in a container (see [Running with Docker](#running-with-docker))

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

## Running with Docker

The repository includes a multi-stage `Dockerfile` and a `docker-compose.yml`, so the API can run in a container without installing the .NET SDK on the host. The container still connects to your Azure SQL Database.

### Prerequisites

- [Docker Desktop](https://www.docker.com/products/docker-desktop/) installed and running
- The database tables already created. The container does **not** apply migrations, so run `dotnet ef database update` once from the project folder (see [Installation](#installation))

### Steps

1. **Create your environment file.** From the solution folder (the one containing `docker-compose.yml`):

   ```bash
   copy .env.example .env
   ```

   On macOS or Linux, use `cp .env.example .env`.

2. **Fill in `.env`** with your own values:

   ```
   DB_CONNECTION_STRING=Server=tcp:<your-server>.database.windows.net,1433;Initial Catalog=<your-database>;User ID=<your-login>;Password=<your-password>;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
   JWT_KEY=<a long random string of at least 32 characters>
   ```

   If your password contains a `$`, write it as `$$`. The `.env` file is excluded from Git and from the Docker image.

3. **Build and start the container:**

   ```bash
   docker compose up --build
   ```

4. **Call the API** at `http://localhost:8080` (plain HTTP). In Postman, set the `baseUrl` variable to `http://localhost:8080`.

### Useful commands

```bash
docker compose up -d           # start in the background
docker compose logs -f api     # follow the application logs
docker compose down            # stop and remove the container
docker images                  # list images and their sizes
```

### How it works

- **Multi-stage build.** The .NET SDK image restores and publishes the app, and only the published output is copied into the much smaller ASP.NET runtime image. Source code and build tools never reach the final image.
- **Layer caching.** The project file is copied and restored before the rest of the source, so packages are only downloaded again when the `.csproj` changes.
- **Secrets are not in the image.** .NET User Secrets only load in the Development environment on a developer machine, and the container runs as `Production`. The connection string and JWT key are therefore passed in as environment variables (`ConnectionStrings__DefaultConnection` and `Jwt__Key`, where `__` maps to `:` in .NET configuration) when the container starts.
- **Non-root user.** The container runs as the unprivileged user provided by the base image, and a writable `logs` folder is created for it.
- **`.dockerignore`.** Build output, log files, the test project, the Postman collection, and any `.env` or secrets files are excluded from the build context.
- **Port 8080, HTTP only.** The official ASP.NET Core images listen on port 8080. HTTPS is expected to be handled in front of the container by a proxy or the hosting platform.

### Notes

- Startup shows a warning about the HTTPS redirect port, because the container only serves HTTP. It is harmless.
- Startup also shows two warnings about Data Protection keys not being persisted. They can be ignored here because the API uses JWT bearer tokens, not cookies.
- The container reaches Azure SQL through the host's public IP address, so that IP must be allowed in the SQL server's **Networking** firewall settings.
- The container and a locally run API share the same Azure database, so the same accounts and data are available in both.

---

## Configuration

Two values are secrets and are **not** stored in the repository:

1. The database connection string (it contains a password)
2. The JWT signing key (anyone who has it could forge tokens)

**When running locally with `dotnet run`,** they are kept in [.NET User Secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) on your own machine. From the project folder (the one containing `TaskManagerAPI.csproj`), run:

```bash
dotnet user-secrets init

dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=tcp:<your-server>.database.windows.net,1433;Initial Catalog=<your-database>;User ID=<your-login>;Password=<your-password>;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"

dotnet user-secrets set "Jwt:Key" "<a long random string of at least 32 characters>"
```

**When running in Docker,** the same two values come from the `.env` file instead (see [Running with Docker](#running-with-docker)).

Replace the placeholders with your own values. You can copy the connection string from the **Connection strings** page of your database in the Azure portal. The JWT key must be at least 32 characters long (256 bits) for the HS256 algorithm. A quick way to generate one in PowerShell:

```powershell
[Convert]::ToBase64String([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(64))
```

The non-secret settings live in `appsettings.json`: the JWT issuer, audience, and token lifetime, plus the Serilog configuration.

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

**How ownership works:** the token contains the user's ID. When a request arrives, the controller reads that ID from the token and passes it to the service, which only ever queries tasks and categories owned by that user. The owner is never taken from the request body, so a client cannot create data on someone else's behalf. If a user asks for a task or category that belongs to someone else, the API returns `404 Not Found`, the same as for one that does not exist, so it never reveals that another user's IDs exist. Tasks can only be assigned to categories owned by the same user.

---

## Error Handling and Logging

### Global exception handling

Any exception that is not handled elsewhere is caught by a global handler. The client receives a generic `500` response that contains no stack trace or internal details, plus a `traceId`:

```json
{
  "title": "An unexpected error occurred",
  "status": 500,
  "detail": "Something went wrong on our side. Please try again later.",
  "traceId": "0HN8..."
}
```

The full exception is written to the log, so a reported `traceId` can be matched to the exact error.

### Logging with Serilog

- Every request is logged with its method, path, status code, and duration.
- Important events are logged with structured properties, such as registrations, successful logins, and failed login attempts (by user ID, never by password or token).
- Logs go to the **console** and to **daily rolling files** in `logs/` (the last 14 files are kept). The `logs/` folder is excluded from Git and from the Docker image.
- In Docker, the console output is available with `docker compose logs -f api`.
- Log levels and noisy framework overrides are configured in the `Serilog` section of `appsettings.json`.

---

## Testing

The solution contains a separate test project, `TaskManagerAPI.Tests`, built with **xUnit**. The tests also run automatically on every push through [Continuous Integration](#continuous-integration).

### Run the tests

From the solution folder (the one containing the `.slnx` file):

```bash
dotnet test
```

In Visual Studio, open **Test > Test Explorer** and choose **Run All Tests**.

### What is tested

The tests focus on the rules that would do the most damage if they broke, the **ownership rules** in `TaskService`:

- A user cannot **read** another user's task
- A user cannot **update** another user's task, and the task stays unchanged
- A user cannot **delete** another user's task, and the task survives
- A task cannot be created with **another user's category**
- Listing tasks returns **only the caller's own tasks**

### How the tests work

- Each test gets its own **fresh, empty, in-memory SQLite database** (`TestDb` helper), so tests cannot affect each other and no Azure connection is needed.
- `DbContext` is deliberately **not mocked**. A mock does not execute the LINQ queries, so it could never catch a missing `UserId` filter. SQLite is a real relational database, so foreign keys and unique indexes are enforced.
- Every test follows **Arrange, Act, Assert**: set up the data, call the service method, check the outcome.

### A bug the tests found

The first test run failed with a real bug: the category check in `TaskService` only confirmed that a category *existed*, not that it *belonged to the caller*. A user could attach a task to someone else's private category and read its name in the response. Manual Postman testing had not caught it. The check now requires `c.UserId == userId` in both `CreateAsync` and `UpdateAsync`.

### Limits

SQLite is not SQL Server. Some behaviour differs (for example, case-insensitive text search), so these tests prove the application logic rather than every database detail.

---

## Continuous Integration

The project uses **GitHub Actions**. The workflow in `.github/workflows/ci.yml` runs on every push and every pull request to `master`, and the badge at the top of this README shows whether `master` is currently passing.

### What the pipeline does

1. **`build-and-test` job:** checks out the code, installs the .NET SDK, restores packages, builds the solution in Release mode, and runs all xUnit tests.
2. **`docker-image` job:** builds the Docker image from the same `Dockerfile` used locally. It only runs if the first job passed (`needs: build-and-test`), so a failing test stops the pipeline.

### Design notes

- **A clean machine every time.** Each run starts on a fresh Ubuntu runner with nothing installed, so it proves the project builds from the repository alone. Because Linux file names are case-sensitive and Windows ones are not, it also catches mistakes that are invisible on a Windows development machine.
- **No secrets are needed.** The unit tests use in-memory SQLite, and the Docker build does not need the database connection string, because settings are supplied when a container starts. Nothing sensitive is stored in the workflow or in GitHub.
- **Least privilege.** The workflow only has read access to the repository contents.
- **A failing check is visible.** A broken test shows a red cross on the commit or pull request, with the full log in the **Actions** tab.

---

## Data Model

```
User (1) ────────< (many) Category (1) ────────< (many) TaskItem
  │                                                         ▲
  └─────────────────────────────────────────────────────────┘
                     (a user also owns each task directly)
```

| Entity | Fields |
| --- | --- |
| **TaskItem** | `Id`, `Title` (required, max 100), `Description`, `IsCompleted`, `CreatedAt`, `CategoryId` (optional), `UserId` (owner) |
| **Category** | `Id`, `Name` (required, max 50), `UserId` (owner) |
| **User** | `Id`, `Email` (required, unique), `PasswordHash`, `CreatedAt` |

- Deleting a category does not delete its tasks. Their `CategoryId` is set to `null`.
- Deleting a user deletes that user's tasks.
- A user cannot be deleted while they still own categories (delete behaviour is `Restrict`). This also avoids SQL Server's "multiple cascade paths" restriction. There is no delete-user endpoint yet.
- An index on tasks (`UserId`, `CreatedAt`) speeds up the default listing and sorting.

---

## API Endpoints

### Authentication (public)

Base route: `/api/auth`

| Method | Endpoint | Description | Responses |
| --- | --- | --- | --- |
| `POST` | `/api/auth/register` | Create an account and receive a token | `200 OK`, `400 Bad Request`, `409 Conflict` |
| `POST` | `/api/auth/login` | Log in and receive a token | `200 OK`, `401 Unauthorized` |

### Tasks (requires a token, returns only the caller's own tasks)

Base route: `/api/tasks`

| Method | Endpoint | Description | Responses |
| --- | --- | --- | --- |
| `GET` | `/api/tasks` | Get a page of your tasks (see query parameters below) | `200 OK`, `401 Unauthorized` |
| `GET` | `/api/tasks/{id}` | Get one of your tasks by ID | `200 OK`, `401 Unauthorized`, `404 Not Found` |
| `POST` | `/api/tasks` | Create a new task owned by you | `201 Created`, `400 Bad Request`, `401 Unauthorized` |
| `PUT` | `/api/tasks/{id}` | Update a task's title, description, and category | `200 OK`, `400 Bad Request`, `401 Unauthorized`, `404 Not Found` |
| `PATCH` | `/api/tasks/{id}?completed=true` | Set a task's completion status | `200 OK`, `401 Unauthorized`, `404 Not Found` |
| `DELETE` | `/api/tasks/{id}` | Delete a task | `204 No Content`, `401 Unauthorized`, `404 Not Found` |

A `404 Not Found` is returned both when a task does not exist and when it belongs to another user. A `400 Bad Request` is returned if `categoryId` refers to a category that does not exist or is not yours.

#### Query parameters for `GET /api/tasks`

| Parameter | Description | Default |
| --- | --- | --- |
| `page` | Page number, starting at 1 | `1` |
| `pageSize` | Items per page (maximum 50) | `10` |
| `sortBy` | `createdAt`, `title`, or `isCompleted` | `createdAt` |
| `sortDir` | `asc` or `desc` | `desc` |
| `completed` | Filter by completion status (`true` or `false`) | none |
| `search` | Text to find in the title or description (case-insensitive, up to 100 characters) | none |

Invalid values are corrected instead of rejected: a page below 1 becomes 1, an oversized `pageSize` is capped at 50, and an unknown `sortBy` falls back to `createdAt`. All parameters can be combined.

### Categories (requires a token, returns only the caller's own categories)

Base route: `/api/categories`

| Method | Endpoint | Description | Responses |
| --- | --- | --- | --- |
| `GET` | `/api/categories` | Get a page of your categories (supports `page`, `pageSize`, `sortBy` of `name` or `id`, and `sortDir`) | `200 OK`, `401 Unauthorized` |
| `GET` | `/api/categories/{id}` | Get one of your categories by ID | `200 OK`, `401 Unauthorized`, `404 Not Found` |
| `POST` | `/api/categories` | Create a new category owned by you | `201 Created`, `400 Bad Request`, `401 Unauthorized` |
| `PUT` | `/api/categories/{id}` | Rename a category | `200 OK`, `400 Bad Request`, `401 Unauthorized`, `404 Not Found` |
| `DELETE` | `/api/categories/{id}` | Delete a category (its tasks are kept) | `204 No Content`, `401 Unauthorized`, `404 Not Found` |

A `404 Not Found` is returned both when a category does not exist and when it belongs to another user.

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
  "expiresAt": "2026-12-26T19:30:00Z"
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
  "createdAt": "2026-12-26T18:30:00Z",
  "categoryId": 1,
  "categoryName": "Work"
}
```

Fields such as `id`, `isCompleted`, `createdAt`, and the owner cannot be set by the client. They are controlled by the API.

### List tasks with paging, sorting, filtering, and search

**Request**

```http
GET /api/tasks?search=report&completed=false&sortBy=title&sortDir=asc&page=1&pageSize=5
Authorization: Bearer <token>
```

**Response** `200 OK`

```json
{
  "items": [
    {
      "id": 1,
      "title": "Finish quarterly report",
      "description": "Send to the team by Friday",
      "isCompleted": false,
      "createdAt": "2026-12-26T18:30:00Z",
      "categoryId": 1,
      "categoryName": "Work"
    }
  ],
  "page": 1,
  "pageSize": 5,
  "totalCount": 1,
  "totalPages": 1
}
```

`totalCount` is the number of tasks that match the filters, not the number of tasks on the page. Asking for a page beyond the last one returns an empty `items` array.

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
  "createdAt": "2026-12-26T18:30:00Z",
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
  "createdAt": "2026-12-26T18:30:00Z",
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

### Another user's task or category

If user B requests, updates, or deletes a task or category that belongs to user A, the API behaves as if it does not exist.

**Request** (as user B)

```http
GET /api/tasks/1
Authorization: Bearer <user-B-token>
```

**Response** `404 Not Found`

```
Task not found. Please verify the task ID and search again
```

The same applies to `/api/categories/{id}`, which returns `Category not found`.

### Category does not exist (or belongs to someone else)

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

### Unexpected server error

**Response** `500 Internal Server Error`

```json
{
  "title": "An unexpected error occurred",
  "status": 500,
  "detail": "Something went wrong on our side. Please try again later.",
  "traceId": "0HN8..."
}
```

---

## Postman Collection

A ready-made Postman collection is included in the `postman/` folder at the root of the repository (next to the `.slnx` file).

1. Import `postman/TaskManagerAPI.postman_collection.json` into Postman.
2. Set the `baseUrl` collection variable to the address of the running API:
   - `http://localhost:8080` when running with Docker
   - the address shown in your terminal when running with `dotnet run` (for example `https://localhost:7103`)
3. Run **Register** or **Login** first. The collection stores the returned token in a `token` variable, and the other requests use it automatically as a Bearer token.

To test ownership, register two users and save each token in its own variable. Then confirm that the second user cannot see, change, or delete the first user's tasks and categories, and cannot assign a task to the first user's category.

Clear any saved token values before committing the collection.

---

## Project Structure

```
TaskManagerAPI/                       # Solution folder
├── .github/
│   └── workflows/
│       └── ci.yml                    # GitHub Actions: build, test, and build the Docker image
├── TaskManagerAPI/                   # The API project
│   ├── Controllers/
│   │   ├── AuthController.cs         # Public register and login endpoints
│   │   ├── TasksController.cs        # HTTP endpoints for tasks (requires a token)
│   │   └── CategoriesController.cs   # HTTP endpoints for categories (requires a token)
│   ├── Services/
│   │   ├── IAuthService.cs           # Authentication service contract
│   │   ├── AuthService.cs            # Registration, login, password hashing, JWT creation
│   │   ├── ITaskService.cs           # Task service contract (every method takes the user ID)
│   │   ├── TaskService.cs            # Task business logic, ownership, paging, sorting, search
│   │   ├── TaskResult.cs             # Result type reporting success or the kind of failure
│   │   ├── ICategoryService.cs       # Category service contract (every method takes the user ID)
│   │   └── CategoryService.cs        # Category business logic, ownership checks, data access
│   ├── Middleware/
│   │   └── GlobalExceptionHandler.cs # Turns unhandled exceptions into a safe 500 response
│   ├── Data/
│   │   └── AppDbContext.cs           # EF Core database context, relationships, and indexes
│   ├── Dtos/
│   │   ├── TaskRequestDto.cs         # Request/response shapes (task and category DTOs)
│   │   ├── AuthDtos.cs               # Register, login, and token response DTOs
│   │   ├── PagedResult.cs            # Generic page of results with totals
│   │   ├── TaskQueryParameters.cs    # Paging, sorting, filter, and search options for tasks
│   │   └── CategoryQueryParameters.cs# Paging and sorting options for categories
│   ├── Migrations/                   # EF Core migration history
│   ├── Models/
│   │   ├── TaskItem.cs               # Task entity with validation rules and owner
│   │   ├── Category.cs               # Category entity with owner
│   │   └── User.cs                   # User entity (email and password hash)
│   ├── Properties/
│   │   └── launchSettings.json       # Local run configuration
│   ├── Dockerfile                    # Multi-stage build for the API image
│   ├── appsettings.json              # Application configuration (no secrets)
│   ├── Program.cs                    # Application entry point, service registration, pipeline
│   └── TaskManagerAPI.csproj         # Project file
├── TaskManagerAPI.Tests/             # xUnit test project
│   ├── TestDb.cs                     # Fresh in-memory SQLite database for each test
│   └── TaskServiceTests.cs           # Ownership rule tests for TaskService
├── postman/                          # Postman collection
├── .dockerignore                     # Keeps secrets, build output, and logs out of the image
├── .env.example                      # Template for the Docker environment variables
├── docker-compose.yml                # Runs the API container and passes in its settings
├── README.md
└── TaskManagerAPI.slnx               # Solution file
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
- [x] Users only see their own tasks
- [x] Per-user categories
- [x] Pagination, sorting, and search
- [x] Global error handling and structured logging (Serilog)
- [x] Unit tests with xUnit
- [x] Docker support (multi-stage Dockerfile and Docker Compose)
- [x] Continuous integration with GitHub Actions (build, test, and build the Docker image on every push)
- [ ] Cloud deployment to Azure
- [ ] Continuous deployment from the pipeline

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
- Avoiding SQL Server's "multiple cascade paths" error with `DeleteBehavior.Restrict`
- Loading related data with `.Include()`, and not loading data that is never used
- Using DTOs to control exactly what an API accepts and returns
- Authentication vs authorization, and why middleware order matters (`UseAuthentication` before `UseAuthorization`)
- Hashing passwords instead of storing them, and why a JWT is signed but not encrypted
- Why the JWT signing key must be long enough for the algorithm (256 bits for HS256)
- Protecting endpoints with `[Authorize]` and JWT bearer tokens
- Reading the caller's identity from token claims instead of trusting the request body
- Enforcing data ownership in every query, and returning `404` instead of `403` so IDs are not leaked
- Making sure related data (a task's category) is owned by the same user
- Pagination with `Skip` and `Take`, counting before paging, and capping the page size
- Sorting safely with a whitelist of fields, and using a tie-breaker so pages stay stable
- Search with `Contains`, and why filters must run before the count
- Global exception handling with `IExceptionHandler` and `ProblemDetails`, and never leaking internals to clients
- Structured logging with Serilog, message templates, log levels, and what must never be logged
- Using logs to diagnose problems (such as failed logins) instead of guessing
- Unit testing with xUnit: Arrange, Act, Assert, and naming tests by method, condition, and expected result
- Testing against in-memory SQLite instead of mocking `DbContext`, and why mocks cannot catch a missing query filter
- Writing tests that found a real security bug, and proving a test works by breaking the code on purpose
- Containers vs images, and writing a multi-stage Dockerfile that keeps the build tools out of the final image
- Docker layer caching, and why the project file is restored before the rest of the source is copied
- The Docker build context, and using `.dockerignore` to keep secrets, build output, and logs out of an image
- Why User Secrets do not work in a container (Production environment) and how environment variables map to configuration (`__` becomes `:`)
- Running as a non-root user, and giving that user a writable folder for log files
- Running a container with Docker Compose, mapping ports, and reading container logs
- Setting up Docker Desktop on Windows (WSL 2 and virtualization requirements)
- Continuous integration: workflows, jobs, runners, and triggers in GitHub Actions
- Making one job depend on another (`needs`) so a failing test stops the pipeline
- Why a clean Linux runner finds problems a Windows machine hides, such as file name case sensitivity
- Keeping CI free of secrets, and giving a workflow the least permissions it needs
- Reading a workflow's logs and showing build status with a badge
- Connecting to Azure SQL Database and managing firewall rules
- Keeping secrets out of source control with User Secrets and a git-ignored `.env` file

---

## Author

**Vamokuhle Khumalo**

- GitHub: [@VamoK](https://github.com/VamoK)
- LinkedIn: [Vamokuhle Khumalo](https://linkedin.com/in/vamokuhle-khumalo-4a2004259)
