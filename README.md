# KanDone API Project Overview

This project is a backend API built with ASP.NET Core, following a Clean Architecture approach. It is designed to manage tasks and projects, likely for a Kanban-style application.

## Technologies Used

- **Language:** C#
- **Framework:** .NET 8.0/9.0 (ASP.NET Core)
- **Architecture:** Clean Architecture (Api, Application, Domain, Infrastructure layers)
- **Database:** PostgreSQL (via Npgsql and Entity Framework Core)
- **ORM:** Entity Framework Core
- **Mediator Pattern:** MediatR
- **Validation:** FluentValidation
- **Containerization:** Docker (with `docker-compose`)

## Project Structure

The project is organized into several layers:

- **Api:** Contains the ASP.NET Core Web API endpoints, configurations, and controllers.
- **Application:** Holds application-specific logic, DTOs, commands, queries, handlers, and validators.
- **Domain:** Defines the core business entities, value objects, and interfaces (e.g., repositories).
- **Infrastructure:** Implements persistence concerns (Entity Framework Core `DbContext`, migrations, concrete repository implementations), and other infrastructure-related services.

## Getting Started

### Prerequisites

- .NET SDK (8.0 or 9.0)
- Docker & Docker Compose
- A PostgreSQL database instance (can be run via Docker Compose)

### Build and Run

1.  **Restore Dependencies:**

    ```bash
    dotnet restore KanDone.sln
    ```

2.  **Build the Project:**

    ```bash
    dotnet build KanDone.sln
    ```

3.  **Run with Docker Compose (Recommended):**
    This will build the Docker images and start the API and a PostgreSQL database.

    ```bash
    docker-compose up --build
    ```

    The API should be accessible on the configured port (usually `5000` or `5001` for HTTPS) after the services start.

4.  **Run Locally (without Docker Compose for API):**
    First, ensure you have a running PostgreSQL instance and update the connection string in `src/Api/appsettings.json` or `src/Api/appsettings.Development.json` if needed.
    ```bash
    cd src/Api
    dotnet run
    ```

### Database Migrations

If you need to apply or create new database migrations, navigate to the `src/Infrastructure` directory and use the Entity Framework Core CLI tools:

- **Add a new migration:**
  ```bash
  dotnet ef migrations add [MigrationName] --project ../Infrastructure/Infrastructure.csproj
  ```
- **Apply migrations to the database:**
  ```bash
  dotnet ef database update --project ../Infrastructure/Infrastructure.csproj
  ```

### API Documentation

Once the API is running, you can access the Swagger UI for API documentation and testing at `/swagger` (e.g., `https://localhost:5001/swagger`).
