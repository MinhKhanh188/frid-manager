#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["src/MEFOBASE.Migrator/MEFOBASE.Migrator.csproj", "src/MEFOBASE.Migrator/"]
COPY ["src/MEFOBASE.EntityFrameworkCore/MEFOBASE.EntityFrameworkCore.csproj", "src/MEFOBASE.EntityFrameworkCore/"]
COPY ["src/MEFOBASE.Core/MEFOBASE.Core.csproj", "src/MEFOBASE.Core/"]
COPY ["src/MEFOBASE.Core.Shared/MEFOBASE.Core.Shared.csproj", "src/MEFOBASE.Core.Shared/"]
RUN dotnet restore "src/MEFOBASE.Migrator/MEFOBASE.Migrator.csproj"
COPY . .
WORKDIR "/src/src/MEFOBASE.Migrator"
RUN dotnet build "MEFOBASE.Migrator.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "MEFOBASE.Migrator.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MEFOBASE.Migrator.dll", "-s"]