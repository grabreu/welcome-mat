# api

Requires the .NET 11 SDK and Docker. Run the commands from `apps/api`.

## Run

```bash
dotnet run --project src/WelcomeMat.Api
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
