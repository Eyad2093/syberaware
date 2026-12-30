# syntax=docker/dockerfile:1
# =============================================================================
#  SyberAware — single-container image (React 19 frontend + ASP.NET Core 8 API)
#  Used by Vercel's Container runtime. Build locally with:
#      docker build -t syberaware-dotnet .
#      docker run --rm -p 8080:80 syberaware-dotnet   ->  http://localhost:8080
# =============================================================================

# -----------------------------------------------------------------------------
# Stage 1: Build the React frontend (src/ibt-client -> /client/dist)
# -----------------------------------------------------------------------------
FROM node:22-alpine AS client-build
WORKDIR /client

# Install dependencies first (cached unless package*.json changes)
COPY src/ibt-client/package*.json ./
RUN npm install --no-audit --no-fund

# Copy the rest of the frontend and build it
COPY src/ibt-client/ ./
RUN npm run build

# -----------------------------------------------------------------------------
# Stage 2: Restore and publish the ASP.NET Core API (Release -> /app/publish)
# -----------------------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS api-build
WORKDIR /source

# Copy only the project files first so `dotnet restore` is cached
COPY src/IBT.API/IBT.API.csproj                       src/IBT.API/
COPY src/IBT.Application/IBT.Application.csproj       src/IBT.Application/
COPY src/IBT.Data/IBT.Data.csproj                     src/IBT.Data/
COPY src/IBT.Domain/IBT.Domain.csproj                 src/IBT.Domain/
COPY src/IBT.Infrastructure/IBT.Infrastructure.csproj src/IBT.Infrastructure/
RUN dotnet restore src/IBT.API/IBT.API.csproj

# Copy the backend source and publish
COPY src/IBT.API/            src/IBT.API/
COPY src/IBT.Application/    src/IBT.Application/
COPY src/IBT.Data/           src/IBT.Data/
COPY src/IBT.Domain/         src/IBT.Domain/
COPY src/IBT.Infrastructure/ src/IBT.Infrastructure/
RUN dotnet publish src/IBT.API/IBT.API.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

# -----------------------------------------------------------------------------
# Stage 3: Runtime image
# -----------------------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=api-build /app/publish ./
COPY --from=client-build /client/dist ./wwwroot

# Vercel routes traffic to port 80 by default. (If Vercel provides a PORT
# variable, Program.cs binds to that instead.)
ENV ASPNETCORE_URLS=http://+:80
ENV ASPNETCORE_ENVIRONMENT=Production

# Vercel containers have a read-only filesystem except /tmp. The template's
# unused SQLite database (EnsureCreated on startup) must live in /tmp, otherwise
# the app would crash on start. SyberAware itself stores no data.
ENV ConnectionStrings__DefaultConnection="Data Source=/tmp/ibt.db"

EXPOSE 80

ENTRYPOINT ["dotnet", "IBT.API.dll"]
