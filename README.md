# Candidates API

[![CI](https://github.com/Baironfallas/Candidates-backend/actions/workflows/ci.yml/badge.svg)](https://github.com/Baironfallas/Candidates-backend/actions/workflows/ci.yml)

REST API for a job platform: candidates register, list their skills, discover job offers that match those skills and apply to them. Admins manage companies and job offers.

> Started as an academic project and later refactored to apply production practices: password hashing, JWT authorization with roles, centralized error handling, input validation, query optimization, automated tests, CI and Docker.

## Tech stack

- **.NET 8** / ASP.NET Core Web API
- **Entity Framework Core 8** + SQL Server (code-first migrations)
- **JWT Bearer** authentication with role-based authorization
- **ASP.NET Core Identity `PasswordHasher`** for password storage
- **xUnit** + SQLite in-memory for tests
- **Swagger / OpenAPI**, **Docker Compose**, **GitHub Actions**

## Architecture

```
ApiCandidates   → Controllers, auth setup, global exception handler, startup (presentation)
Services        → Business logic, DTOs, EF Core DbContext and migrations
Entities        → Domain model (POCOs)
Services.Tests  → Unit tests for the service layer
```

Controllers stay thin: they read the current user from the JWT and delegate to services. Services throw domain exceptions (`NotFoundException`, `BusinessException`) that a single `IExceptionHandler` translates into RFC 7807 `ProblemDetails` responses (400 / 401 / 404 / 500).

### Data model

```mermaid
erDiagram
    Role ||--o{ User : has
    User ||--o{ UserSkill : has
    Skill ||--o{ UserSkill : ""
    User ||--o{ UserJobOffer : "applies to"
    JobOffer ||--o{ UserJobOffer : ""
    Company ||--o{ JobOffer : publishes
    JobOffer ||--o{ JobOfferSkill : requires
    Skill ||--o{ JobOfferSkill : ""
```

## Highlights

- **Security**: hashed passwords, unique normalized emails, secrets out of source control (user-secrets / environment variables), CORS restricted to configured origins, the user id is always taken from the token, never from the request.
- **Authorization**: `Candidates` and `Admin` roles. Admins create companies and job offers; users can only read or delete their own account.
- **Skill matching**: `GET /api/userjoboffers/matching-skills` returns offers requiring at least one of the user's skills, resolved in a single SQL query.
- **Efficient queries**: a shared `Expression<Func<JobOffer, JobOfferResponseDto>>` projection is translated to SQL, selecting only the needed columns; batch lookups instead of N+1 queries.
- **Validation**: DataAnnotations on every input DTO, with automatic 400 responses.

## Endpoints

| Method | Route | Auth | Description |
|---|---|---|---|
| POST | `/api/auth/login` | Public | Returns a JWT |
| POST | `/api/users` | Public | Register as candidate |
| GET | `/api/users` | Admin | List users |
| GET | `/api/users/{id}` | Owner / Admin | Get a user |
| DELETE | `/api/users/{id}` | Owner / Admin | Delete a user |
| GET | `/api/skills` | Public | Skill catalog |
| GET | `/api/companies` | Public | List companies |
| POST | `/api/companies` | Admin | Create company |
| GET | `/api/joboffers` | Public | List job offers |
| POST | `/api/joboffers` | Admin | Create job offer |
| GET | `/api/userskills` | User | My skills |
| POST | `/api/userskills` | User | Add a skill to me |
| DELETE | `/api/userskills/{skillId}` | User | Remove a skill |
| GET | `/api/userjoboffers` | User | My applications |
| GET | `/api/userjoboffers/matching-skills` | User | Offers matching my skills |
| POST | `/api/userjoboffers/{jobOfferId}` | User | Apply to an offer |
| DELETE | `/api/userjoboffers/{jobOfferId}` | User | Withdraw an application |

## Getting started

### Option 1: Docker (recommended)

Requires Docker Desktop.

```bash
cp .env.example .env   # then edit the values
docker compose up --build
```

Open **http://localhost:8080/swagger**. Migrations are applied on startup, sample companies and job offers are seeded on an empty database, and the admin user from `.env` is created automatically.

### Option 2: Local

Requires the .NET 8 SDK and a SQL Server instance.

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=Candidates;Trusted_Connection=True;TrustServerCertificate=True;" --project ApiCandidates
dotnet user-secrets set "Jwt:Key" "<random string, 32+ characters>" --project ApiCandidates
dotnet user-secrets set "Admin:Email" "admin@example.com" --project ApiCandidates
dotnet user-secrets set "Admin:Password" "<admin password>" --project ApiCandidates

dotnet run --project ApiCandidates
```

Open **http://localhost:5131/swagger**.

### Trying it out

1. `POST /api/auth/login` with the admin credentials (or register with `POST /api/users`).
2. Click **Authorize** in Swagger and paste the returned token.
3. Call the protected endpoints. `ApiCandidates/ApiCandidates.http` contains ready-made requests.

## Configuration

| Key | Environment variable | Description |
|---|---|---|
| `ConnectionStrings:DefaultConnection` | `ConnectionStrings__DefaultConnection` | SQL Server connection string |
| `Jwt:Key` | `Jwt__Key` | JWT signing key (32+ characters) |
| `Admin:Email` / `Admin:Password` | `Admin__Email` / `Admin__Password` | Optional admin seeded on startup |
| `Cors:AllowedOrigins` | `Cors__AllowedOrigins__0`, ... | Allowed frontend origins |

## Tests

```bash
dotnet test
```

Tests run against an in-memory SQLite database, so they exercise real SQL translation without needing SQL Server. They also run on every push and pull request through GitHub Actions.

## Team & contributions

Built as a team academic project using a feature-branch workflow with pull requests.

- **Bairon Fallas** ([@Baironfallas](https://github.com/Baironfallas)): solution setup and layered structure, JWT authentication and user management, skill-matching endpoint, code review and PR integration, and the post-course refactor (security, architecture, tests, CI, Docker).
- **Jhonn Granados** ([@Jhonpy22](https://github.com/Jhonpy22)): domain entities and EF Core model, companies, job offers with required skills, and job applications.
- **Jimena Jiménez** ([@JimenaJG](https://github.com/JimenaJG)): skills catalog and user skills management.
