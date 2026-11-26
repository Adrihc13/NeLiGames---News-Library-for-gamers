# NeLiGames — News & Library for gamers

> 🚧 **Work in progress.** Phases 1–2 (Base and Users) are complete. See the [roadmap](#roadmap) for the current status.

NeLiGames is a web app for gamers. You can manage your personal game collection from any era and platform (from NES and PS1 to the latest consoles), rate and review games, and follow upcoming releases and gaming news.

Built with **ASP.NET Core MVC**, **Entity Framework Core** and a layered architecture. It is designed to grow into a REST API with external integrations (IGDB, RSS feeds).

## Features

- [x] Platform and game catalog with full CRUD
- [x] Filter games by platform
- [x] Server-side and client-side validation with clear error messages
- [x] User accounts and roles (User, Moderator, Admin), with login by email or user name
- [x] Public catalog for visitors; only Moderators and Admins can manage it
- [ ] Personal library: condition, purchase price, estimated value and notes, plus a statistics dashboard
- [ ] Reviews (1–10), average scores and rankings per platform
- [ ] Game search and import from the IGDB API
- [ ] Upcoming releases and gaming news headlines (RSS)
- [ ] REST API with JWT authentication and Swagger documentation

## Roadmap

| # | Phase | Status |
|---|---|---|
| 1 | **Base:** layered solution, EF Core + SQLite, migrations, seed data, CRUD, validation | ✅ Done |
| 2 | **Users:** ASP.NET Core Identity, registration, login, roles and authorization policies | ✅ Done |
| 3 | **Library:** personal collection with owner-based authorization, and a statistics dashboard | ⏳ Next |
| 4 | **Reviews:** scores, reviews, averages and rankings | |
| 5 | **IGDB:** search the IGDB catalog and import games with their covers | |
| 6 | **News:** upcoming releases and RSS headlines, with caching | |
| 7 | **REST API:** JWT, Swagger/OpenAPI, pagination and filters | |
| 8 | **Advanced:** background sync, CSV import/export, notifications, review moderation | |
| 9 | **Quality & deployment:** xUnit tests, Docker, Azure App Service, GitHub Actions CI/CD | |

## Tech stack

- **C# / .NET 10** (LTS)
- **ASP.NET Core MVC** (Razor views, Tag Helpers, Bootstrap)
- **Entity Framework Core 10:** code-first, Fluent API configuration and migrations
- **SQLite** for development (moving to SQL Server / Azure SQL is planned)
- **ASP.NET Core Identity:** cookie authentication, roles and policy-based authorization
- **jQuery Validation** for client-side validation, generated from DataAnnotations

## Architecture

The solution follows a layered architecture with dependency inversion. Infrastructure implements the interfaces defined in Application (▲), so the business logic never depends on EF Core or the database.

```
                               SERVER (.NET)
                  ┌───────────────────────────────────────────┐
Browser ───HTML──►│ NeLiGames.Web ─┐                          │
                  │                ├─► Application ─► Domain  │
Mobile app ─JSON─►│ NeLiGames.Api ─┘        ▲                 │
Unity app ──JSON─►│                  Infrastructure ─► SQLite │
                  └───────────────────────────────────────────┘
```

| Project | Responsibility |
|---|---|
| `NeLiGames.Domain` | Entities and business limits (no dependencies) |
| `NeLiGames.Application` | Services, DTOs, the Result pattern, error catalogs and interfaces (`IApplicationDbContext`) |
| `NeLiGames.Infrastructure` | EF Core `DbContext`, entity configurations, migrations and seed data |
| `NeLiGames.Web` | MVC controllers, ViewModels and Razor views |

`NeLiGames.Api` (phase 7) will reuse the same Application services. The mobile and Unity clients are hypothetical examples of future consumers of the REST API.

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

### Run locally

```bash
git clone https://github.com/Adrihc13/NeLiGames---News-Library-for-gamers.git
cd NeLiGames---News-Library-for-gamers
dotnet run --project src/NeLiGames.Web
```

Then open http://localhost:5029.

In the **Development** environment, the app automatically:

- creates the SQLite database in `src/NeLiGames.Web/App_Data/` and applies the pending migrations;
- seeds sample data: 11 platforms and 14 games, from the NES to the PlayStation 5.

Sample data is controlled by the `Database:SeedSampleData` setting, which is `false` by default and only enabled in `appsettings.Development.json`.

### Development admin user (optional)

In Development, the app can create an admin user on startup. Its email (`admin@neligames.local`) and user name (`Admin`) are set in `appsettings.Development.json`. The password is a secret, so it is stored with [User Secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets), outside the repository:

```bash
dotnet user-secrets set "SeedAdmin:Password" "<your-password>" --project src/NeLiGames.Web
```

The password must have at least 8 characters, with upper case, lower case and a digit. Without it, the app still starts and logs a warning. See [`appsettings.example.json`](src/NeLiGames.Web/appsettings.example.json) for every available setting.

### Database migrations (optional)

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add <Name> --project src/NeLiGames.Infrastructure --startup-project src/NeLiGames.Web
```

## Technical decisions

- **Thin controllers.** All business rules live in the Application services, so the MVC app and the future REST API share them.
- **Result pattern instead of exceptions** for expected business errors (not found, duplicate name, platform with games…).
- **Separate models per layer.** Domain entities, input/output DTOs (records) and ViewModels. This prevents overposting and keeps the views independent of the database schema.
- **Two-layer validation.** DataAnnotations in ViewModels give users fast feedback, and the services re-validate every request, whichever client sends it.
- **Single source of truth for limits.** Maximum lengths and the valid year range are `const` values in Domain, used by EF Core, the services and the form attributes.
- **No hand-written SQL.** Only LINQ/EF Core is used, so switching from SQLite to SQL Server only requires changing the provider.
- **Retro as a filter, not a flag.** "Classic" games are found by release date, with no `IsRetro` column.
- **Policy-based authorization, secure by default.** Controllers require a policy at class level (`CanManageCatalog`) and only read actions are marked `[AllowAnonymous]`, so new actions are protected by default. Policies are mapped to roles in a single place.
- **Identity stays out of the domain.** `ApplicationUser` lives in Infrastructure. Domain entities will reference users only by their `UserId`, so Domain keeps zero dependencies.
- **Account security.** Login by email or user name (user names cannot contain `@`), a generic "invalid login" message, account lockout after 5 failed attempts, local-only return URLs (no open redirect) and secrets kept in User Secrets.

## License

This project is licensed under the [MIT License](LICENSE).

Game data and news content from third-party sources (such as IGDB and RSS feeds) belong to their respective owners and are subject to their own terms of use.
