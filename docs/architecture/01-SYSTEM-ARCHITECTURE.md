# MediScan Platform — Enterprise System Architecture

## 1. Executive Summary

MediScan is a modular, production-grade healthcare platform supporting offline medical image analysis, AI-assisted diagnostics, doctor-patient collaboration, and multi-product commercial operations. The architecture follows **Clean Architecture**, **SOLID**, **CQRS**, and is **microservices-ready**.

---

## 2. High-Level Architecture

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                           CLIENT APPLICATIONS                                │
├──────────────┬──────────────┬──────────────┬──────────────┬─────────────────┤
│ Flutter App  │ Next.js Web  │ Admin Panel  │ Doctor Panel │ Investment Portal│
│ (Android/iOS)│ (Public Site)│ (Next.js)    │ (Web/App)    │ (Next.js)        │
└──────┬───────┴──────┬───────┴──────┬───────┴──────┬───────┴────────┬────────┘
       │              │              │              │                │
       └──────────────┴──────────────┴──────────────┴────────────────┘
                                      │
                              HTTPS / WSS (SignalR)
                                      │
┌─────────────────────────────────────▼───────────────────────────────────────┐
│                         API GATEWAY (Future: YARP / Ocelot)                  │
└─────────────────────────────────────┬───────────────────────────────────────┘
                                      │
┌─────────────────────────────────────▼───────────────────────────────────────┐
│                    MediScan.API (ASP.NET Core 8/9)                           │
│  ┌─────────────┐ ┌─────────────┐ ┌─────────────┐ ┌─────────────────────────┐│
│  │ Auth Module │ │ Analysis    │ │ Chat/Call   │ │ Admin & Subscription    ││
│  │ (JWT+RBAC)  │ │ Module      │ │ Module      │ │ Module                  ││
│  └─────────────┘ └─────────────┘ └─────────────┘ └─────────────────────────┘│
└─────────────────────────────────────┬───────────────────────────────────────┘
                                      │
       ┌──────────────────────────────┼──────────────────────────────┐
       │                              │                              │
┌──────▼──────┐              ┌────────▼────────┐            ┌────────▼────────┐
│ PostgreSQL  │              │ Redis Cache     │            │ MinIO Storage   │
│ (Primary DB)│              │ (Sessions/Jobs) │            │ (Images/Files)  │
└─────────────┘              └─────────────────┘            └─────────────────┘
       │
