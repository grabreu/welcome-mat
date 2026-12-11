# api

Requires the .NET 11 SDK and Docker. Run the commands from `apps/api`.

## Run

Copy `.env.example` to `.env` and set the password. Once, store the connection string with it:

```bash
dotnet user-secrets set "ConnectionStrings:SqlServer" "Server=127.0.0.1;Database=WelcomeMat;User Id=sa;Password=<password>;TrustServerCertificate=True" -p src/Api/WelcomeMat.Api
```

Then:

```bash
docker compose up -d --wait
dotnet tool restore
dotnet ef database update -p src/Modules/Identity/WelcomeMat.Modules.Identity -s src/Api/WelcomeMat.Api
dotnet run --project src/Api/WelcomeMat.Api
```

API reference: <http://localhost:5105>.

## Checks

```bash
dotnet format --verify-no-changes
dotnet test
docker build --tag welcome-mat-api .
```

## Deploy

A merge to `main` publishes the image to GHCR and deploys it to `prd`.
