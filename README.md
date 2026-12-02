# EventBooking Platform API

ASP.NET Core .NET 10 Web API for managing event venues, organizers, events, ticket types, attendees, orders, tickets, reviews, and sales reports.

## Projects

- `Domain` - entities and enums
- `Infrastructure` - `ApplicationDbContext`, EF Core configurations, migrations, and seed data
- `Application` - DTOs, mapping, interfaces, and business services
- `WebApi` - controllers, middleware, dependency injection, Swagger, and background order expiration

## Run

1. Set the PostgreSQL connection string as an environment variable. In PowerShell:
   `$env:ConnectionStrings__DefaultConnection = "Host=localhost;Database=EXAM8;Username=postgres;Password=YOUR_PASSWORD"`
2. Set a JWT signing key of at least 32 bytes. For local development, use User Secrets:
   `dotnet user-secrets set "Jwt:Key" "<random-secret-of-at-least-32-bytes>" --project WebApi`
   In deployment, set `Jwt__Key` through the secret manager.
3. Apply migrations in the same terminal:
   `dotnet ef database update --project Infrastructure --startup-project WebApi --context ApplicationDbContext`
4. Run in the same terminal:
   `dotnet run --project WebApi`
5. Open Swagger at `/swagger` in the Development environment.

## Authentication

- `POST /auth/register` and `POST /auth/login` accept an email address as `username` and a password.
- The first registered account receives the `Admin` role; later accounts receive `User`.
- Use the login token as a Bearer token in the `Authorization` header.
- Public event discovery and venue, organizer, category, and ticket-code reads remain available without a token.
- Event/venue/organizer management and reports require `Admin`. Attendee and order data is restricted to its owning user or an `Admin`.
- To place an order, register/login with the same email used when creating the attendee profile.

Organizer and venue list routes support filtering and pagination with `page` (1-based) and `pageSize` (1-100).

## Migrations

- `InitialCreate`
- `AddReviewsAndProfiles`
- `AddIndexesAndConstraints`
- `AddPurchaseVersion`
- `AddAppUsersAuthentication`
