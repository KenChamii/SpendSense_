# SpendSense -KenChami

A full-stack personal finance app for tracking cash flow, budgets, and savings goals.

🔗 **Live Demo:** [spend-sense-ochre.vercel.app](https://spend-sense-ochre.vercel.app)

---

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Frontend | Angular 18, PrimeNG |
| Backend | ASP.NET Core (.NET 10) |
| Database | PostgreSQL (Supabase) |
| Hosting | Vercel (frontend), Render (backend) |

---

## Features

- JWT authentication (register / login)
- Transaction tracking with categories
- Monthly budget management with progress tracking
- Savings goals
- Dashboard with charts and spending insights

---

## Project Structure

```
SpendSense/
├── backend/        # ASP.NET Core Web API
├── frontend/       # Angular app
└── db/             # SQL schema and stored procedures
```

---

## Running Locally

### Prerequisites

- .NET 10 SDK
- Node.js 20 LTS
- Angular CLI 18 (`npm install -g @angular/cli`)
- PostgreSQL 15+

### 1. Database

Run the script in `db/schema.sql` against your local PostgreSQL instance:

```bash
psql -U postgres -f db/schema.sql
```

### 2. Backend

```bash
cd backend/SpendSense.API
```

Copy the example config and fill in your values:

```bash
cp appsettings.example.json appsettings.json
```

`appsettings.json` fields to fill:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=spendsense;Username=postgres;Password=YOUR_PASSWORD;Port=5432"
  },
  "Jwt": {
    "Key": "your-32-char-secret-key",
    "Issuer": "SpendSense",
    "Audience": "SpendSenseUsers",
    "ExpiryInDays": 7
  }
}
```

Then run:

```bash
dotnet run
# API + Swagger at http://localhost:5000/swagger
```

### 3. Frontend

```bash
cd frontend/spendsense-ui
npm install
ng serve
# App at http://localhost:4200
```

---

## Deployment

| Service | Purpose |
|---------|---------|
| [Supabase](https://supabase.com) | PostgreSQL database — run `db/schema.sql` in the SQL Editor |
| [Render](https://render.com) | Hosts the .NET backend — set env vars for connection string and JWT |
| [Vercel](https://vercel.com) | Hosts the Angular frontend — set `apiUrl` in `environment.ts` to your Render URL |

---

## Environment Variables (Render)

| Key | Value |
|-----|-------|
| `ConnectionStrings__DefaultConnection` | Supabase Npgsql connection string |
| `Jwt__Key` | Random 32+ character string |
| `Jwt__Issuer` | `SpendSense` |
| `Jwt__Audience` | `SpendSenseUsers` |
| `Jwt__ExpiryInDays` | `7` |
| `ASPNETCORE_URLS` | `http://0.0.0.0:$PORT` |
