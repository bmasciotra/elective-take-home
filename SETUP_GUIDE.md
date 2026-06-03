# Setup Guide

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) (v20+ recommended)
- [PostgreSQL](https://www.postgresql.org/download/) (running locally)

## Project layout

```
elective/
├── backend/api/EL.API/       # API entry point & migrations
├── backend/business-logic/   # Services & DbContext
├── backend/business-interfaces/
├── backend/tests/EL.Tests/
└── frontend/
```

---

## Local development

### 1. Database

Create a PostgreSQL database named `elective`.

Set the connection string in `backend/api/EL.API/appsettings.Development.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=elective;Username=<user>;Password=<password>"
}
```

Apply migrations:

```bash
cd backend/api/EL.API
dotnet ef database update
```

### 2. Backend

```bash
cd backend/api/EL.API
dotnet run
```

- API: http://localhost:5188  
- Swagger: http://localhost:5188/swagger

### 3. Frontend

Set `baseURL` in `frontend/hooks/apiClient.ts` to your API URL (e.g. `http://localhost:5188`).

```bash
cd frontend
npm install
npm run dev
```

- UI: http://localhost:5173 (or the port Vite prints)

---

## Commands

**Backend** (from `backend/api/EL.API` unless noted)

| Command | Description |
| ------- | ----------- |
| `dotnet run` | Start the API |
| `dotnet ef database update` | Apply migrations |
| `dotnet test backend/tests/EL.Tests` | Run tests (from repo root) |

**Frontend** (from `frontend/`)

| Command | Description |
| ------- | ----------- |
| `npm run dev` | Dev server |
| `npm run build` | Production build |
| `npm run preview` | Preview production build |
| `npm run lint` | ESLint |

---

## Troubleshooting

| Issue | Fix |
| ----- | --- |
| Database connection failed | Confirm Postgres is running and `DefaultConnection` in `appsettings.Development.json` is correct |
| Port already in use | Backend uses port `5188` by default |
| UI not reaching API | Check `baseURL` in `frontend/hooks/apiClient.ts` |
| CORS errors | Allowed origins are in `backend/api/EL.API/Libs/Constants.cs` |
