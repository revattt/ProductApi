# ProductApi

A product management REST API built with ASP.NET Core (.NET 10), C#, Entity Framework Core, and SQL Server.

The project includes product and category management, user authentication, order handling, and a separate console application for generating test data.

## Tech Stack

- C# / ASP.NET Core (.NET 10)
- Entity Framework Core
- Microsoft SQL Server 2022
- JWT Authentication
- Docker & Docker Compose
- Bogus (test data generation)
- xUnit

## Features

- Product CRUD operations
- Category management
- Pagination, filtering, and sorting
- DTOs and request validation
- User registration and login
- JWT authentication
- Password hashing
- Order and OrderItem management
- SQL Server integration with EF Core migrations
- Docker setup for local development
- Separate data seeder for generating test records

## Project Structure

```text
ProductApi/
├── ProductApi/
│   ├── Controllers/
│   ├── Data/
│   ├── Dtos/
│   ├── Interfaces/
│   ├── Middleware/
│   ├── Migrations/
│   ├── Models/
│   ├── Repository/
│   ├── Services/
│   └── Program.cs
│
├── ProductApi.Seeder/
│   ├── Program.cs
│   └── DataSeeder.cs
│
├── ProductApi.Tests/
├── docker-compose.yml
└── ProductApi.sln
```

## Database

The application uses SQL Server with the following main entities:

- **AppUser** – User accounts and authentication details.
- **Category** – Product categories.
- **Product** – Product information and stock.
- **Order** – Orders placed by users.
- **OrderItem** – Products and quantities within an order.

Products belong to categories, users can have multiple orders, and orders contain multiple order items.

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- [SQL Server Management Studio](https://learn.microsoft.com/en-us/ssms/install/install)

### 1. Clone the repository

```bash
git clone <YOUR_REPOSITORY_URL>
cd ProductApi
```

### 2. Start Docker containers

```bash
docker compose up -d --build
```

### 3. Configure application settings

Set your SQL Server connection string and JWT configuration using user secrets or environment variables.

For local development, SQL Server is accessible at:

```text
localhost,14330
```

### 4. Apply migrations

```bash
dotnet ef database update
```

### 5. Run the API

```bash
dotnet run --project ProductApi
```

The Docker-hosted API is available at:

```text
http://localhost:8080
```

## Data Seeding

`ProductApi.Seeder` is a separate console application used to generate test data with Bogus.

It can generate categories, products, and users with randomized values, along with their database relationships.

Run it using:

```bash
dotnet run --project ProductApi.Seeder
```

The Seeder currently includes checks to prevent duplicate product and category seeding.

## Testing

Run the test suite using:

```bash
dotnet test
```

Postman and SQL Server Management Studio can also be used to verify API responses and database records.

## Roadmap

- [x] Product and category CRUD
- [x] Pagination, filtering, and sorting
- [x] User authentication with JWT
- [x] Order management
- [x] SQL Server and EF Core
- [x] Docker setup
- [x] Basic data seeding
- [ ] Larger test datasets and performance testing
- [ ] GitHub Actions
- [ ] Azure deployment

---

**Status:** Ongoing project.
