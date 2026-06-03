# UrlShortener

URL shortener project built with ASP.NET Core Minimal API using a layered architecture:

- UrlShortener.Api: HTTP endpoints, Swagger, middleware
- UrlShortener.Application: business logic and use cases
- UrlShortener.Infrastructure: EF Core SQL Server, cache, repository
- UrlShortener.Domain: entities and domain model
- UrlShortener.Contracts: request/response contracts

## Main Features

- Create short URLs with generated codes or custom codes
- Resolve short code to original URL
- Direct redirect from /{code}
- Click count tracking
- Optional expiration date for URLs
- Health check endpoints

## Tech Stack

- .NET 8
- ASP.NET Core Minimal API
- Entity Framework Core 8
- SQL Server
- Redis (optional)

## Environment Requirements

- .NET SDK 8.x
- Local SQL Server instance SQLEXPRESS running
- (Optional) Local Redis if you want Redis-based caching

## Local Configuration

Local config file:

- src/UrlShortener.Api/appsettings.Development.json

Current local SQL Server connection string:

```json
"SqlServer": "Server=localhost\\SQLEXPRESS;Database=UrlShortenerDb;TrustServerCertificate=True;MultipleActiveResultSets=True;Trusted_Connection=True;Encrypt=False"
```

If Redis is not running, set Redis to an empty value to fall back to in-memory distributed cache:

```json
"Redis": ""
```

## Run Locally (Without Docker)

From the project root folder:

1. Restore package

```powershell
dotnet restore .\UrlShortener.slnx
```

2. Create a new migration (if needed)

```powershell
dotnet ef migrations add <TenMigration> \
  --project .\src\UrlShortener.Infrastructure\UrlShortener.Infrastructure.csproj \
  --startup-project .\src\UrlShortener.Api\UrlShortener.Api.csproj \
  --output-dir Persistence\Migrations
```

3. Update database

```powershell
dotnet ef database update \
  --project .\src\UrlShortener.Infrastructure\UrlShortener.Infrastructure.csproj \
  --startup-project .\src\UrlShortener.Api\UrlShortener.Api.csproj \
  --connection "Server=localhost\SQLEXPRESS;Database=UrlShortenerDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True;Encrypt=False"
```

4. Run API

```powershell
dotnet run --project .\src\UrlShortener.Api\UrlShortener.Api.csproj
```

By default, API can run on:

- http://localhost:5241
- https://localhost:7111

Swagger:

- http://localhost:5241/swagger
- https://localhost:7111/swagger

## Sample Requests

You can use this file:

- src/UrlShortener.Api/UrlShortener.Api.http

Or use cURL commands below.

Create short URL:

```bash
curl -X POST "http://localhost:5241/api/urls" \
  -H "Content-Type: application/json" \
  -d "{\"originalUrl\":\"https://learn.microsoft.com/dotnet\",\"customCode\":\"docsdotnet\",\"expiresAtUtc\":null}"
```

Resolve short URL (without redirect):

```bash
curl "http://localhost:5241/api/urls/docsdotnet"
```

Redirect short URL:

```bash
curl -i "http://localhost:5241/docsdotnet"
```

Health checks:

```bash
curl "http://localhost:5241/health/live"
curl "http://localhost:5241/health/ready"
```

## Related Documents

- HUONG-DAN-MIGRATION-LOCAL-SQLSERVER.md
