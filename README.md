# Issue Tracker (Monorepo)

A production-grade Issue Tracking system consisting of an **ASP.NET Core 8 Web API** backend and a **React (Vite)** frontend. This repository demonstrates clean architecture, scalable caching patterns, security guards, and enterprise observability practices.

---

## 🛠️ Tech Stack & Architecture

### Backend (API)
*   **Framework:** ASP.NET Core 8 Web API
*   **ORM / Database:** EF Core 8 (Support for SQL Server & PostgreSQL)
*   **Caching:** Redis (Cache-aside pattern with write-invalidation and soft-fail)
*   **Security:** JWT Authentication with Role-Based Access Control (RBAC)
*   **Reliability:** Fixed-window IP Rate Limiting
*   **Observability:** Custom Correlation ID Middleware for request tracing

### Frontend (SPA)
*   **Framework:** React (Vite)
*   **State Management:** React Context API (Global Auth and permission checks)
*   **HTTP Client:** Axios with Request/Response interceptors for JWT injection and automated `401 Unauthorized` handling.

---

## 🚀 Getting Started

### Prerequisites
1.  [.NET 8 SDK](https://dotnet.microsoft.com/download)
2.  [Node.js 18+](https://nodejs.org)
3.  [Docker](https://www.docker.com) (for running Redis)
4.  SQL Server LocalDB (or PostgreSQL)

### Step 1: Run the Caching Layer
Start Redis inside a Docker container:
```bash
docker run -d -p 6379:6379 --name redis redis
```

### Step 2: Run the Backend API
1. Navigate to the API project folder:
   ```bash
   cd IssueTrackerApi/src/IssueTrackerApi
   ```
2. Run the application:
   ```bash
   dotnet run
   ```
   *Note: Database migrations will automatically run and populate your database on startup.*
3. Open the Swagger UI: [https://localhost:5001/swagger](https://localhost:5001/swagger)

### Step 3: Run the Frontend
1. Navigate to the frontend project folder:
   ```bash
   cd IssueTrackerFrontend
   ```
2. Install dependencies and start the development server:
   ```bash
   npm install
   npm run dev
   ```
3. Open your browser: [http://localhost:5173/](http://localhost:5173/)

---

## 📂 Project Structure

```text
├── IssueTrackerApi/           # ASP.NET Core 8 Backend Web API
│   ├── src/
│   │   └── IssueTrackerApi/
│   │       ├── Controllers/   # API routing boundary
│   │       ├── Services/      # Business rules & RBAC checks
│   │       ├── Repositories/  # Data query and eager loading structures
│   │       ├── Middleware/    # Correlation ID & Exception logging
│   │       ├── Models/        # Database entities & IAuditableEntity
│   │       └── Program.cs     # Dependency Injection & Pipeline configuration
│   └── IssueTrackerApi.sln
│
├── IssueTrackerFrontend/      # React (Vite) Frontend SPA
│   ├── src/
│   │   ├── api/               # Axios client configurations & APIs
│   │   ├── context/           # AuthContext managing user roles
│   │   ├── pages/             # App pages (Dashboard, Details, Login, Register)
│   │   └── components/        # Reusable badges and routing rules
│   └── package.json
│
└── .gitignore                 # Root git ignores
```
