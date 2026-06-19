# FleetEye

Real-time fleet operations dashboard for B2B fleet operators, dispatchers, managers, and drivers. Provides live vehicle tracking, trip management, geofence alerts, maintenance scheduling, and operational reporting — all in one unified interface.

## Tech Stack

### Backend

- **C# / ASP.NET Core (.NET 8)** — Web API + SignalR for real-time streaming
- **Entity Framework Core** — ORM with SQLite provider
- **JWT Authentication** — HS256-signed bearer tokens

### Frontend

- **Vite + Vue 3 + TypeScript** — SPA with Composition API
- **Pinia** — State management
- **MapLibre GL** — Interactive fleet map

## Project Structure

```
fleeteye/
├── backend/
│   └── FleetEye.Api/          # ASP.NET Core Web API project
├── frontend/                   # Vite + Vue 3 SPA
├── docker-compose.yml          # Multi-service orchestration
├── .env.example                # Environment variable template
├── .gitignore
└── README.md
```

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/) and npm

### Running the Backend

```bash
cd backend/FleetEye.Api
dotnet run
```

The API starts on **http://localhost:5000**.

### Running the Frontend

```bash
cd frontend
npm install
npm run dev
```

The dev server starts on **http://localhost:5173**.

### Running with Docker Compose

```bash
docker compose up --build
```

- Frontend: http://localhost:3000
- Backend: http://localhost:5000
- PostgreSQL: localhost:5432

## Seeded Users

The application seeds three demo users on first run. Use these credentials to log in:

| Role       | Email                     | Password       |
| ---------- | ------------------------- | -------------- |
| Dispatcher | dispatcher@fleeteye.com   | Password123!   |
| Manager    | manager@fleeteye.com      | Password123!   |
| Driver     | driver@fleeteye.com       | Password123!   |

## API Endpoints

All endpoints are prefixed with `/api/v1`. Protected routes require a `Authorization: Bearer <token>` header.

### Authentication

| Method | Endpoint                  | Description              | Auth |
| ------ | ------------------------- | ------------------------ | ---- |
| POST   | `/api/v1/auth/login`      | Login and obtain JWT     | No   |

### Vehicles

| Method | Endpoint                        | Description                  | Auth |
| ------ | ------------------------------- | ---------------------------- | ---- |
| GET    | `/api/v1/vehicles?status=`      | List vehicles (filter by status) | Yes  |

### Trips

| Method | Endpoint                          | Description              | Auth |
| ------ | --------------------------------- | ------------------------ | ---- |
| POST   | `/api/v1/trips`                   | Create a new trip        | Yes  |
| PATCH  | `/api/v1/trips/{id}/status`       | Update trip status       | Yes  |

### Positions

| Method | Endpoint                  | Description                      | Auth |
| ------ | ------------------------- | -------------------------------- | ---- |
| POST   | `/api/v1/positions`       | Ingest a vehicle position update | Yes  |

### Geofences

| Method | Endpoint                  | Description              | Auth |
| ------ | ------------------------- | ------------------------ | ---- |
| POST   | `/api/v1/geofences`       | Create a geofence        | Yes  |
| GET    | `/api/v1/geofences`       | List all geofences       | Yes  |

### Maintenance

| Method | Endpoint                                | Description                  | Auth |
| ------ | --------------------------------------- | ---------------------------- | ---- |
| POST   | `/api/v1/maintenance-plans`             | Create a maintenance plan    | Yes  |
| GET    | `/api/v1/maintenance-plans?vehicle_id=` | List plans for a vehicle     | Yes  |
| POST   | `/api/v1/service-records`               | Record a completed service   | Yes  |

### Reports

| Method | Endpoint                                | Description                        | Auth |
| ------ | --------------------------------------- | ---------------------------------- | ---- |
| GET    | `/api/v1/reports/utilization?date=`     | Daily utilization report           | Yes  |

### Drivers (Mobile-Web)

| Method | Endpoint                                          | Description                  | Auth |
| ------ | ------------------------------------------------- | ---------------------------- | ---- |
| GET    | `/api/v1/drivers/{id}/trips`                      | Get driver's assigned trips  | Yes  |
| PATCH  | `/api/v1/drivers/{id}/trips/{trip_id}/status`     | Driver updates trip status   | Yes  |

### Access Control

| Method | Endpoint                  | Description              | Auth |
| ------ | ------------------------- | ------------------------ | ---- |
| POST   | `/api/v1/access/check`    | Check RBAC permission    | Yes  |

### Audit

| Method | Endpoint                                        | Description              | Auth |
| ------ | ----------------------------------------------- | ------------------------ | ---- |
| GET    | `/api/v1/audit/logs?user_id=&action=&date=`     | Retrieve audit logs      | Yes  |

### Health

| Method | Endpoint                  | Description              | Auth |
| ------ | ------------------------- | ------------------------ | ---- |
| GET    | `/api/v1/health/live`     | Liveness probe           | No   |
| GET    | `/api/v1/health/ready`    | Readiness probe          | No   |

### Real-Time (SignalR)

| Hub Path       | Methods                                  | Description                        |
| -------------- | ---------------------------------------- | ---------------------------------- |
| `/hubs/fleet`  | `onPosition`, `onTripUpdate`, `onAlert`  | Live vehicle positions and alerts  |

## Environment Variables

See [`.env.example`](.env.example) for the full list. Key variables:

| Variable               | Description                                      |
| ---------------------- | ------------------------------------------------ |
| `VITE_API_URL`         | Backend API base URL for the frontend             |
| `JWT_SECRET`           | Signing secret for JWT tokens (min 32 chars)      |
| `CORS_ALLOWED_ORIGINS` | Comma-separated allowed origins for CORS          |
| `POSTGRES_DB`          | PostgreSQL database name (Docker Compose)         |
| `POSTGRES_USER`        | PostgreSQL user (Docker Compose)                  |
| `POSTGRES_PASSWORD`    | PostgreSQL password (Docker Compose)              |

## License

This project is **private and proprietary**. All rights reserved. Unauthorized copying, distribution, or modification is strictly prohibited.
