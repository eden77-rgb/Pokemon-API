<div align="center">

# 🔴 PokéManager

### A first-generation Pokédex made to explore.

Search by name, filter by type or region, and open a detailed Pokémon card.

[🌐 Open the live Pokédex](https://pokemon-api-blazor.onrender.com/) · [⚡ Browse the API](https://pokemon-api-q06d.onrender.com/api/pokemon) · [💚 API health](https://pokemon-api-q06d.onrender.com/health)

<br />

<img src="docs/screenshots/welcome.png" alt="PokéManager welcome screen" width="820" />

</div>

---

## ✨ What you can do

- 🔎 **Find Pokémon by name** as you type.
- 🧬 **Filter the collection** by primary or secondary type.
- 🗺️ **Browse by region** with a separate region filter.
- 📖 **Open a detail card** with image, types, region, generation, and evolution information.
- 🔌 **Use the REST API** to list, fetch, create, update, or delete Pokémon.

The Blazor interface currently focuses on browsing and filtering. Create, update, and delete are implemented in the API, but do not have frontend screens yet.

## 🖼️ Take a look

<table>
  <tr>
    <td align="center"><strong>Pokédex</strong><br /><img src="docs/screenshots/pokedex.png" alt="Pokémon collection page" width="420" /></td>
    <td align="center"><strong>Search by name</strong><br /><img src="docs/screenshots/search-name.png" alt="Pokédex filtered by name" width="420" /></td>
  </tr>
  <tr>
    <td align="center"><strong>Filter by type</strong><br /><img src="docs/screenshots/search-type.png" alt="Pokédex filtered by type" width="420" /></td>
    <td align="center"><strong>Pokémon details</strong><br /><img src="docs/screenshots/pokemon-detail.png" alt="Pokémon detail page" width="420" /></td>
  </tr>
</table>

## 🧭 How it fits together

```text
Blazor WebAssembly
       │ HTTP + JSON
       ▼
ASP.NET Core Minimal API
       │ application service
       ▼
Repository + Entity Framework Core
       │
       ▼
SQLite (Render / Docker Compose) or SQL Server
```

| Project | Responsibility |
| --- | --- |
| `ServiceRequestApp.Blazor` | Web UI, search, filters, and API client |
| `ServiceRequestApp.Api` | HTTP endpoints, dependency setup, database startup, and CSV seeding |
| `ServiceRequestApp.Application` | DTOs, service and repository contracts, validation |
| `ServiceRequestApp.Service` | Pokémon application logic and entity-to-DTO mapping |
| `ServiceRequestApp.Domain` | Pokémon entity and Pokémon type enum |
| `ServiceRequestApp.Infrastructure` | EF Core context and SQL Server migrations |
| `ServiceRequestApp.Infrastructure.Sqlite` | SQLite provider migrations |

## 🚀 Live deployment

| Service | URL |
| --- | --- |
| 🖥️ Blazor frontend | [pokemon-api-blazor.onrender.com](https://pokemon-api-blazor.onrender.com/) |
| ⚡ API | [pokemon-api-q06d.onrender.com](https://pokemon-api-q06d.onrender.com/) |
| 💚 Health check | [`/health`](https://pokemon-api-q06d.onrender.com/health) |
| 📚 Pokémon collection | [`/api/pokemon`](https://pokemon-api-q06d.onrender.com/api/pokemon) |

The production frontend gets its API address from `src/ServiceRequestApp.Blazor/wwwroot/appsettings.Production.json`. The API CORS settings include the deployed frontend origin.

### 🗄️ Production database

Render runs the API with SQLite. Configure these environment variables on the API service:

```text
Database__Provider=Sqlite
ConnectionStrings__DefaultConnection=Data Source=/app/data/pokemon.db
```

Attach a Render persistent disk mounted at `/app/data` to keep database changes across restarts and redeployments. Without a persistent disk, the SQLite file stored in the container can be lost when the service restarts or is redeployed.

## 🧪 Run locally

### With Docker Compose

Requirements: Docker Engine or Docker Desktop with Docker Compose.

From the repository root:

```bash
docker compose up --build
```

| Service | Local address |
| --- | --- |
| 🖥️ Frontend | <http://localhost:8080> |
| ⚡ API | <http://localhost:5000> |
| 💚 Health check | <http://localhost:5000/health> |
| 📚 Pokémon collection | <http://localhost:5000/api/pokemon> |

Compose starts the API and frontend containers. The API uses SQLite at `/app/data/pokemon.db`, stored in the `pokemon_sqlite_data` Docker volume.

Stop the containers and keep the data:

```bash
docker compose down
```

Remove the containers and the local database volume:

```bash
docker compose down --volumes
```

## 🔌 API routes

| Method | Route | Description |
| --- | --- | --- |
| `GET` | `/health` | Returns the API health response |
| `GET` | `/api/pokemon` | Returns all Pokémon |
| `GET` | `/api/pokemon/{id}` | Returns one Pokémon, or `404` |
| `POST` | `/api/pokemon` | Creates a Pokémon |
| `PUT` | `/api/pokemon/{id}` | Updates a Pokémon |
| `DELETE` | `/api/pokemon/{id}` | Deletes a Pokémon |

Pokémon types are serialized as JSON strings. Create and update requests are validated in the application service.

## 🧰 Stack

### ⚙️ Backend

- 🟣 .NET 10 and C#
- 🌐 ASP.NET Core Minimal APIs
- 🧠 Layered architecture
- 🗄️ Entity Framework Core 10

### 🎨 Frontend

- ⚡ Blazor WebAssembly
- 🎨 Bootstrap

### 💾 Data

- 🪶 SQLite for Render and Docker Compose
- 🗄️ SQL Server as an alternative provider
- 📄 CsvHelper for importing `pokemons.csv` into an empty database
- 🔄 Separate EF Core migrations for SQLite and SQL Server

### 🐳 DevOps / Infrastructure

- 🐳 Docker
- 📦 Docker Compose
- 🌐 Nginx serves the published Blazor files in the frontend container
- 🚀 Render hosts the production frontend and API

## 👥 Authors

- **Eden** • [eden77-rgb](https://github.com/eden77-rgb/)
- **Enzo** • [enzzo95](https://github.com/enzzo95)

## 📄 License

MIT — see [`LICENSE`](LICENSE).