┌──────▼──────────────────────────────────────────────────────────────────────┐
│                         BACKGROUND SERVICES (Hangfire)                       │
│  Sync Queue │ Report Generation │ Notification Dispatch │ AI Job Processing  │
└─────────────────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────────────────┐
│                    OFFLINE AI ENGINE (Flutter Native / C++)                  │
│  OpenCV │ TFLite │ ONNX Runtime │ Image Alignment │ Color Analysis          │
└─────────────────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────────────────┐
│                    CLOUD AI MODULE (Pluggable Providers)                     │
│  MAI-DxO │ OpenAI │ Azure AI │ Google Vertex AI │ Custom Medical AI          │
└─────────────────────────────────────────────────────────────────────────────┘
```

---

## 3. Bounded Contexts (Domain-Driven Design)

| Context | Responsibility | Future Microservice |
|---------|---------------|---------------------|
| **Identity & Access** | Auth, RBAC, OTP, QR registration, biometrics | `identity-service` |
| **User Management** | Profiles, workspaces, national ID verification | `user-service` |
| **Medical Analysis** | Image upload, offline sync, parameters, reports | `analysis-service` |
| **Image Processing** | Alignment, quality assessment, color analysis | `image-processing-service` |
| **Doctor Network** | Registration, verification, access requests | `doctor-service` |
| **Communication** | Chat, voice/video (WebRTC + SignalR) | `communication-service` |
| **Content & Training** | Videos, articles, product manuals | `content-service` |
| **Commerce** | Subscriptions, payments, products | `commerce-service` |
| **Notifications** | FCM push, email, in-app | `notification-service` |
| **Investment** | Proposals, contracts, investor portal | `investment-service` |
| **Administration** | System config, audit logs, reference images | `admin-service` |
| **AI Diagnostics** | External AI integration, risk scoring | `ai-service` |

---

## 4. Clean Architecture Layers

```
Presentation  →  MediScan.API, Flutter, Next.js
Application   →  MediScan.Application (CQRS Handlers, DTOs, Validators)
Domain        →  MediScan.Domain (Entities, Value Objects, Domain Events)
Infrastructure→  MediScan.Infrastructure (EF Core, Redis, MinIO, SignalR)
Cross-Cutting →  MediScan.Shared, MediScan.ImageProcessing, MediScan.AI
```

### Dependency Rule
- Domain has **zero** external dependencies
- Application depends only on Domain
- Infrastructure implements Application interfaces
- API depends on Application + Infrastructure (DI composition root)

---

## 5. Module Independence & Replaceability

Each module exposes:
1. **Interface contracts** in `MediScan.Application/Abstractions/{Module}/`
2. **Implementation** in `MediScan.Infrastructure/{Module}/`
3. **DI registration** via `IServiceCollection` extension methods
4. **Feature flags** for gradual rollout

Example — swapping AI provider:
```csharp
services.AddMedicalAiProvider<OpenAiMedicalProvider>();  // or AzureAiMedicalProvider
```

Example — swapping storage:
```csharp
services.AddObjectStorage<MinioObjectStorage>();  // or AzureBlobStorage
```

---

## 6. Authentication & Authorization

### JWT Flow
```
Client → POST /api/v1/auth/login → Access Token (15min) + Refresh Token (7d)
Client → API requests with Authorization: Bearer {accessToken}
Client → POST /api/v1/auth/refresh when access token expires
```

### RBAC Hierarchy
```
SuperAdmin → Admin → Support → Doctor → User
```

Permissions are **resource-action** based:
- `analysis:read`, `analysis:create`, `folder:share`
- Stored in `permissions` table, assigned via roles
- SuperAdmin can create custom roles with granular permissions

### QR Registration Flow
```
1. User scans product QR code
2. API validates QR → creates User + Workspace + temp credentials
3. SMS sent with username + temp password
4. User forced to complete profile + change password
5. Private workspace linked to product type
```

---

## 7. Offline-First Sync Architecture

```
┌──────────────┐     Offline      ┌──────────────────┐
│ Flutter App  │ ───────────────► │ Local SQLite/Hive│
│              │                  │ + TFLite Models  │
└──────┬───────┘                  └────────┬─────────┘
       │                                   │
       │         When Online               │
       └──────────────► Sync Queue ────────┘
                              │
                              ▼
                    POST /api/v1/sync/batch
                              │
                              ▼
                    Server reconciles by
                    client_id + timestamp + version
```

Conflict resolution: **Server wins** for config; **Last-write-wins** for user folders; **Merge** for analysis drafts.

---

## 8. Image Processing Pipeline

```
Raw Capture
    │
    ▼
Quality Assessment (blur, exposure, angle, shadow, reflection)
    │
    ▼
Auto-Correction (rotation, perspective, white balance, denoise)
    │
    ▼
Reference Image Alignment (feature detection → homography → warp)
    │
    ▼
Color Space Analysis (RGB, HSV, LAB, YCrCb)
    │
    ▼
Parameter Extraction (admin-defined calibration curves)
    │
    ▼
Report Generation (charts, trends, PDF)
    │
    ▼
