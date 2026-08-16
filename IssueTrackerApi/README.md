# Issue Tracker API

A production-style backend issue-tracking service built with **ASP.NET Core 8 Web API**, demonstrating layered architecture, JWT authentication with role-based access control, EF Core data access, and Redis caching.

## Features

- **JWT authentication** with role-based access control (Reporter / Developer / Admin)
- **Layered architecture** — Controller → Service → Repository, fully decoupled via interfaces and DI
- **EF Core** data access supporting both **SQL Server and PostgreSQL** (switch via one config value — same codebase runs on Azure SQL or free Postgres hosts)
- **Redis caching** (cache-aside pattern) on the hot single-issue read path, with automatic invalidation on writes
- **Paginated, filterable issue listing** (by status, priority, assignee)
- **Centralized exception handling middleware** — consistent JSON error responses, no try/catch scattered across controllers
- **Swagger/OpenAPI** docs with built-in JWT bearer auth support
- **Dockerized** for one-command deployment to any container host

## Tech Stack

| Layer | Technology |
|---|---|
| API | ASP.NET Core 8 Web API |
| Auth | JWT Bearer + BCrypt password hashing |
| ORM | Entity Framework Core 8 |
| Database | SQL Server or PostgreSQL (configurable) |
| Cache | Redis (StackExchange.Redis) |
| Docs | Swagger / OpenAPI |
| Container | Docker |

## Architecture

```
Controllers/          → HTTP concerns only: routing, status codes, [Authorize] attributes
Services/              → business logic, RBAC rule enforcement, cache-aside orchestration
Repositories/          → EF Core data access, pagination, eager loading (avoids N+1)
Models/Entities/       → domain entities (User, Issue, Comment, Attachment)
DTOs/                  → request/response shapes, decoupled from entities
Middleware/            → global exception handling → consistent error JSON
Data/                  → AppDbContext, relationships, indexes
```

## Roles & Permissions

| Action | Reporter | Developer | Admin |
|---|:---:|:---:|:---:|
| View issues | ✅ | ✅ | ✅ |
| Create issue | ✅ | ✅ | ✅ |
| Comment | ✅ | ✅ | ✅ |
| Edit own issue | ✅ | ✅ | ✅ |
| Change status | ❌ | ✅ | ✅ |
| Assign issue | ❌ | ✅ | ✅ |
| Delete issue | ❌ | ❌ | ✅ |

## Running Locally

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB is fine on Windows) or Docker for a SQL Server/Postgres container
- Redis (or Docker: `docker run -d -p 6379:6379 redis`)

### Steps

```bash
cd src/IssueTrackerApi

# Install the EF Core CLI tool if you don't have it
dotnet tool install --global dotnet-ef

# Create the initial migration
dotnet ef migrations add InitialCreate

# Apply it (or just run the app — Program.cs auto-migrates on startup)
dotnet ef database update

# Run
dotnet run
```

Swagger UI will be available at `https://localhost:{port}/swagger`.

### Quick API Walkthrough

```bash
# 1. Register a user
curl -X POST https://localhost:5001/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"username":"deepak","email":"deepak@example.com","password":"Password123!","role":"Admin"}'

# 2. Login and grab the token
curl -X POST https://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"deepak","password":"Password123!"}'

# 3. Create an issue (use the token from step 2)
curl -X POST https://localhost:5001/api/issues \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer <TOKEN>" \
  -d '{"title":"Login page throws 500 on empty password","description":"Steps to repro...","priority":"High"}'

# 4. List issues (no auth needed)
curl https://localhost:5001/api/issues?status=Open&page=1&pageSize=10
```

## Deployment

See [DEPLOYMENT.md](DEPLOYMENT.md) for step-by-step, **free-tier** deployment instructions covering:
- **Azure App Service (Free F1) + Azure SQL Database (Free offer) + Upstash Redis (Free)** — recommended, matches the SQL Server stack
- **Render.com + Neon Postgres (Free) + Upstash Redis (Free)** — alternative, zero signup friction beyond GitHub

## Design Notes / Trade-offs (worth mentioning in interviews)

- **AsNoTracking() on all read-only queries** to reduce EF Core change-tracking overhead on high-traffic list/detail endpoints.
- **Cache-aside on single-issue GET only**, not on the list endpoint — filter/pagination permutations make list caching low-hit-rate and not worth the complexity.
- **Redis failures fail soft** — if Redis is unreachable, the app falls back to SQL Server instead of throwing, since caching should never be a hard dependency for availability.
- **RBAC enforced in the service layer**, not just via `[Authorize(Roles=...)]` on controllers — defense in depth, and keeps business rules testable independent of HTTP.
- **Migrations run automatically on startup** for simplicity on a free-tier deployment; in a larger production system this would typically be a separate CI/CD pipeline step instead.
