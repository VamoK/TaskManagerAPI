# Task Manager API

A RESTful API for managing tasks, built with **ASP.NET Core** and **C#**. This project is being developed in stages, starting with a clean CRUD foundation and growing into a production-style backend with a database, authentication, testing, and deployment.

![.NET](https://img.shields.io/badge/.NET-11.0-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![Status](https://img.shields.io/badge/status-in%20development-orange)

---

## Table of Contents

- [Features](#features)
- [Tech Stack](#tech-stack)
- [Getting Started](#getting-started)
- [API Endpoints](#api-endpoints)
- [Request and Response Examples](#request-and-response-examples)
- [Project Structure](#project-structure)
- [Roadmap](#roadmap)
- [What I'm Learning](#what-im-learning)
- [Author](#author)

---

## Features

- Full CRUD operations for tasks (create, read, update, delete)
- Filter tasks by completion status using query strings
- Input validation with Data Annotations (a missing or empty title returns `400 Bad Request`)
- Correct HTTP status codes (`200`, `201`, `204`, `400`, `404`)

> **Note:** Data is currently stored in memory and resets when the app restarts. Database persistence with Entity Framework Core is the next milestone (see the [Roadmap](#roadmap)).

---

## Tech Stack

| Area | Technology |
| --- | --- |
| Language | C# |
| Framework | ASP.NET Core Web API (controller-based) |
| Validation | Data Annotations |
| API Testing | Postman |
| Version Control | Git and GitHub |

---

## Getting Started

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (11.0 or later)
- A code editor such as [Visual Studio](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)
- [Postman](https://www.postman.com/downloads/) for testing the endpoints

### Installation

1. **Clone the repository**

   ```bash
   git clone https://github.com/<your-username>/TaskManagerAPI.git
   cd TaskManagerAPI
   ```

2. **Restore dependencies**

   ```bash
   dotnet restore
   ```

3. **Run the application**

   ```bash
   dotnet run
   ```

4. **Test the API in Postman.** The terminal shows the URL the app is listening on, for example:

   ```
   http://localhost:5xxx
   ```

   Use that address as the base URL in Postman, for example `http://localhost:5xxx/api/tasks`.

---

## API Endpoints

Base route: `/api/tasks`

| Method | Endpoint | Description | Success Response |
| --- | --- | --- | --- |
| `GET` | `/api/tasks` | Get all tasks | `200 OK` |
| `GET` | `/api/tasks?completed=true` | Filter tasks by completion status | `200 OK` |
| `GET` | `/api/tasks/{id}` | Get a single task by ID | `200 OK` / `404 Not Found` |
| `POST` | `/api/tasks` | Create a new task | `201 Created` / `400 Bad Request` |
| `PUT` | `/api/tasks/{id}` | Update an existing task | `204 No Content` / `404 Not Found` |
| `DELETE` | `/api/tasks/{id}` | Delete a task | `204 No Content` / `404 Not Found` |

---

## Request and Response Examples

### Create a task

**Request**

```http
POST /api/tasks
Content-Type: application/json

{
  "title": "Learn ASP.NET Core",
  "description": "Finish week 1 of the backend roadmap"
}
```

**Response** `201 Created`

```json
{
  "id": 1,
  "title": "Learn ASP.NET Core",
  "description": "Finish week 1 of the backend roadmap",
  "isCompleted": false,
  "createdAt": "2026-12-11T18:30:00Z"
}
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
├── Models/
│   └── TaskItem.cs           # Task entity with validation rules
├── Properties/
│   └── launchSettings.json   # Local run configuration
├── appsettings.json          # Application configuration
├── Program.cs                # Application entry point and service setup
└── TaskManagerAPI.csproj     # Project file
```

---

## Roadmap

- [x] Basic CRUD with in-memory storage
- [x] Model validation
- [x] Filter tasks by completion status
- [ ] `PATCH /api/tasks/{id}/complete` endpoint
- [ ] Entity Framework Core with SQL Server or PostgreSQL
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
- Model binding and automatic validation with `[ApiController]`
- Nullable reference types and how they affect validation
- Choosing the right HTTP status codes for each operation

---

## Author

**Your Name**

- GitHub: [@your-username](https://github.com/your-username)
- LinkedIn: [your-profile](https://linkedin.com/in/your-profile)

---

## License

This project is open source and available under the [MIT License](LICENSE).