Optional: Cloud AI Analysis (subscription-gated)
```

---

## 9. Real-Time Communication

| Feature | Technology |
|---------|-----------|
| Chat messaging | SignalR Hub (`/hubs/chat`) |
| Typing indicators | SignalR |
| Voice/Video calls | WebRTC (STUN/TURN) + SignalR signaling |
| Push notifications | Firebase Cloud Messaging |
| Online presence | Redis + SignalR groups |

---

## 10. Security Architecture

| Layer | Mechanism |
|-------|-----------|
| Transport | TLS 1.3 (HTTPS everywhere) |
| Authentication | JWT RS256 + Refresh Token rotation |
| Authorization | RBAC with policy-based handlers |
| Data at rest | AES-256 (MinIO SSE, SQLite SQLCipher) |
| Rate limiting | AspNetCoreRateLimit (Redis-backed) |
| Audit | All mutations logged to `audit_logs` |
| Input validation | FluentValidation + model binding |
| CORS | Whitelist per environment |
| Secrets | Environment variables / Azure Key Vault ready |

---

## 11. Scalability Strategy

### Phase 1 (Monolith)
Single ASP.NET Core deployment with modular boundaries.

### Phase 2 (Modular Monolith)
Extract Hangfire workers; separate SignalR hub service.

### Phase 3 (Microservices)
Extract bounded contexts behind API Gateway with:
- Event-driven communication (RabbitMQ / Azure Service Bus ready)
- Shared nothing databases per service
- Distributed tracing (OpenTelemetry ready)

### Horizontal Scaling
- Stateless API behind load balancer
- Redis for session/cache/pub-sub
- PostgreSQL read replicas
- MinIO distributed mode
- CDN for static assets and APK downloads

---

## 12. Technology Matrix

| Component | Technology | Version |
|-----------|-----------|---------|
| Mobile | Flutter + Riverpod | Latest Stable |
| Backend | ASP.NET Core | 8.0 (upgrade path to 9) |
| Database | PostgreSQL | 16+ |
| Cache | Redis | 7+ |
| Object Storage | MinIO | Latest |
| Search | Elasticsearch | Ready (Serilog sink) |
| Jobs | Hangfire | Latest |
| Real-time | SignalR | Built-in |
| Web | Next.js + TypeScript | 15+ |
| CSS | TailwindCSS | 4+ |
| Container | Docker + Compose | Latest |

---

## 13. UI/UX Design System

| Token | Value |
|-------|-------|
| Primary | Petrol Blue `#0F6B73` |
| Secondary | Dark Blue `#0A3D42` |
| Background Light | `#F8FAFB` |
| Background Dark | `#0D1117` |
| Surface | White / `#161B22` |
| Border Radius | 12px (components), 8px (inputs) |
| Typography | Inter (EN), Vazirmatn (FA) |
| Direction | LTR + RTL support |
| Theme | Material 3 with custom color scheme |

---

## 14. Repository Structure

```
MediScanPlatform/
├── docs/                    # Architecture, API, database docs
├── src/
│   ├── backend/             # .NET Clean Architecture
│   ├── mobile/              # Flutter application
│   ├── web/
│   │   ├── website/         # Public Next.js site
│   │   └── admin/             # Admin panel Next.js
│   └── ai-engine/           # Native image processing libs
├── docker/                  # Dockerfiles + compose
├── tests/                   # Unit + integration tests
├── deployment/              # K8s, CI/CD pipelines
└── MediScan.sln
```

---

## 15. API Versioning Strategy

- URL-based: `/api/v1/...`
- Header-based fallback: `X-Api-Version: 1`
- Swagger grouped by version
- Breaking changes require new version; old version deprecated with 6-month sunset

---

## 16. Observability

- **Logging**: Serilog → Console + File + Elasticsearch sink
- **Metrics**: Prometheus endpoints (future)
- **Tracing**: OpenTelemetry instrumentation (future)
- **Health checks**: `/health`, `/health/ready`, `/health/live`

---

## 17. Compliance Readiness

Architecture prepared for:
- HIPAA-aligned data handling (encryption, audit trails, access controls)
- GDPR (data export, deletion requests via admin)
- Medical device software documentation (IEC 62304 traceability via module boundaries)

---

*Document Version: 1.0.0 | Last Updated: 2026-07-19*
