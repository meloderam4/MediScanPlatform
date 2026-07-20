# MediScan Platform — Deployment Guide

## Prerequisites

- Docker & Docker Compose
- .NET 8 SDK
- Node.js 20+
- Flutter SDK (latest stable)
- PostgreSQL 16+ (or use Docker)

## Quick Start (Docker)

```bash
cd docker
docker compose up -d
```

Services:
| Service | URL |
|---------|-----|
| API | http://localhost:5000 |
| Swagger | http://localhost:5000/swagger |
| Website | http://localhost:3000 |
| Admin Panel | http://localhost:3001 |
| MinIO Console | http://localhost:9001 |
| Hangfire Dashboard | http://localhost:5000/hangfire |

## Manual Development Setup

### 1. Infrastructure

```bash
cd docker
docker compose up -d postgres redis minio
```

### 2. Backend API

```bash
cd src/backend
dotnet ef database update --project MediScan.Infrastructure --startup-project MediScan.API
dotnet run --project MediScan.API
```

Default admin: `superadmin` / `Admin@123456`

### 3. Website

```bash
cd src/web/website
npm install
npm run dev
```

### 4. Admin Panel

```bash
cd src/web/admin
npm install
npm run dev
```

### 5. Flutter App

```bash
cd src/mobile/mediscan_app
flutter pub get
flutter run
```

## Production Checklist

- [ ] Change JWT secret (`Jwt:Secret` in appsettings or env var)
- [ ] Configure PostgreSQL with SSL
- [ ] Set up MinIO with SSE encryption
- [ ] Configure SMS provider (Kavenegar/Twilio)
- [ ] Set AI provider API keys
- [ ] Enable HTTPS with reverse proxy (nginx/Traefik)
- [ ] Restrict Hangfire dashboard access
- [ ] Configure FCM for push notifications
- [ ] Set up Elasticsearch for log aggregation
- [ ] Configure backup strategy for PostgreSQL

## CI/CD (GitHub Actions)

See `.github/workflows/ci.yml` for automated build, test, and deploy pipeline.

## Kubernetes (Future)

Architecture is prepared for K8s deployment with separate deployments per bounded context.
