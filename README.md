# Online Job Vacancy and Application Management System

A comprehensive full-stack web application for managing job vacancies and applications. Built with ASP.NET Core, React, TypeScript, and Microsoft SQL Server.

## 📋 Project Overview

This system manages job postings, applications, and user profiles across three main roles:
- **Administrators**: System oversight and user management
- **Employers/Recruiters**: Post jobs and manage applications
- **Job Seekers/Applicants**: Search and apply for positions

## 🏗️ Architecture

The project follows **Modular Monolith** architecture with **Clean Architecture** principles:

```
Domain Layer (Business Rules)
  ↓
Application Layer (Business Logic)
  ↓
Infrastructure Layer (Data Access, External Services)
  ↓
API Layer (REST Endpoints)
```

## 🛠️ Technology Stack

### Backend
- **Framework**: ASP.NET Core 8.0
- **Database**: Microsoft SQL Server
- **ORM**: Entity Framework Core
- **Authentication**: ASP.NET Core Identity
- **API**: RESTful with Swagger/OpenAPI
- **Testing**: xUnit

### Frontend
- **Framework**: React 18+ with TypeScript
- **Build Tool**: Vite
- **Styling**: Tailwind CSS + shadcn/ui
- **State Management**: TanStack Query
- **Forms**: React Hook Form + Zod validation
- **Routing**: React Router
- **HTTP Client**: Axios
- **Testing**: React Testing Library + Playwright E2E
- **Icons**: Lucide React

## 📁 Project Structure

```
OnlineJobVacancy/
├── Backend/
│   ├── OnlineJobVacancy.sln
│   ├── src/
│   │   ├── OnlineJobVacancy.Domain/           # Entities, enums, business rules
│   │   ├── OnlineJobVacancy.Application/      # Use cases, DTOs, interfaces
│   │   ├── OnlineJobVacancy.Infrastructure/   # Data access, external services
│   │   └── OnlineJobVacancy.API/              # Controllers, middleware, configuration
│   └── tests/
│       ├── OnlineJobVacancy.UnitTests/        # Unit tests
│       └── OnlineJobVacancy.IntegrationTests/ # Integration tests
│
├── Frontend/
│   └── online-job-vacancy/                    # React + Vite application
│       └── src/
│           ├── app/                           # App initialization
│           ├── components/                    # Reusable UI components
│           ├── features/                      # Feature modules
│           ├── hooks/                         # Custom React hooks
│           ├── services/                      # API services
│           ├── types/                         # TypeScript types
│           ├── utils/                         # Utility functions
│           └── styles/                        # Global styles
│
├── Database/
│   ├── Design/                                # ERD and data dictionary
│   ├── Scripts/                               # SQL migration scripts
│   └── SeedData/                              # Initial data
│
├── Documentation/
│   ├── SRS/                                   # Software Requirements Specification
│   ├── Architecture/                          # Architecture documentation
│   ├── API/                                   # API documentation
│   ├── Database/                              # Database schema docs
│   ├── Testing/                               # Testing strategy
│   └── UserManual/                            # User guides
│
├── .gitignore
├── README.md
└── docker-compose.yml                         # Docker configuration (optional)
```

## 🚀 Getting Started

### Prerequisites
- **.NET SDK**: 8.0 or higher
- **Node.js**: 18 or higher
- **SQL Server**: 2019 or higher (or SQL Server Express)
- **Git**: Latest version

### Backend Setup

```bash
cd Backend
dotnet restore
dotnet build
dotnet run --project src/OnlineJobVacancy.API
```

The API will be available at `https://localhost:5001` with Swagger UI at `/swagger`.

### Frontend Setup

```bash
cd Frontend/online-job-vacancy
npm install
npm run dev
```

The frontend will be available at `http://localhost:5173`.

### Database Setup

1. Configure connection string in `Backend/src/OnlineJobVacancy.API/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=YOUR_SERVER;Database=OnlineJobVacancyDB;Trusted_Connection=true;"
   }
   ```

2. Apply migrations:
   ```bash
   cd Backend
   dotnet ef database update
   ```

## 📚 Key Features (SRS Requirements)

- **US-01**: Manage User Accounts
- **US-02**: Monitor Job Vacancies
- **US-03**: Employer Registration and Login
- **US-04**: Manage Employer Profile
- **US-05**: Publish and Manage Job Vacancies
- **US-06**: Review and Manage Job Applications
- **US-07**: Job Seeker Registration and Login
- **US-08**: Manage Personal Profile and CV
- **US-09**: Search and Browse Job Vacancies
- **US-10**: Apply for Job Vacancies
- **US-11**: Track Application Status

## 🧪 Testing

### Backend Unit Tests
```bash
cd Backend
dotnet test tests/OnlineJobVacancy.UnitTests
```

### Backend Integration Tests
```bash
cd Backend
dotnet test tests/OnlineJobVacancy.IntegrationTests
```

### Frontend Tests
```bash
cd Frontend/online-job-vacancy
npm run test
```

### E2E Tests
```bash
cd Frontend/online-job-vacancy
npm run test:e2e
```

## 🔗 API Documentation

Swagger UI provides interactive API documentation:
- Navigate to `https://localhost:5001/swagger` after starting the API

## 📝 Architecture Principles

1. **Layered Architecture**: Clear separation of concerns
2. **Dependency Injection**: Loosely coupled components
3. **SOLID Principles**: Maintainable and extensible code
4. **Async/Await**: Non-blocking operations
5. **DTOs**: Type-safe data transfer between layers
6. **Repository Pattern**: Centralized data access
7. **Clean Code**: Consistent naming and formatting

## 🔐 Security Considerations

- Passwords never hardcoded (use user secrets)
- CORS configured for frontend origin only
- Database connection strings in appsettings (not committed)
- Input validation and sanitization
- Authentication with ASP.NET Core Identity
- Authorization policies per feature

## 📦 Deployment

See `docker-compose.yml` for containerized deployment.

## 📞 Support

For issues or questions, please refer to the Documentation folder.

## 📄 License

This project is proprietary and confidential.

---

**Version**: 1.0 (Initial Setup)
**Last Updated**: December 2026
PwlCPAtiKfkdZl4aSI9AK5qXd
