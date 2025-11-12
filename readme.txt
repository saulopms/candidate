# 🧩 Candidate API – .NET 8 (JWT + InMemory + Layered Architecture)

## 📘 Overview
**Candidate API** is a sample RESTful API built with **ASP.NET Core 8**, using a **layered architecture** (Host / Manager / Access pattern), **Entity Framework InMemory** for storage, and **JWT Authentication** for secure access.  
It demonstrates clean design principles, separation of concerns, and middleware-based error logging.

---

## 🏗️ Architecture

| Layer | Folder | Responsibility |
|-------|---------|----------------|
| **Host** | `/Controllers` | API endpoints (presentation layer) |
| **Manager** | `/Services` | Business logic and orchestration |
| **Access** | `/Repositories` | Data persistence and queries |
| **Domain / DTOs** | `/Domain`, `/DTOs` | Entities and data transfer objects |
| **Middleware** | `/Middleware` | Error handling and logging |
| **Auth** | `/Auth` | JWT generation and validation |

---

## ⚙️ Technologies Used

- **.NET 8 / ASP.NET Core Web API**
- **Entity Framework Core (InMemory Database)**
- **JWT Authentication (Bearer Token)**
- **Swagger / OpenAPI**
- **Serilog (Console logging)**
- **xUnit + EF InMemory for tests**

---

## 🚀 Getting Started

### 1️⃣ Requirements
- .NET 8 SDK installed  
- Visual Studio 2022 / VS Code / Rider  
- Command line access (`dotnet`)

---

### 2️⃣ Run the project
```bash
dotnet restore
dotnet build
dotnet run


By default, the API runs on:

https://localhost:5001
http://localhost:5000

3️⃣ Access Swagger (OpenAPI UI)

Once the API is running, open:

👉 https://localhost:5001/swagger

Here you can test all endpoints interactively.

🔐 Authentication
Available Users (In-memory)
Username	Password	Role
admin	123456	Admin
user	userpass	User

Both users can call all endpoints (authentication is required but roles are not restricted).

Get JWT Token

POST /api/auth/login

Request:

{
  "username": "admin",
  "password": "123456"
}


Response:

{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6..."
}


Use this token in Swagger (click Authorize) or include in headers:

Authorization: Bearer <token>

Get Authenticated User Info

GET /api/auth/me

Headers:

Authorization: Bearer <token>


Response:

{
  "username": "admin"
}

🌍 Countries API

All endpoints below are protected (require JWT authentication).

GET /api/countries

Returns all countries.

Response Example:

[
  {
    "id": 1,
    "name": "Brazil",
    "isoCode": "BR"
  }
]

GET /api/countries/{id}

Returns a single country by ID.

POST /api/countries

Creates a new country.

Request Example:

{
  "name": "Canada",
  "isoCode": "CA"
}

PUT /api/countries/{id}

Updates a country’s information.

Request Example:

{
  "name": "Brasil",
  "isoCode": "BR"
}

DELETE /api/countries/{id}

Deletes a country by ID.

Response: 204 No Content

⚠️ Error Handling and Logging

The API includes a global error handling middleware:

Catches all unhandled exceptions.

Logs the error in the in-memory database.

Returns a generic response:

{ "error": "An internal error occurred." }

GET /api/logs

Returns all stored error logs.

Response Example:

[
  {
    "id": 1,
    "timestamp": "2025-11-12T18:12:30Z",
    "message": "Object reference not set to an instance of an object.",
    "stackTrace": "at CandidateApi.Controllers..."
  }
]

🧩 Error Log Model
public class LogEntry
{
    public int Id { get; set; }
    public DateTime Timestamp { get; set; }
    public string Message { get; set; }
    public string? StackTrace { get; set; }
}

🧪 Tests

Unit tests are implemented with xUnit and EF InMemory to verify business logic independently from the API layer.

Run all tests with:

dotnet test

Project Folder Structure

Candidate.Api/
 ├── Controllers/        # API endpoints (Countries, Auth, Logs)
 ├── Program.cs          # Application startup
 └── appsettings.json

Candidate.Core/
 ├── Auth/               # JWT generation and settings
 ├── Data/               # EF DbContext and seeding
 ├── Domain/             # Entities (Country, User, LogEntry)
 ├── DTOs/               # Data transfer objects
 ├── Middleware/         # Error and request handling
 ├── Repositories/       # Access layer (DB operations)
 ├── Services/           # Business logic layer
 ├── Models/             # Request models (Login)

Candidate.Test/
 ├── Tests/              # xUnit tests

📄 Author: Saulo Mendes
💼 Tech Stack: .NET 8 | EF Core | JWT | Swagger | Clean Architecture
📅 Version: 1.0.0
