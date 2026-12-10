FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY global.json Directory.Build.props Directory.Packages.props ./
COPY src/Api/WelcomeMat.Api/WelcomeMat.Api.csproj src/Api/WelcomeMat.Api/
COPY src/Modules/Identity/WelcomeMat.Modules.Identity/WelcomeMat.Modules.Identity.csproj src/Modules/Identity/WelcomeMat.Modules.Identity/
COPY src/Modules/Identity/WelcomeMat.Modules.Identity.Contracts/WelcomeMat.Modules.Identity.Contracts.csproj src/Modules/Identity/WelcomeMat.Modules.Identity.Contracts/
COPY src/Modules/Notifications/WelcomeMat.Modules.Notifications/WelcomeMat.Modules.Notifications.csproj src/Modules/Notifications/WelcomeMat.Modules.Notifications/
COPY src/Modules/Notifications/WelcomeMat.Modules.Notifications.Contracts/WelcomeMat.Modules.Notifications.Contracts.csproj src/Modules/Notifications/WelcomeMat.Modules.Notifications.Contracts/
COPY src/Modules/Profiles/WelcomeMat.Modules.Profiles/WelcomeMat.Modules.Profiles.csproj src/Modules/Profiles/WelcomeMat.Modules.Profiles/
COPY src/Modules/Profiles/WelcomeMat.Modules.Profiles.Contracts/WelcomeMat.Modules.Profiles.Contracts.csproj src/Modules/Profiles/WelcomeMat.Modules.Profiles.Contracts/
RUN dotnet restore src/Api/WelcomeMat.Api

COPY .editorconfig ./
COPY src/ src/
RUN dotnet publish src/Api/WelcomeMat.Api --configuration Release --no-restore --output /app

FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /app .

USER $APP_UID
ENTRYPOINT ["dotnet", "WelcomeMat.Api.dll"]
