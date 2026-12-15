# Day 54 – ASP.NET Core Backend Development

## Overview

Day 54 focuses on building ASP.NET Core Web APIs and understanding dependency injection, service lifetimes, configuration, the Options pattern, controllers, and service-based architecture.

## Projects

### 1. AddisEats.Api.Exercise

This project covers:

- Clock service and dependency injection
- Payment provider services
- Health endpoint
- Delivery configuration and endpoint
- Payment endpoint

### 2. AddisEats.Api

This project is the AddisEats menu API mini-project.

Features:

- Retrieve all menu items
- Retrieve a menu item by ID
- Filter menu items by category
- Configure default page size
- Create menu items
- Separate controllers, models, options, and services

## Technologies

- C#
- ASP.NET Core Web API
- .NET
- Dependency Injection
- Options Pattern
- HTTP

## Project Structure

```text
day54/
├── AddisEats.Api.Exercise/
│   ├── Controllers/
│   ├── Options/
│   ├── services/
│   ├── Program.cs
│   └── AddisEats.Api.Exercise.csproj
│
├── AddisEats.Api/
│   ├── Controllers/
│   ├── Models/
│   ├── Options/
│   ├── services/
│   ├── Program.cs
│   └── AddisEats.Api.csproj
│
└── README.md
```

## Running the Projects

Open a terminal in each project directory.

Restore dependencies:

```powershell
dotnet restore
```

Build:

```powershell
dotnet build
```

Run:

```powershell
dotnet run
```

## Learning Outcomes

- Understanding ASP.NET Core project organization.
- Registering services using dependency injection.
- Understanding service lifetimes.
- Using configuration and the Options pattern.
- Creating API controllers and HTTP endpoints.
- Separating application logic into services.

## Testing

Record the actual build and endpoint testing results here.

## Conclusion

Day 54 provides practical experience with ASP.NET Core Web API development, dependency injection, configuration, and service-based application architecture.
