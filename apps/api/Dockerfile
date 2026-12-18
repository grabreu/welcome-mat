FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY global.json Directory.Build.props Directory.Packages.props ./
COPY src/WelcomeMat.Api/WelcomeMat.Api.csproj src/WelcomeMat.Api/
COPY src/WelcomeMat.Email/WelcomeMat.Email.csproj src/WelcomeMat.Email/
COPY src/WelcomeMat.Users/WelcomeMat.Users.csproj src/WelcomeMat.Users/
COPY src/WelcomeMat.Users.Contracts/WelcomeMat.Users.Contracts.csproj src/WelcomeMat.Users.Contracts/
RUN dotnet restore src/WelcomeMat.Api

COPY .editorconfig ./
COPY src/ src/
RUN dotnet publish src/WelcomeMat.Api --configuration Release --no-restore --output /app

FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /app .

USER $APP_UID
ENTRYPOINT ["dotnet", "WelcomeMat.Api.dll"]
