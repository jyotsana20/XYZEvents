# XYZ Events – Event Management System

A full-stack Event Management System developed using **ASP.NET Core Web API, Angular, Entity Framework Core, and SQL Server**.

The application is designed to simplify event creation, publishing, registration, and participant management through a role-based platform.

## Project Overview

XYZ Events provides a centralized platform where administrators can manage users, event organisers can create and manage events, and participants can browse published events and manage their registrations.

The system replaces manual event management processes with a structured and secure web application.

## User Roles

The application supports three roles:

- **SuperAdmin:** Manages users, assigns roles, oversees events, and monitors registrations.
- **EventOrganiser:** Creates, edits, publishes, and manages their own events.
- **Participant:** Browses published events, registers for events, views booking history, and manages bookings.

## Key Features

- User registration and JWT-based authentication.
- Role-based access control.
- Event creation, editing, and publishing.
- Event capacity and registration management.
- Prevention of duplicate bookings.
- Participant booking history.
- Booking cancellation.
- Event organiser ownership restrictions.
- SuperAdmin dashboard and registration overview.
- Secure access to participant bookings and tickets.

## Technology Stack

| Component | Technology |
|---|---|
| Frontend | Angular 20, TypeScript, HTML, SCSS |
| Backend | ASP.NET Core Web API (.NET 8) |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core |
| Authentication | JWT |
| Architecture | Layered Architecture |
| Version Control | Git and GitHub |
| CI/CD | GitHub Actions |

## Project Architecture

The application follows a layered architecture:

```text
XYZ Events
    |
    |-- Angular Frontend
    |       |
    |       |-- Components
    |       |-- Services
    |       |-- Models
    |       |-- Route Guards
    |
    |-- ASP.NET Core Web API
    |       |
    |       |-- Controllers
    |       |-- Middleware
    |
    |-- Core Layer
    |       |
    |       |-- Entities
    |       |-- DTOs
    |       |-- Interfaces
    |
    |-- Infrastructure Layer
            |
            |-- Repositories
            |-- Services
            |-- Database Context
            |-- Migrations
```

## Getting Started

### Prerequisites

- .NET 8 SDK
- Node.js and npm
- Angular CLI
- Microsoft SQL Server

### 1. Clone the Repository

```bash
git clone YOUR_GITHUB_REPOSITORY_URL
cd XYZ-Events-Management-System
```

### 2. Backend Setup

Navigate to the API project:

```bash
cd XYZEvents.API
dotnet restore
```

Configure the SQL Server connection string in `appsettings.json`.

Apply database migrations:

```bash
dotnet ef database update
```

Run the backend:

```bash
dotnet run
```

### 3. Frontend Setup

Open another terminal:

```bash
cd XYZEvents.Web/ClientApp
npm install
npm start
```

The Angular application runs at:

`http://localhost:4200`

The backend API and Swagger interface are available according to the configured launch settings.

## Security

- JWT-based authentication.
- Role-based authorization.
- Backend ownership validation.
- Secure participant registration.
- Event capacity validation.
- Booking and ticket ownership checks.

## Future Enhancements

- Payment refund integration.
- Advanced reporting and report exports.
- Email notifications.
- Cloud deployment and monitoring.

## Project Status

Core event management, role-based access, authentication, and booking functionality have been implemented.

Database configuration, integration testing, CI/CD setup, and cloud deployment are part of the remaining project setup and validation.
