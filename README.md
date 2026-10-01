# Forecourt

A car listing aggregator. One search across multiple car-sales sites, with normalised listings, duplicate matching, and price history. This repository is the foundation: a React app, an ASP.NET Core API, and PostgreSQL (Supabase in hosted environments).

The working name is Forecourt. It can change.

## Layout

```text
frontend/   Vite, React, TypeScript
backend/    ASP.NET Core Web API (.NET 9)
```

## Environment

Copy `.env.example` and set a Postgres connection string. Never commit real passwords.

| Variable | Where | Purpose |
| --- | --- | --- |
| `ConnectionStrings__Default` | API | Npgsql connection string |
| `DATABASE_URL` | API | Optional `postgres://` URI (Supabase). Used when the connection string above is empty |
| `FrontendOrigin` | API | Browser origin allowed by CORS |
| `VITE_API_URL` | Frontend | API base URL |

If neither connection variable is set, the API tries `127.0.0.1:5432`, database `caragg`, user `postgres`, password `postgres`.

### Supabase

1. Create a project.
2. Open **Project Settings → Database**.
3. Copy the URI or the host, user, and password.
4. Put them in `ConnectionStrings__Default` or `DATABASE_URL`.
5. SSL is required. The URI converter sets `SSL Mode=Require`.

The app uses Entity Framework Core and standard PostgreSQL. It does not call Supabase Auth, Storage, or Realtime. On startup the API applies EF migrations when it can reach the database.

## Run the API

Requires the [.NET 9 SDK](https://dotnet.microsoft.com/download).

```bash
cd backend
dotnet run --launch-profile http
```

Health check: [http://127.0.0.1:5088/api/health](http://127.0.0.1:5088/api/health)

## Pull live listings (HTML ingestion)

The API can scrape public listing pages and upsert them into Postgres. Sources:

| Source | Site | Method |
| --- | --- | --- |
| AutoTrader | autotrader.co.za | Search HTML + listing JSON-LD |
| Cars.co.za | cars.co.za | Search HTML (`__NEXT_DATA__`) |
| We Buy Cars | webuycars.co.za | Sitemap URLs + bot HTML JSON-LD |
| Toyota | automark.co.za (Toyota Automark) | Search JSON-LD |
| Hyundai | hyundai.co.za | Pre-owned browse HTML |
| Suzuki | nttsuzuki.co.za | Used stock HTML |

Run once (or on a schedule you configure separately):

```bash
cd backend
dotnet run --launch-profile http -- ingest
```

Tune limits in `backend/appsettings.json` under `Ingestion` (`MaxPagesPerSource`, `MaxListingsPerSource`, `RequestDelayMs`). Set `Ingestion:UseMockSeed` to `true` only if you want the old demo seed when the database is empty.

Respect each site’s terms of use and rate limits. Scrapers are best-effort and will break if a site changes its HTML.

## Run the frontend

```bash
cd frontend
npm install
npm run dev
```

App: [http://127.0.0.1:43123](http://127.0.0.1:43123)

## Hosting

- Frontend: Vercel. Set the project root to `frontend` and `VITE_API_URL` to the public API URL.
- API: a small .NET host such as Railway or Fly.io. Set `ConnectionStrings__Default` and `FrontendOrigin`.
- Database: Supabase PostgreSQL.

## What exists

- Optional mock catalogue (`Ingestion:UseMockSeed`) or live ingestion from the sources above.
- `GET /api/vehicles` with filters, sorting, and pagination. Search state lives in the query string.
- `GET /api/vehicles/{id}` includes comparable median, price history, and the other listings for that same vehicle.
- `GET /api/vehicles/compare?ids=` compares two or three cars.
- Saved vehicles and saved searches stay in the browser. Accounts and outbound alerts are not built.

Market figures use only listings in the database. A median is shown when at least three comparable cars exist. Comparable means the same make and model, within a year, the same fuel, transmission, and body when those are known, and mileage within 40,000 km. The same physical car is grouped only when the seed gives it one vehicle record and several source listings (shared VIN in the mock data).
