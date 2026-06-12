#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY ["src/MEFOBASE.Web.Host/MEFOBASE.Web.Host.csproj", "src/MEFOBASE.Web.Host/"]
COPY ["src/MEFOBASE.Web.Core/MEFOBASE.Web.Core.csproj", "src/MEFOBASE.Web.Core/"]
COPY ["src/MEFOBASE.Application/MEFOBASE.Application.csproj", "src/MEFOBASE.Application/"]
COPY ["src/MEFOBASE.Application.Shared/MEFOBASE.Application.Shared.csproj", "src/MEFOBASE.Application.Shared/"]
COPY ["src/MEFOBASE.Core.Shared/MEFOBASE.Core.Shared.csproj", "src/MEFOBASE.Core.Shared/"]
COPY ["src/MEFOBASE.Core/MEFOBASE.Core.csproj", "src/MEFOBASE.Core/"]
COPY ["src/MEFOBASE.EntityFrameworkCore/MEFOBASE.EntityFrameworkCore.csproj", "src/MEFOBASE.EntityFrameworkCore/"]
COPY ["src/MEFOBASE.GraphQL/MEFOBASE.GraphQL.csproj", "src/MEFOBASE.GraphQL/"]
RUN dotnet restore "src/MEFOBASE.Web.Host/MEFOBASE.Web.Host.csproj"
COPY . .
WORKDIR "/src/src/MEFOBASE.Web.Host"
RUN dotnet build "MEFOBASE.Web.Host.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "MEFOBASE.Web.Host.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MEFOBASE.Web.Host.dll"]
