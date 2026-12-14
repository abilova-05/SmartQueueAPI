\# SmartQueueAPI



A REST API for managing customer queues, built with ASP.NET Core and PostgreSQL.



\## Technologies



\- C# / .NET 8

\- ASP.NET Core Web API

\- Entity Framework Core

\- PostgreSQL

\- Swagger

\- Postman

\- Docker and Docker Compose



\## Features



\- Customer queue management

\- FIFO ordering

\- Queue position tracking

\- Customer status management

\- Input validation

\- Concurrent request handling



\## Getting Started



\### Run with Docker



Make sure Docker Desktop is running.



1\. Clone the repository.

2\. Copy `.env.example` to `.env`.

3\. Set your PostgreSQL password in `.env`.

4\. Run:



```bash

docker compose up --build -d

```



Database migrations are applied automatically.



Swagger: http://localhost:8080/swagger



To stop the containers:



```bash

docker compose down

```



\### Run Locally



Requirements: .NET 8 SDK and PostgreSQL.



1\. Create a PostgreSQL database named `smart\_queue\_db`.

2\. Configure `ConnectionStrings:DefaultConnection` using .NET User Secrets.

3\. Run `Update-Database` in Visual Studio Package Manager Console.

4\. Start the application.



Swagger: https://localhost:7141/swagger



\## API Endpoints



| Method | Endpoint | Description |

|---|---|---|

| POST | /api/queue | Add a customer |

| GET | /api/queue | List waiting customers |

| GET | /api/queue/{id} | Get customer details and position |

| POST | /api/queue/next | Call the next customer |

| DELETE | /api/queue/{id} | Remove a customer |

| PATCH | /api/queue/{id}/complete | Complete customer service |



\## Queue Statuses



Waiting → Serving → Completed



\## Concurrency



The next customer is selected inside a database transaction using PostgreSQL's `FOR UPDATE SKIP LOCKED` to prevent concurrent requests from selecting the same customer.



\## Testing



\- API endpoints tested using Swagger.

\- GET and POST requests tested using Postman.

\- Parallel requests tested using PowerShell.

\- Docker setup tested with GET and POST requests.



The Postman collection is included in the repository. Import it into Postman and set `baseUrl` according to the running environment.



\## Security



Database credentials are kept outside source control using User Secrets and environment variables.

