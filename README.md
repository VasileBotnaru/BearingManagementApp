# BearingManagementApp

A modern web application for bearing inventory and management built with Clean Architecture, CQRS via MediatR, and a decoupled Blazor Web App frontend.

---

## Solution Architecture

The project is split into two completely decoupled components that communicate exclusively over HTTPS:

### Backend (Standalone API)

- Domain: Contains the core enterprise entities, business rules, and repository interfaces. It has zero external dependencies.
- Application: Implements the business logic via CQRS Commands and Queries (MediatR), validation (FluentValidation), and DTOs.
- Infrastructure: Handles data access (Entity Framework Core, Unit of Work implementation), and database migrations.
- API: A standalone REST API project that exposes endpoints and forwards requests to the Application layer.

### Frontend (Blazor UI)

- Blazor.Server: The host project for the Blazor Web App (handles initial server-side rendering and SignalR connections).
- Blazor.Client: The WebAssembly (WASM) project running directly inside the user's browser.
- Shared: A global class library holding ViewModels and DTOs shared across to eliminate code duplication.

---

## Getting Started

### Prerequisites

- .NET 10 SDK (or newer)
- SQL Server Express / LocalDB

### Step 1: Clone the Repository

```bash
git clone https://github.com
cd BearingManagementApp
```

### Step 2: Database Configuration

0. Set BearingManagementApp.API as a Single Startup project
1. Open appsettings.json inside the BearingManagementApp.API project.
2. Adjust the DefaultConnection string to point to your SQL Server instance.
3. Apply migrations using the .NET CLI:

```bash
dotnet ef database update --project src/BearingManagementApp.Infrastructure --startup-project src/BearingManagementApp.API
```

### Step 3: Run the Application (API + Blazor)

Since the API is standalone, you need to boot both the API and the Blazor Server host simultaneously.

**Using Visual Studio:**

1. Right-click the Solution and select Configure Startup Projects...
2. Select Multiple startup projects.
3. Set Action to Start for both BearingManagementApp.API and BearingManagementApp.Blazor.Server.

**Using .NET CLI:**
Open a terminal for the API:

```bash
dotnet run --project src/BearingManagementApp.API
```

Open a separate terminal for Blazor:

```bash
dotnet run --project src/BearingManagementApp.Blazor.Server
```

---

## Testing

The solution includes a test suite using xUnit, Moq, and FluentAssertions to validate CQRS handlers using the Unit of Work pattern.

To execute all tests, run:

```bash
dotnet test
```

---

## Tech Stack

- Frontend: Blazor (Auto Render Mode: Server + WebAssembly)
- Backend: ASP.NET Core Web API, MediatR (CQRS), FluentValidation
- Data Access: Entity Framework Core, Unit of Work Pattern
- Testing Frameworks: xUnit, Moq, FluentAssertions
