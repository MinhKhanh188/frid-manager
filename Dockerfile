# =========================================================
# Stage 1: Build Angular frontend
# =========================================================
FROM node:18-alpine AS frontend-build
WORKDIR /app

# Native build tools for node-gyp deps
RUN apk add --no-cache python3 make g++ git

# Copy manifests first for layer caching
COPY angular/package.json angular/yarn.lock* angular/package-lock.json* ./

RUN if [ -f yarn.lock ]; then \
      yarn install --frozen-lockfile --network-timeout 600000; \
    else \
      npm ci --legacy-peer-deps; \
    fi

# Copy the rest of the Angular source
COPY angular/ .

ENV NODE_OPTIONS=--max_old_space_size=8192
RUN if [ -f yarn.lock ]; then yarn run publish; else npm run publish; fi

# =========================================================
# Stage 2: Build .NET backend
# =========================================================
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS backend-build
WORKDIR /src
COPY aspnet-core/ .

RUN dotnet restore src/MEFOBASE.Core.Shared/MEFOBASE.Core.Shared.csproj --disable-parallel \
 && dotnet restore src/MEFOBASE.Application.Shared/MEFOBASE.Application.Shared.csproj --disable-parallel \
 && dotnet restore src/MEFOBASE.Core/MEFOBASE.Core.csproj --disable-parallel \
 && dotnet restore src/MEFOBASE.Application/MEFOBASE.Application.csproj --disable-parallel \
 && dotnet restore src/MEFOBASE.Web.Core/MEFOBASE.Web.Core.csproj --disable-parallel \
 && dotnet restore src/MEFOBASE.Web.Host/MEFOBASE.Web.Host.csproj --disable-parallel \
 && dotnet restore src/MEFOBASE.EntityFrameworkCore/MEFOBASE.EntityFrameworkCore.csproj --disable-parallel \
 && dotnet restore src/MEFOBASE.GraphQL/MEFOBASE.GraphQL.csproj --disable-parallel \
 && dotnet restore src/MEFOBASE.Migrator/MEFOBASE.Migrator.csproj --disable-parallel \
 && dotnet restore src/MEFOBASE.Mobile.Shared/MEFOBASE.Mobile.Shared.csproj --disable-parallel

WORKDIR /src/src/MEFOBASE.Web.Host
RUN dotnet publish MEFOBASE.Web.Host.csproj -c Release -o /app/publish --no-restore \
 && mkdir -p /app/publish/ExcelTemplates \
 && (cp -r ExcelTemplates/* /app/publish/ExcelTemplates/ 2>/dev/null || true)

# =========================================================
# Stage 3: Runtime — nginx + dotnet under supervisord
# =========================================================
FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS final

# Install nginx, supervisor, locales
RUN apt-get update && apt-get install -y --no-install-recommends \
      nginx \
      supervisor \
      locales-all \
      curl \
    && rm -rf /var/lib/apt/lists/*

# Angular static files
RUN rm -rf /var/www/html && mkdir -p /usr/share/nginx/html
COPY --from=frontend-build /app/dist /usr/share/nginx/html

# .NET app
WORKDIR /app
COPY --from=backend-build /app/publish ./

# nginx config (frontend nginx.conf now targets 127.0.0.1:8081)
RUN rm -f /etc/nginx/sites-enabled/default /etc/nginx/conf.d/default.conf
COPY angular/nginx.conf /etc/nginx/conf.d/default.conf

# Supervisor config
COPY supervisord.conf /etc/supervisor/conf.d/supervisord.conf

# Permissions (OpenShift-friendly)
RUN chgrp -R 0 /app /usr/share/nginx/html /var/log/nginx /var/lib/nginx \
 && chmod -R g=u /app /usr/share/nginx/html /var/log/nginx /var/lib/nginx \
 && mkdir -p /var/run && chgrp 0 /var/run && chmod g=u /var/run

RUN apt-get update && apt-get install -y --no-install-recommends tzdata \
 && ln -fs /usr/share/zoneinfo/Asia/Ho_Chi_Minh /etc/localtime \
 && dpkg-reconfigure -f noninteractive tzdata \
 && rm -rf /var/lib/apt/lists/*
ENV TZ=Asia/Ho_Chi_Minh

# Only nginx is exposed to the outside world
EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=5s --start-period=60s --retries=3 \
  CMD curl -fsS http://127.0.0.1:8080/ || exit 1

CMD ["/usr/bin/supervisord", "-c", "/etc/supervisor/conf.d/supervisord.conf"]