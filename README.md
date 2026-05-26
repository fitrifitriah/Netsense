# ⚡ NetSense — AI-Powered Network Monitoring Platform

> A full-stack network monitoring platform built with **ASP.NET Core**, **ML.NET**, **SignalR**, **Vue.js**, **PostgreSQL**, and **Redis**.

---

## 🚀 Tech Stack

| Layer | Tech |
|---|---|
| Backend API | ASP.NET Core 10 Web API |
| Real-time | SignalR (WebSockets) |
| Background Jobs | Hangfire (every 30s) |
| AI / Anomaly Detection | ML.NET (IID Spike Detection + Z-Score) |
| Auth | JWT Bearer Tokens |
| ORM | Entity Framework Core 10 + PostgreSQL |
| Cache | Redis (StackExchange.Redis) |
| Frontend | Vue 3 + Vite + Chart.js + Pinia |
| Containerization | Docker + Docker Compose |

---

## 📁 Project Structure

```
netsense/
├── src/
│   ├── NetSense.Core/           ← Domain entities, interfaces
│   ├── NetSense.Shared/         ← DTOs, shared records
│   ├── NetSense.Infrastructure/ ← EF Core, repos, ML.NET, jobs, Redis
│   └── NetSense.API/            ← Controllers, SignalR, JWT, Program.cs
├── frontend/                    ← Vue 3 + Vite dashboard
├── docker-compose.yml
└── README.md
```

---

## 🏃 Running Locally (Development)

### Prerequisites
- .NET 10 SDK
- Node.js 18+
- Docker Desktop (for PostgreSQL + Redis)

### Step 1: Start PostgreSQL + Redis
```bash
docker compose up postgres redis -d
```

### Step 2: Run EF Core Migrations
```bash
cd src/NetSense.API
dotnet ef migrations add InitialCreate --project ../NetSense.Infrastructure
dotnet ef database update
```

### Step 3: Start the API
```bash
dotnet run --project src/NetSense.API
# API: http://localhost:5000
# Swagger: http://localhost:5000/swagger
# Hangfire: http://localhost:5000/hangfire
```

### Step 4: Start the Frontend
```bash
cd frontend
npm run dev
# Dashboard: http://localhost:5173
```

---

## 🐳 Running with Docker Compose (Full Stack)

```bash
docker compose up --build
```

- Frontend → http://localhost:3000
- API → http://localhost:5000
- Swagger → http://localhost:5000/swagger
- Hangfire Dashboard → http://localhost:5000/hangfire

---

## 🎯 Features

- **Monitor any target**: External URLs, IP addresses (ping), HTTP endpoints, DNS checks
- **Real-time updates**: Metrics pushed via SignalR every 30 seconds
- **AI anomaly detection**: ML.NET IID Spike Detection + Z-Score for latency spikes
- **Smart alerts**: Auto-fires when target goes offline or anomaly detected
- **JWT Authentication**: Secure multi-user access
- **Beautiful dashboard**: Dark mode, glassmorphism UI with live health cards
- **Hangfire jobs**: Configurable background monitoring intervals
- **Redis caching**: Fast metric lookups
- **Docker ready**: Single `docker compose up` deployment

---

## 📊 API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/auth/register` | Create account |
| POST | `/api/auth/login` | Get JWT token |
| GET | `/api/targets` | List all targets |
| POST | `/api/targets` | Add new target |
| DELETE | `/api/targets/{id}` | Remove target |
| GET | `/api/metrics/target/{id}` | Get metric history |
| GET | `/api/alerts` | Get active alerts |
| POST | `/api/alerts/{id}/acknowledge` | Acknowledge alert |

---

## 🧠 ML.NET Anomaly Detection

The `AnomalyDetectionService` uses two approaches:
1. **Streaming (real-time)**: Z-Score analysis — flags metrics > 3 standard deviations from the 30-minute mean
2. **Batch (historical)**: ML.NET IID Spike Detection pipeline for analyzing historical datasets

---

## 📝 Author

**Fitri Fitriah** — Telecommunication Engineer & Aspiring .NET Software Engineer
- Portfolio: https://github.com/fitrifitriah
- Built as a showcase project demonstrating: ASP.NET Core, Clean Architecture, ML.NET, SignalR, Docker
