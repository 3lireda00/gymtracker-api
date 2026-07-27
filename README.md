# Gym Tracker API

ASP.NET Core 9 REST API for workout tracking, built with SQL Server, Entity Framework Core, JWT and Google sign-in.

## Setup

1. Set a secure `Jwt:Key` and your `GoogleAuth:ClientId` with user secrets or environment variables.
2. Update `ConnectionStrings:DefaultConnection` for your SQL Server instance.
3. Restore packages, create a migration, and update the database:

```powershell
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

Use `Authorization: Bearer <token>` for protected endpoints. Every list endpoint accepts `page` and `pageSize` (maximum 100).

## Main routes

- `POST /api/auth/register`, `POST /api/auth/login`, `POST /api/auth/google`
- `GET|POST|DELETE /api/exercises`
- `GET|POST|DELETE /api/splits`, `POST /api/splits/{splitId}/days`
- `POST /api/splits/days/{dayId}/exercises`
- `GET /api/workout-sessions`, `POST /api/workout-sessions/start`
- `POST /api/workout-sessions/{id}/sets`, `PUT /api/workout-sessions/sets/{setId}`
- `GET|POST /api/body-weights`
- `GET /api/progress/exercises/{exerciseId}` (includes Epley 1RM)

The Rest Timer belongs in the frontend: start a client-side timer after a set is saved. Workout templates use `UserSplits.IsTemplate`.
