# api

Requires the .NET 11 SDK and Docker. Run the commands from `apps/api`.

## Run

Once: copy `.env.example` to `.env`, set the password, and store the connection string with it, along with a JWT signing key:

```bash
dotnet user-secrets set "ConnectionStrings:SqlServer" "Server=127.0.0.1;Database=WelcomeMat;User Id=sa;Password=<password>;TrustServerCertificate=True" -p src/Api/WelcomeMat.Api
dotnet user-secrets set "Modules:Identity:Jwt:SigningKey" "<random string, 32+ characters>" -p src/Api/WelcomeMat.Api
dotnet tool restore
```

Then:

```bash
docker compose up -d --wait
dotnet ef database update --context AppIdentityDbContext -p src/Modules/Identity/WelcomeMat.Modules.Identity -s src/Api/WelcomeMat.Api
dotnet ef database update --context ProfilesDbContext -p src/Modules/Profiles/WelcomeMat.Modules.Profiles -s src/Api/WelcomeMat.Api
dotnet run --project src/Api/WelcomeMat.Api
```

API reference: <http://localhost:5105>. E-mails sent locally: <http://localhost:8025>.

## Commands

```bash
# checks
dotnet format --verify-no-changes
dotnet test
docker build --tag welcome-mat-api .

# new migration
dotnet ef migrations add <Name> --context AppIdentityDbContext -p src/Modules/Identity/WelcomeMat.Modules.Identity -s src/Api/WelcomeMat.Api
dotnet ef migrations add <Name> --context ProfilesDbContext -p src/Modules/Profiles/WelcomeMat.Modules.Profiles -s src/Api/WelcomeMat.Api

# update packages without major bumps
dotnet dotnet-outdated --version-lock Major --upgrade
```

## Deploy

A merge to `main` publishes the image to GHCR, applies the database migrations and deploys the image to `prd`.
