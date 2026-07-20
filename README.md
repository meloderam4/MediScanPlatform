# MediScan Platform

Enterprise Healthcare Platform with offline AI image analysis, doctor-patient collaboration, and multi-product commercial operations.

## Architecture

```
MediScanPlatform/
├── docs/                    # Architecture, database, API documentation
├── src/
│   ├── backend/             # ASP.NET Core 8 Clean Architecture
│   │   ├── MediScan.Domain/
│   │   ├── MediScan.Application/
│   │   ├── MediScan.Infrastructure/
│   │   ├── MediScan.API/
│   │   ├── MediScan.ImageProcessing/
│   │   └── MediScan.AI/
│   ├── mobile/              # Flutter app (Riverpod, offline AI)
│   └── web/
│       ├── website/         # Next.js public site (RTL, Persian)
│       └── admin/           # Next.js admin panel
├── docker/                  # Docker Compose + Dockerfiles
├── tests/                   # Unit + integration tests
├── deployment/              # CI/CD, K8s ready
└── MediScan.sln
```

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Mobile | Flutter, Riverpod, SQLite, Hive, TFLite, OpenCV |
| Backend | ASP.NET Core 8, EF Core, PostgreSQL, Redis, SignalR |
| Web | Next.js 15, TypeScript, TailwindCSS |
| Storage | MinIO, PostgreSQL |
| Jobs | Hangfire |
| AI | OpenAI, Azure AI, MAI-DxO (pluggable) |

## Quick Start

```bash
# Start infrastructure
cd docker && docker compose up -d postgres redis minio

# Run API
cd src/backend
dotnet ef database update --project MediScan.Infrastructure --startup-project MediScan.API
dotnet run --project MediScan.API

# Run website
cd src/web/website && npm install && npm run dev
```

**API:** http://localhost:5000/swagger  
**Default Admin:** `superadmin` / `Admin@123456`

## Completed Steps

1. **Architecture** — Clean Architecture, DDD bounded contexts, microservices-ready
2. **Database** — 49 tables, EF Core migrations, ER diagram
3. **Backend** — JWT auth, RBAC, CQRS, SignalR, Hangfire, Swagger
4. **Flutter** — Clean Architecture, Riverpod, offline AI engine, sync queue
5. **Admin Panel** — Next.js scaffold (port 3001)
6. **Website** — Next.js with RTL Persian, SEO, product pages
7. **Offline AI Engine** — Quality assessment, correction, alignment, color analysis
8. **Medical AI** — Pluggable providers (OpenAI, Azure, MAI-DxO)
9. **Testing** — Unit tests for auth, image processing, JWT
10. **Deployment** — Docker Compose, GitHub Actions CI/CD

## License

Proprietary — All rights reserved.
