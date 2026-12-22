# API

Requires the .NET 11 SDK and Docker. Run the commands from `apps/api`.

## Run

Once, after setting the password in `.env` (from `.env.example`):

```powershell
dotnet tool restore
dotnet user-secrets set "ConnectionStrings:SqlServer" "Server=127.0.0.1;Database=WelcomeMat;User Id=sa;Password=$(Read-Host 'Password set in .env');TrustServerCertificate=True" -p src/WelcomeMat.Api
$bytes = New-Object byte[] 64; [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
dotnet user-secrets set "Jwt:SigningKey" ([Convert]::ToBase64String($bytes)) -p src/WelcomeMat.Api
```

Then:

```powershell
docker compose up -d --wait
dotnet ef database update -c EmailDbContext -p src/WelcomeMat.Email -s src/WelcomeMat.Api
dotnet ef database update -c UsersDbContext -p src/WelcomeMat.Users -s src/WelcomeMat.Api
dotnet run --project src/WelcomeMat.Api
```

The sign-in request returns `503` when the e-mail cannot be sent, including past the limit of 50 e-mails per UTC day (`Email:DailyLimit`).

API reference: <http://localhost:5105>. E-mails sent locally: <http://localhost:8025>.

## Commands

```powershell
# checks
dotnet format --verify-no-changes
dotnet build
dotnet test
docker build -t welcome-mat-api .

# new migration
dotnet ef migrations add (Read-Host "Migration name") -c EmailDbContext -p src/WelcomeMat.Email -s src/WelcomeMat.Api
dotnet ef migrations add (Read-Host "Migration name") -c UsersDbContext -p src/WelcomeMat.Users -s src/WelcomeMat.Api

# update packages without major bumps
dotnet outdated -u -vl Major
```

## Deploy

A merge to `main` publishes the image to GHCR, applies the database migrations and deploys the image to `prd`.
