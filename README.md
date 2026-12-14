# SmartQueueAPI

A REST API for managing customer queues, built with ASP.NET Core and PostgreSQL.

## Technologies

- C# / .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- Swagger
- Postman
- Docker and Docker Compose

## Features

- Customer queue management
- FIFO ordering
- Queue position tracking
- Customer status management
- Input validation
- Concurrent request handling

## Getting Started

### Run with Docker

Make sure Docker Desktop is running.

1. Clone the repository.
2. Copy `.env.example` to `.env`.
3. Set your PostgreSQL password in `.env`.
4. Run:

```bash
docker compose up --build -d
```

Database migrations are applied automatically.

Swagger: http://localhost:8080/swagger

To stop the containers:

```bash
docker compose down
```

### Run Locally

Requirements: .NET 8 SDK and PostgreSQL.

1. Create a PostgreSQL database named `smart_queue_db`.
2. Configure the connection string using .NET User Secrets.

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=smart_queue_db;Username=postgres;Password=YOUR_PASSWORD" --project SmartQueueAPI
```

3. Run `Update-Database` in Visual Studio Package Manager Console.
4. Start the application.

Swagger: https://localhost:7141/swagger

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| POST | /api/queue | Add a customer |
| GET | /api/queue | List waiting customers |
| GET | /api/queue/{id} | Get customer details and position |
| POST | /api/queue/next | Call the next customer |
| DELETE | /api/queue/{id} | Remove a customer |
| PATCH | /api/queue/{id}/complete | Complete customer service |

## Queue Statuses

Waiting → Serving → Completed

## Concurrency

The next customer is selected inside a database transaction using PostgreSQL's `FOR UPDATE SKIP LOCKED`.

The selected row remains locked until the transaction is committed. Other concurrent requests skip locked rows and select the next available customer.

This prevents two operators from calling the same customer.

## Testing

- API endpoints tested using Swagger.
- GET and POST requests tested using Postman.
- Parallel requests returned different customer IDs.
- With one waiting customer, two parallel requests returned one successful response and one 404 response.
- Docker setup tested with GET and POST requests.

The Postman collection is included in the repository. Set `baseUrl` according to the running environment.

## Security

Database credentials are kept outside source control using User Secrets and environment variables.
