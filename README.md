# GYMAPI - Gym Management System API

A comprehensive .NET 8.0 REST API for managing gym operations including members, trainers, workout plans, payments, attendance, memberships, and exercises.

## Project Structure

```
GYMAPI/
├── Controllers/           # API endpoints
├── Application/          # Business logic layer
│   ├── Contracts/       # Interfaces (repositories, services)
│   ├── DTOs/            # Data Transfer Objects
│   ├── Exceptions/      # Custom exceptions
│   ├── Mapping/         # AutoMapper profiles
│   ├── Services/        # Business services
│   └── Validation/      # FluentValidation validators
├── Domain/              # Core entities and enums
│   ├── Common/          # Base classes
│   ├── Entities/        # Domain models
│   └── Enums/           # Enumerations
├── Infrastructure/      # Data access layer
│   ├── Persistence/     # Database context and migrations
│   └── Repositories/    # Repository implementations
├── Middleware/          # Request/response middleware
├── Properties/          # Project configuration
├── Program.cs           # Application entry point
└── appsettings.json     # Configuration files
```

## Features

- **Member Management** - Create, read, update, delete member profiles
- **Trainer Management** - Manage trainer information and assignments
- **Workout Plans** - Create and manage workout plans with exercises
- **Memberships** - Handle gym membership tiers and renewals
- **Payments** - Track member payments and subscriptions
- **Attendance** - Record member attendance and gym visits
- **Exercises** - Manage exercise database and categorization

## Core Entities

- `Member` - Gym member/customer information
- `Trainer` - Trainer profiles and qualifications
- `WorkoutPlan` - Custom workout plans with exercises
- `WorkoutPlanExercise` - Exercise assignments within workout plans
- `Membership` - Membership details and types
- `Payment` - Payment transactions and records
- `AttendanceRecord` - Member attendance logs
- `Exercise` - Exercise catalog

## Technology Stack

- **.NET 8.0** - Latest .NET framework
- **Entity Framework Core** - ORM for database operations
- **AutoMapper** - Object mapping
- **FluentValidation** - Data validation
- **Dependency Injection** - Built-in .NET DI containers

## Getting Started

### Prerequisites

- .NET 8.0 SDK or later
- SQL Server or compatible database
- Visual Studio 2022 or VS Code

### Installation

1. Clone the repository
2. Navigate to the GYMAPI directory
3. Restore NuGet packages:
   ```bash
   dotnet restore
   ```

4. Update the database connection string in `appsettings.json`
5. Apply database migrations:
   ```bash
   dotnet ef database update
   ```

### Running the Application

```bash
dotnet run
```

The API will start and be accessible via the configured port (check `launchSettings.json`).

### API Testing

Use the provided `GYMAPI.http` file to test endpoints in VS Code with the REST Client extension.

## Architecture

This project follows a **layered/clean architecture** pattern:

- **Controllers** - Handle HTTP requests and responses
- **Services** - Implement business logic
- **Repositories** - Data access abstraction
- **DTOs** - Decouple API contracts from domain models
- **Validators** - Enforce business rules
- **Domain Entities** - Core business models
- **Database Context** - Entity Framework configuration

## Configuration

Key configuration files:

- `appsettings.json` - Production settings
- `appsettings.Development.json` - Development-specific settings
- `launchSettings.json` - Launch and debugging profiles

## Database Migrations

To create a new migration:
```bash
dotnet ef migrations add MigrationName
```

To update the database:
```bash
dotnet ef database update
```

## Contributing

- Follow the existing code structure and naming conventions
- Add DTOs for new entities
- Create validators for all DTOs
- Use AutoMapper for entity-to-DTO mapping
- Implement services for business logic
- Keep controllers thin and focused on HTTP concerns

## Project Files

- `GYMAPI.csproj` - Project file with dependencies
- `Program.cs` - Application bootstrap and configuration
- `GYMAPI.http` - HTTP requests for testing
