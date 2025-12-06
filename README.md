# FoodSearchProject 🚀

[![.NET](https://img.shields.io/badge/.NET-8.0-blue)](https://dotnet.microsoft.com/)
[![Docker](https://img.shields.io/badge/Docker-Containers-blue)](https://www.docker.com/)

**FoodSearchProject** is a .NET 8 Web API for managing restaurants and menu items, powered by **PostgreSQL** and **Elasticsearch**. The project is fully containerized using **Docker**, making it easy to run locally or deploy.

---

## 🎬 Demo Video

<div align="center">
  <a href="https://youtu.be/UWJe4gKqGKI">
    <img src="https://img.youtube.com/vi/UWJe4gKqGKI/0.jpg" alt="Watch the demo" style="width:75%;">
  </a>
  
  **[▶️ Click here to watch the full walkthrough](https://youtu.be/UWJe4gKqGKI)**
</div>

---

## Features

- REST API for restaurants and menu items  
- Full-text search with Elasticsearch  
- Location, rating, delivery fee, and custom filters  
- Dockerized setup with PostgreSQL, Elasticsearch, Kibana, and API  

---

## Prerequisites

- [Docker](https://www.docker.com/get-started)  
- [Docker Compose](https://docs.docker.com/compose/install/)  

---

## Project Structure
```
FoodSearchProject/
│   README.md
│   docker-compose.yml
│   Dockerfile
└───FoodSearchApi/
    │   FoodSearchApi.csproj
    │   Program.cs
    │   Controllers/
    │   Models/
    │   Services/
    │   appsettings.json
```

## Quick Start

### 1. Clone the repository
```bash
git clone https://github.com/YourUsername/FoodSearchProject.git
cd FoodSearchProject
```

### 2. Start all services
```bash
docker-compose up -d
```

**Services started:**

| Service        | Port       |
| -------------- | ---------- |
| PostgreSQL     | 5432       |
| Elasticsearch  | 9200, 9300 |
| Kibana         | 5601       |
| FoodSearch API | 5000       |

### 3. Verify containers
```bash
docker ps
```

### 4. Access API

* Base URL: `http://localhost:5000`
* Example endpoints:
```
GET /restaurants
POST /index-menuitems
POST /index-restaurants
```

> Use [Postman](https://www.postman.com/) or [VS Code REST Client](https://marketplace.visualstudio.com/items?itemName=humao.rest-client) to test.

### 5. Access Kibana (optional)

* URL: `http://localhost:5601`
* Visualize and search Elasticsearch data.

---

## Environment Configuration

* Configured in `docker-compose.yml`:
```yaml
ASPNETCORE_ENVIRONMENT=Development
ASPNETCORE_URLS=http://+:8080
ConnectionStrings__PostgreSql=Host=postgres;Database=foodsearch;Username=food;Password=food
Elasticsearch__Url=http://elasticsearch:9200
Elasticsearch__MenuItemIndex=menuitems
Elasticsearch__RestaurantIndex=restaurants
```

* Default local settings in `appsettings.json`.

---

## Stop the Project
```bash
docker-compose down
```

> Preserves PostgreSQL and Elasticsearch volumes.

---

## Notes

* Avoid running multiple containers with the same names (`pg_local`, `es_local`, etc.) to prevent conflicts.
* To rebuild the API after code changes:
```bash
docker-compose build foodsearch_api
docker-compose up -d
```

---

## Author

Md Shihabuzzaman
