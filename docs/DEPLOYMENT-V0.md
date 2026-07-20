# MediScan — Deploy Website on Vercel / v0

This guide covers deploying **only the public website** (`src/web/website`) to Vercel or [v0.dev](https://v0.dev).  
The **ASP.NET Core backend** must be hosted separately (Azure, Railway, Docker VPS, etc.).

---

## English

### Prerequisites

- GitHub repository with this project pushed (see root `README.md`)
- A publicly reachable backend API URL (HTTPS recommended)
- Vercel account ([vercel.com](https://vercel.com)) or v0 account ([v0.dev](https://v0.dev))

### Option A — Deploy via Vercel (recommended)

1. Go to [vercel.com/new](https://vercel.com/new) and **Import Git Repository**.
2. Select your `MediScanPlatform` repo.
3. Configure the project:
   | Setting | Value |
   |---------|-------|
   | **Root Directory** | `src/web/website` |
   | **Framework Preset** | Next.js |
   | **Build Command** | `npm run build` (default) |
   | **Install Command** | `npm install` (default) |
4. Add **Environment Variables**:
   | Name | Example | Notes |
   |------|---------|-------|
   | `NEXT_PUBLIC_API_URL` | `https://api.yourdomain.com` | Must match your hosted backend |
5. Click **Deploy**. Vercel will build and publish the site.

### Option B — Deploy via v0

1. Open [v0.dev](https://v0.dev) and sign in.
2. Create or open a project and choose **Import from GitHub**.
3. Select the `MediScanPlatform` repository.
4. Set the app root to **`src/web/website`** (monorepo subdirectory).
5. In project settings, add:
   - `NEXT_PUBLIC_API_URL` = your production API URL
6. Deploy / publish when prompted. v0 uses Vercel infrastructure under the hood.

### Backend (separate hosting)

The website is static/SSR frontend only. You must deploy the API yourself:

```bash
# Local stack (development)
cd docker
docker compose up -d
```

For production, host `MediScan.API` with PostgreSQL, Redis, and MinIO.  
Set backend **CORS** to allow your Vercel domain, e.g. in `appsettings.json` or env:

```
Cors__Origins__0=https://your-site.vercel.app
```

See `deployment/DEPLOYMENT.md` for full backend checklist.

### Environment variables reference

| Variable | Required | Description |
|----------|----------|-------------|
| `NEXT_PUBLIC_API_URL` | Yes (production) | Base URL of MediScan.API |

Copy `src/web/website/.env.example` to `.env.local` for local dev.

### Troubleshooting

- **Build fails on Vercel** — confirm Root Directory is `src/web/website`, not repo root.
- **API calls fail in browser** — check `NEXT_PUBLIC_API_URL`, CORS on backend, and HTTPS mixed-content rules.
- **404 on routes** — App Router is used; no extra rewrites needed if root directory is correct.

---

## فارسی (Persian)

### پیش‌نیازها

- پروژه روی GitHub push شده باشد
- آدرس عمومی API بک‌اند (ترجیحاً HTTPS)
- حساب Vercel یا v0

### گزینه الف — استقرار با Vercel (پیشنهادی)

1. به [vercel.com/new](https://vercel.com/new) بروید و **Import Git Repository** را بزنید.
2. مخزن `MediScanPlatform` را انتخاب کنید.
3. تنظیمات پروژه:
   | تنظیم | مقدار |
   |-------|-------|
   | **Root Directory** | `src/web/website` |
   | **Framework** | Next.js |
4. **Environment Variables** را اضافه کنید:
   | نام | مثال |
   |-----|------|
   | `NEXT_PUBLIC_API_URL` | `https://api.yourdomain.com` |
5. **Deploy** را بزنید.

### گزینه ب — استقرار با v0

1. به [v0.dev](https://v0.dev) بروید و وارد شوید.
2. **Import from GitHub** را انتخاب کنید.
3. مخزن `MediScanPlatform` را انتخاب کنید.
4. مسیر ریشه اپ را **`src/web/website`** قرار دهید.
5. متغیر `NEXT_PUBLIC_API_URL` را با آدرس API تولیدی تنظیم کنید.
6. Deploy / Publish را انجام دهید.

### بک‌اند (جداگانه)

وب‌سایت فقط فرانت‌اند است. API باید جداگانه میزبانی شود:

- PostgreSQL، Redis، MinIO
- CORS بک‌اند باید دامنه Vercel را مجاز کند
- راهنمای کامل: `deployment/DEPLOYMENT.md`

### متغیرهای محیطی

| متغیر | الزامی | توضیح |
|-------|--------|-------|
| `NEXT_PUBLIC_API_URL` | بله (production) | آدرس پایه MediScan.API |

برای توسعه محلی: `src/web/website/.env.example` را به `.env.local` کپی کنید.

### رفع مشکل

- **خطای build** — Root Directory باید `src/web/website` باشد.
- **خطای API** — CORS و `NEXT_PUBLIC_API_URL` را بررسی کنید.
- **404** — مسیر ریشه monorepo را درست تنظیم کنید.

---

## Quick checklist

- [ ] Repo on GitHub
- [ ] Backend deployed and reachable
- [ ] `NEXT_PUBLIC_API_URL` set on Vercel/v0
- [ ] CORS updated on backend for frontend domain
- [ ] Root Directory = `src/web/website`
