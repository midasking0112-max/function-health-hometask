# Task Management App

A production-ready full-stack task management application built with **ASP.NET Core 8** (.NET backend) and **Vue 3 + TypeScript** (frontend).

---

## Architecture overview

```
Hometask_Function/
├── backend/
│   ├── src/
│   │   ├── TaskManagement.Domain          # Entities, enums, repository interfaces
│   │   ├── TaskManagement.Application     # Services, DTOs, validators, exceptions
│   │   ├── TaskManagement.Infrastructure  # EF Core / SQLite repos, DbContext, seeder
│   │   └── TaskManagement.API             # Controllers, middleware, DI wiring, Program.cs
│   └── tests/
│       └── TaskManagement.Tests           # xUnit unit tests (services, repos, validators)
└── frontend/
    └── task-management-ui/               # Vue 3 + TypeScript + Pinia + Tailwind
```

The backend follows **Clean Architecture** (Domain → Application → Infrastructure → API). Dependency inversion is strict — outer layers depend on inner layers, never the reverse.

---

## Tech stack

| Layer | Technology |
|---|---|
| Backend framework | ASP.NET Core 8 (minimal hosting model) |
| ORM / database | EF Core 8 + SQLite (production-swap-ready for SQL Server / PostgreSQL) |
| Validation | FluentValidation 11 |
| API docs | Swagger / OpenAPI (Swashbuckle) |
| Frontend framework | Vue 3 (Composition API + `<script setup>`) |
| State management | Pinia |
| Styling | Tailwind CSS 3 + `@tailwindcss/forms` |
| HTTP client | Axios |
| Routing | Vue Router 4 |
| Testing (backend) | xUnit + Moq + FluentAssertions |
| Testing (frontend) | Vitest + Vue Test Utils |

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Node.js ≥ 20 LTS](https://nodejs.org/) + npm

---

## Getting started

### 1 — Backend

```bash
cd backend

# Restore NuGet packages
dotnet restore

# Run the API (SQLite DB is auto-created + seeded on first run)
dotnet run --project src/TaskManagement.API

# API base URL:  http://localhost:5000
# Swagger UI:    http://localhost:5000/swagger
# Health check:  http://localhost:5000/health
```

Run tests:
```bash
dotnet test
```

### 2 — Frontend

```bash
cd frontend/task-management-ui

npm install
npm run dev
# Opens at http://localhost:5173
```

Production build:
```bash
npm run build   # output → dist/
npm run preview # preview the production build locally
```

Type-check without building:
```bash
npm run type-check
```

---

## API reference (v1)

### Tasks

| Method | Path | Description |
|---|---|---|
| `GET` | `/api/v1/tasks` | Paginated, filterable task list |
| `GET` | `/api/v1/tasks/summary` | Status counts (total / todo / inProgress / done / overdue) |
| `GET` | `/api/v1/tasks/{id}` | Single task |
| `POST` | `/api/v1/tasks` | Create task |
| `PUT` | `/api/v1/tasks/{id}` | Full update |
| `PATCH` | `/api/v1/tasks/{id}/status` | Update status only (Kanban drag) |
| `DELETE` | `/api/v1/tasks/{id}` | Soft-delete |

#### Query parameters for `GET /api/v1/tasks`

| Param | Type | Description |
|---|---|---|
| `search` | string | Full-text search on title + description |
| `status` | `Todo` \| `InProgress` \| `Done` | Filter by status |
| `priority` | `Low` \| `Medium` \| `High` \| `Critical` | Filter by priority |
| `categoryId` | guid | Filter by category |
| `overdueOnly` | bool | When `true`, returns only overdue tasks |
| `sortBy` | `CreatedAt` \| `DueDate` \| `Priority` \| `Title` | Sort field (default: `CreatedAt`) |
| `sortDir` | `Asc` \| `Desc` | Sort direction (default: `Desc`) |
| `page` | int (≥1) | Page number (default: 1) |
| `pageSize` | int (1-100) | Items per page (default: 10) |

### Categories

| Method | Path | Description |
|---|---|---|
| `GET` | `/api/v1/categories` | All categories with task count |
| `GET` | `/api/v1/categories/{id}` | Single category |
| `POST` | `/api/v1/categories` | Create category |

---

## Features

- **Two views** — List view (filterable, paginated grid) and Kanban board (three-column, real-time status updates)
- **Task management** — Create, edit, delete, status change with optimistic UI updates
- **Categorization** — Color-coded categories per task
- **Priority levels** — Low / Medium / High / Critical with visual badges
- **Due dates** — Overdue indicator (red border + badge)
- **Search & filter** — Real-time filter on title/description, status, priority, category, overdue-only flag
- **Sort** — Sort by created date, due date, priority, or title in ascending or descending order
- **Pagination** — Server-side with smart page number display
- **Soft delete** — Tasks are never hard-deleted; `IsDeleted` global query filter hides them
- **Summary cards** — Live task counts by status + overdue count
- **Toast notifications** — Success / error / warning notifications with auto-dismiss
- **Seed data** — 10 realistic tasks across 4 categories pre-loaded on first run

---

## Design decisions & trade-offs

### Backend

**Clean Architecture layers** were chosen to make the service layer independently testable without spinning up the HTTP stack. The `ITaskRepository` and `ICategoryRepository` interfaces live in `Domain` so they can be mocked in tests without any EF dependency.

**SQLite** is used as the default because it requires zero setup for the reviewer. The `DbContext` is configured through `IOptions` — switching to SQL Server is a one-line change in `appsettings.json` (swap the provider and connection string).

**EF Core migrations** (`InitialCreate`) are used instead of `EnsureCreated`, so the schema is versioned and can be evolved safely with `dotnet ef migrations add <Name>`. `Database.Migrate()` runs on startup — it is a no-op when the schema is already current.

**Soft delete** via `IsDeleted` + a global EF query filter protects against accidental data loss. All normal queries automatically exclude deleted records; `IgnoreQueryFilters()` is used only where intentional (e.g., the `DeleteAsync` idempotency check).

**`PATCH /status`** is a dedicated endpoint so the Kanban board can change a task's status in a single lightweight request without requiring the client to re-send all fields.

**FluentValidation** is auto-registered via `FluentValidationAutoValidation` so controllers stay lean — no manual model-state checks.

**Problem Details** (`application/problem+json`) is returned by the global `ExceptionHandlingMiddleware` for consistent, RFC 7807-compliant error responses.

### Frontend

**Pinia stores** are kept thin (fetch → store → expose), with all business logic delegated to service modules. This makes stores easy to test in isolation.

**Vue `<script setup>` + TypeScript** with strict mode enforces correctness at compile time. All API DTO types in `src/types/index.ts` mirror the backend's C# types, using string-enum values that match `JsonStringEnumConverter`.

**Optimistic UI** — creating/deleting a task updates local state immediately before the network round-trip completes, giving a snappy feel while the `fetchSummary()` call refreshes server-authoritative counts.

**`line-clamp-2`** on descriptions keeps cards uniform in height on the grid; full text is available on edit.

---

## What I'd add for a full production deployment

| Concern | Next step |
|---|---|
| **Authentication / authorization** | Add JWT bearer auth (ASP.NET Core Identity or Auth0/Okta). Scope tasks to the authenticated user. |
| **Role-based access** | Admin vs. regular-user roles; admins can see and manage all users' tasks. |
| **Audit trail** | Store `CreatedBy` / `UpdatedBy` user IDs; use a `ShadowProperty` or `AuditEntry` table. |
| **Database migration** | ✅ EF Core migrations in place (`InitialCreate`). Add future migrations with `dotnet ef migrations add <Name>`. |
| **Real-time updates** | Add SignalR hub so concurrent users see status changes without polling. |
| **Drag-and-drop Kanban** | Integrate `vue-draggable-plus` — the `PATCH /status` endpoint is already ready for it. |
| **E2E tests** | Playwright tests covering the happy paths (create → kanban move → delete). |
| **CI/CD** | GitHub Actions: `dotnet test` + `npm run test:coverage` + Docker build + deploy to Azure App Service / AKS. |
| **Containerisation** | `Dockerfile` for the API + `nginx` image for the SPA; `docker-compose.yml` for local orchestration. |
| **Observability** | Structured logging (Serilog → Azure Monitor), distributed tracing (OpenTelemetry). |
| **Rate limiting** | ASP.NET Core 7+ built-in rate limiting middleware to protect the API. |
| **HIPAA / SOC 2 alignment** | Data encryption at rest (Azure Transparent Data Encryption), field-level encryption for PII, comprehensive audit logs, and a secrets manager (Azure Key Vault). |

---

## Running tests

```bash
# Backend (from /backend)
dotnet test --logger "console;verbosity=normal"

# Frontend (from /frontend/task-management-ui)
npm run test           # watch mode
npm run test:coverage  # coverage report
```
