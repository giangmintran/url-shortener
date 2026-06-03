# Huong dan tao Migration va Update Database (Local SQL Server)

Tai lieu nay dung cho moi truong local SQL Server, khong dung Docker.

## 1) Dieu kien can

- SQL Server instance `SQLEXPRESS` dang chay tren may local.
- Chuoi ket noi local da duoc cau hinh trong [src/UrlShortener.Api/appsettings.Development.json](src/UrlShortener.Api/appsettings.Development.json).

Connection string dang dung:

```json
"SqlServer": "Server=localhost\\SQLEXPRESS;Database=UrlShortenerDb;TrustServerCertificate=True;MultipleActiveResultSets=True;Trusted_Connection=True;Encrypt=False"
```

## 2) Tao migration moi

Chay tai thu muc goc project (noi co file `UrlShortener.slnx`):

```powershell
dotnet ef migrations add <TenMigration> \
  --project .\src\UrlShortener.Infrastructure\UrlShortener.Infrastructure.csproj \
  --startup-project .\src\UrlShortener.Api\UrlShortener.Api.csproj \
  --output-dir Persistence\Migrations
```

Vi du:

```powershell
dotnet ef migrations add AddExpiredAtIndex \
  --project .\src\UrlShortener.Infrastructure\UrlShortener.Infrastructure.csproj \
  --startup-project .\src\UrlShortener.Api\UrlShortener.Api.csproj \
  --output-dir Persistence\Migrations
```

## 3) Update database

```powershell
dotnet ef database update \
  --project .\src\UrlShortener.Infrastructure\UrlShortener.Infrastructure.csproj \
  --startup-project .\src\UrlShortener.Api\UrlShortener.Api.csproj \
  --connection "Server=localhost\SQLEXPRESS;Database=UrlShortenerDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True;Encrypt=False"
```

Ghi chu:
- Co the bo `--connection` neu startup project da doc dung config local.
- Trong du an nay, dung `--connection` se on dinh hon khi chay `dotnet ef` tu CLI.

## 4) Lenh hay dung

Rollback migration chua apply:

```powershell
dotnet ef migrations remove \
  --project .\src\UrlShortener.Infrastructure\UrlShortener.Infrastructure.csproj \
  --startup-project .\src\UrlShortener.Api\UrlShortener.Api.csproj
```

Update den 1 migration cu the:

```powershell
dotnet ef database update <TenMigration> \
  --project .\src\UrlShortener.Infrastructure\UrlShortener.Infrastructure.csproj \
  --startup-project .\src\UrlShortener.Api\UrlShortener.Api.csproj \
  --connection "Server=localhost\SQLEXPRESS;Database=UrlShortenerDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True;Encrypt=False"
```

## 5) Troubleshooting nhanh

Neu gap loi ket noi SQL Server:

- Kiem tra service SQL Server da chay:

```powershell
Get-Service | Where-Object { $_.Name -match 'MSSQL' }
```

- Kiem tra ket noi nhanh voi sqlcmd:

```powershell
sqlcmd -S .\SQLEXPRESS -E -Q "SELECT @@SERVERNAME"
```
