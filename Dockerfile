# Estágio 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src

COPY . .

# Compila o projeto em modo Release
RUN dotnet publish "AppCalculations/AppCalculations.csproj" -c Release -o /app/publish

# Exec runtime usando Multi-stage Build 
FROM mcr.microsoft.com/dotnet/runtime:8.0 AS final

WORKDIR /app

# Copia apenas o arquivo compilado, deixando o codigo fonte e SDK fora.
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "AppCalculations.dll"]