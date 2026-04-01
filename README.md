# Bookly

A booking management API built with ASP.NET Core (.NET 10) + React/Vite frontend.

---

## Docker Setup

### Prerequisites

- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- Clone [Bookly.App](https://github.com/Pin-Chyan/Bookly.App) into the same parent directory, so it sits alongside `Bookly`, `Bookly.Entity`, `Bookly.Sql`, and `Bookly.Test`:

```
Bookly/
├── Bookly/
├── Bookly.App/
├── Bookly.Entity/
├── Bookly.Sql/
└── Bookly.Test/
```

### Quick Start

From the repo root:

```bash
docker compose up --build -d
```

This starts three services in the background:

| Service | URL | Description |
|---|---|---|
| API | `http://localhost:5244` | ASP.NET Core OData API |
| SQL Server | `localhost:1433` | SQL Server 2022 |
| db-init | — | Runs once to create tables and seed data, then exits |

The startup order is enforced: SQL Server must be healthy before `db-init` runs, and `db-init` must complete before the API starts.

### Dev Workflow (recommended)

Run the backend in Docker and the frontend locally for hot-reload:

```bash
# Terminal 1 — backend (starts once, stays running)
docker compose up --build -d

# Terminal 2 — frontend with hot-reload
cd Bookly.App
npm install
npm run dev
```

Frontend runs at `http://localhost:5173` and calls the API at `http://localhost:5244`.

### Common Commands

```bash
# Stop everything
docker compose down

# Restart only the API (e.g. after a code change)
docker compose up --build api -d

# View logs
docker compose logs api
docker compose logs db-init

# Full stack including the built frontend (port 3000)
docker compose --profile full up --build -d
```

### Credentials

**SQL Server**
- Host: `localhost:1433`
- User: `sa`
- Password: `Bookly_Pass1!`
- Database: `BookingsDB`

**Test accounts** (password shown, seeded by db-init)

| Email | Password | Role |
|---|---|---|
| `admin@admin.com` | `admin001` | Superuser |
| `operator@operator.com` | `operator001` | Operator |
| `client@client.com` | `client001` | Client |

---

## Local Issue

Bruno Documentation Issue: https://github.com/usebruno/bruno/issues/4949#issuecomment-3692973631
