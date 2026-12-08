
# Cars Ties – Distributed Car Auction Platform

Carsties is a cloud-native car auction application built using modern .NET microservices architecture and Next.js.

The project demonstrates the design, development, containerization and deployment of a distributed application using modern software engineering practices.

## Technology Stack

| Category | Technology |
|---|---|
| Backend | ASP.NET Core Web API, .NET |
| Frontend | Next.js, React, TypeScript |
| UI Framework | Tailwind CSS, shadcn/ui |
| Database | PostgreSQL |
| ORM | Entity Framework Core |
| Search Engine | Meilisearch |
| Message Broker | RabbitMQ |
| Identity | Duende IdentityServer |
| API Gateway | YARP Reverse Proxy |
| Containerization | Docker, Docker Compose |
| Orchestration | Kubernetes (planned) |
| Version Control | Git, GitHub |

## Architecture

The application follows a distributed microservices architecture with independently deployable services.

### Architectural Principles

- Microservices Architecture
- Separation of Concerns
- Event-Driven Communication
- Database Ownership per Service
- RESTful API Design
- Centralized Authentication and Authorization
- API Gateway Pattern
- Containerized Deployments
- Independent Service Scalability

## Microservices

| Service | Responsibility |
|---|---|
| Auction Service | Manages car auctions and auction lifecycle |
| Search Service | Provides search and filtering capabilities |
| Identity Service | Handles authentication and authorization |
| Gateway Service | Provides centralized API routing |
| Web Application | Provides the user-facing auction interface |

## System Architecture

```mermaid
flowchart TD
    User[User] --> Web[Next.js Web Application]
    Web --> Gateway[YARP API Gateway]
    Web --> Identity[Identity Service]

    Gateway --> Auction[Auction Service]
    Gateway --> Search[Search Service]

    Auction --> PostgreSQL[(PostgreSQL)]
    Identity --> IdentityDB[(Identity Database)]
    Search --> Meilisearch[(Meilisearch)]

    Auction --> RabbitMQ[RabbitMQ]
    RabbitMQ --> Search
```

## Repository Structure

```text
Carsties/
├── frontend/
│   └── web-app/
├── src/
├── specs/
├── .dockerignore
├── .gitignore
├── compose.yaml
├── Carsties.slnx
└── README.md
```

## Getting Started

### Prerequisites

- .NET SDK compatible with the solution
- Node.js and npm
- Docker
- Docker Compose
- Git

### Clone the Repository

```bash
git clone https://github.com/OmarSheikh1/Carsties.git
cd Carsties
```

### Environment Configuration

Create a `.env` file in the repository root and configure the environment variables required by `compose.yaml`.

Do not commit credentials, passwords or API keys to source control.

### Start Docker Services

```bash
docker compose up -d --build
```

### Verify Running Containers

```bash
docker compose ps
```

### View Service Logs

```bash
docker compose logs -f
```

### Stop Docker Services

```bash
docker compose down
```

### Run the Frontend Locally

```bash
cd frontend/web-app
npm install
npm run dev
```

Open the application at:

http://localhost:3000

## Security

- OAuth 2.0 and OpenID Connect
- JWT-based API authentication
- Protected API endpoints
- Environment-based secret configuration
- Centralized authentication and authorization

## Development Roadmap

- [ ] Complete auction management
- [ ] Complete search and filtering
- [ ] Implement bidding service
- [ ] Implement real-time notifications
- [ ] Implement role-based access control
- [ ] Add unit and integration tests
- [ ] Implement distributed logging and tracing
- [ ] Configure Kubernetes deployments
- [ ] Implement horizontal pod autoscaling
- [ ] Configure health checks and monitoring
- [ ] Implement CI/CD using GitHub Actions
- [ ] Explore Azure Kubernetes Service deployment

## Future Deployment Strategy

The application is designed to support deployment across multiple environments:

- Local development
- Docker Compose
- Linux-based VPS
- Kubernetes
- Azure Kubernetes Service (AKS)

The planned Kubernetes scaling strategy includes:

- Minimum replicas: 2
- Maximum replicas: 10
- Target CPU utilization: 75%
- Service-level load balancing
- Automated horizontal scaling

## Kubernetes Deployment Architecture

The following diagram illustrates the target Kubernetes
infrastructure, microservices, traffic routing, load balancing,
horizontal pod autoscaling and persistent storage.

![Kubernetes Deployment Architecture](docs/architecture/kubernetes-deployment.png)

### Infrastructure Stack

- Kubernetes (K3s)
- Traefik Ingress Controller
- YARP API Gateway
- ASP.NET Core Microservices
- PostgreSQL
- RabbitMQ
- Meilisearch
- Horizontal Pod Autoscaler (HPA)
- Persistent Volume Claims (PVC)
- ConfigMaps and Secrets

## Project Status

Under active development.

This project serves as a practical implementation of modern distributed systems, cloud-native architecture and full-stack application development.

## Author

**Omar Sheikh**

Software Architecture | Microservices | Cloud Engineering | AI-Native Development

- GitHub: https://github.com/OmarSheikh1
- LinkedIn: https://www.linkedin.com/in/sheikhoh/
