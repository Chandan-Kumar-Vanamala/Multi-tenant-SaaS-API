# 🏢 Multi-Tenant SaaS API Platform

A production-grade multi-tenant backend API built with **ASP.NET Core 8** and a **React** admin dashboard. Multiple organizations share the same application with fully isolated data — the most in-demand architecture pattern in enterprise .NET.

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-4169E1?logo=postgresql&logoColor=white)
![React](https://img.shields.io/badge/React-18-61DAFB?logo=react&logoColor=black)
![Docker](https://img.shields.io/badge/Docker-Compose-2496ED?logo=docker&logoColor=white)
![Tests](https://img.shields.io/badge/Tests-15%20passing-10B981)

---

## ✨ Features

- **Multi-Tenancy** — Shared database with row-level isolation via EF Core Global Query Filters
- **JWT Authentication** — Stateless auth with organization-scoped tokens
- **Role-Based Access Control** — Admin, User, and Viewer roles with granular permissions
- **Clean Architecture** — 4-layer separation (Domain → Application → Infrastructure → API)
- **RESTful API** — Full CRUD for Organizations, Users, Projects, and Tasks
- **Swagger/OpenAPI** — Interactive API documentation with JWT auth support
- **React Dashboard** — Modern dark-themed UI with Kanban board, stats, and role-based views
- **Docker Compose** — One-command deployment (API + PostgreSQL + React)
- **xUnit Tests** — 15 unit + integration tests including tenant isolation verification
- **CI/CD** — GitHub Actions workflow for Azure App Service deployment

---

## 🏗️ Architecture

```
┌─────────────────────────────────────────────────────────┐
│                    API Layer                             │
│  Controllers · Middleware · JWT Auth · Swagger           │
├─────────────────────────────────────────────────────────┤
│                Application Layer                         │
│  DTOs · Service Interfaces · ITenantContext              │
├─────────────────────────────────────────────────────────┤
│               Infrastructure Layer                       │
│  EF Core DbContext · Services · Global Query Filters    │
├─────────────────────────────────────────────────────────┤
│                  Domain Layer                            │
│  Entities · Enums · Interfaces (zero dependencies)      │
└─────────────────────────────────────────────────────────┘
```

### Multi-Tenancy Design

Every tenant-scoped entity implements `ITenantEntity`. The `AppDbContext` applies **Global Query Filters** that automatically append `WHERE OrganizationId = @currentTenant` to every query — no manual filtering needed in service code. Tenant ID is extracted from JWT claims by middleware on every request.

---

## 🚀 Quick Start

### Docker Compose (Recommended)

```bash
docker-compose up --build
```

| Service | URL |
|:--------|:----|
| API + Swagger | http://localhost:8080/swagger |
| React Dashboard | http://localhost:3000 |
| PostgreSQL | localhost:5432 |

### Local Development

```bash
# Start PostgreSQL
docker run -d --name saas-db -e POSTGRES_DB=saasplatform \
  -e POSTGRES_USER=postgres -e POSTGRES_PASSWORD=postgres123 \
  -p 5432:5432 postgres:16-alpine

# Start API
cd src/SaaSPlatform.API
dotnet run

# Start React dashboard (new terminal)
cd client
npm install
npm run dev
```

---

## 🔐 Demo Accounts

| Role | Email | Password | Organization |
|:-----|:------|:---------|:-------------|
| **Admin** | admin@acme.com | Admin123! | Acme Corporation |
| **User** | user@acme.com | User123! | Acme Corporation |
| **Viewer** | viewer@acme.com | View123! | Acme Corporation |
| **Admin** | admin@globex.com | Admin123! | Globex Industries |

> Login as users from different organizations to verify tenant data isolation.

---

## 📡 API Endpoints

| Method | Endpoint | Auth | Roles |
|:-------|:---------|:-----|:------|
| `POST` | `/api/auth/register` | ❌ | — |
| `POST` | `/api/auth/login` | ❌ | — |
| `GET` | `/api/auth/me` | ✅ | All |
| `GET` | `/api/dashboard` | ✅ | All |
| `GET` | `/api/organizations` | ✅ | Admin |
| `PUT` | `/api/organizations` | ✅ | Admin |
| `GET` | `/api/users` | ✅ | All |
| `POST` | `/api/users` | ✅ | Admin |
| `PUT` | `/api/users/{id}` | ✅ | Admin |
| `DELETE` | `/api/users/{id}` | ✅ | Admin |
| `GET` | `/api/projects` | ✅ | All |
| `POST` | `/api/projects` | ✅ | Admin, User |
| `PUT` | `/api/projects/{id}` | ✅ | Admin, User |
| `DELETE` | `/api/projects/{id}` | ✅ | Admin |
| `GET` | `/api/projects/{id}/tasks` | ✅ | All |
| `POST` | `/api/projects/{id}/tasks` | ✅ | Admin, User |
| `PUT` | `/api/projects/{id}/tasks/{tid}` | ✅ | Admin, User |
| `DELETE` | `/api/projects/{id}/tasks/{tid}` | ✅ | Admin |

---

## 🧪 Tests

```bash
dotnet test tests/SaaSPlatform.Tests/ --verbosity normal
```

```
Total tests: 15
     Passed: 15
     Failed: 0
```

- **AuthServiceTests** — Register, login, duplicate email, invalid password
- **ProjectServiceTests** — CRUD, tenant isolation, status filtering
- **ApiIntegrationTests** — Full HTTP flow, RBAC enforcement, cross-tenant isolation

---

## 🛠️ Tech Stack

| Layer | Technology |
|:------|:-----------|
| Backend | ASP.NET Core 8 Web API |
| ORM | Entity Framework Core 8 |
| Database | PostgreSQL 16 |
| Auth | JWT Bearer + BCrypt |
| Frontend | React 18 + Vite |
| Containers | Docker + Docker Compose |
| Testing | xUnit + WebApplicationFactory |
| CI/CD | GitHub Actions → Azure App Service |

---

## 📁 Project Structure

```
Multi-tenant SaaS/
├── src/
│   ├── SaaSPlatform.Domain/          # Entities, Enums, Interfaces
│   ├── SaaSPlatform.Application/     # DTOs, Service Contracts
│   ├── SaaSPlatform.Infrastructure/  # DbContext, Services, Seed Data
│   └── SaaSPlatform.API/             # Controllers, Middleware, DI
├── tests/
│   └── SaaSPlatform.Tests/           # Unit + Integration Tests
├── client/                           # React Vite Dashboard
├── docker-compose.yml
├── Dockerfile
└── .github/workflows/azure-deploy.yml
```

---

## 📄 License

MIT
