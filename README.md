# XYZ Events – Full Stack Event Management System

A comprehensive, role-based Event Management System built using **ASP.NET Core Web API, Angular 20, Entity Framework Core, and Microsoft SQL Server**.

XYZ Events provides a centralized platform for creating, publishing, discovering, and managing events. It enables administrators, event organisers, and participants to manage the complete event lifecycle through a secure and user-friendly web application.

---

## Table of Contents

- [Project Overview](#1-project-overview)
- [Objectives](#2-project-objectives)
- [User Roles](#3-user-roles)
- [Features](#4-key-features)
- [Technology Stack](#5-technology-stack)
- [System Architecture](#6-system-architecture)
- [Project Structure](#7-project-structure)
- [Database Design](#8-database-design)
- [Application Workflow](#9-application-workflow)
- [Installation and Setup](#10-installation-and-setup)
- [Configuration](#11-configuration)
- [Running the Application](#12-running-the-application)
- [API Documentation](#13-api-documentation)
- [Testing](#14-testing)
- [CI/CD Pipeline](#15-cicd-pipeline)
- [Deployment](#16-deployment)
- [Security](#17-security)
- [Screenshots](#18-application-screenshots)
- [Future Scope](#19-future-scope)
- [Contributors](#20-contributors)

---

## 1. Project Overview

XYZ Events is a full-stack web application developed to simplify event management and automate the registration process.

The application supports multiple user roles with different permissions and responsibilities.

Users can browse available events, register for events, manage bookings, and access tickets. Event organisers can create and manage their events, while administrators have complete control over users, roles, events, and registrations.

The system follows a layered architecture, ensuring modularity, scalability, maintainability, and separation of concerns.

## 2. Project Objectives

- Develop a centralized event management platform.
- Provide secure authentication and role-based access.
- Simplify event creation and publishing.
- Automate participant registration and booking management.
- Prevent duplicate bookings and overbooking.
- Provide event organisers with tools to manage their events.
- Enable administrators to monitor overall application activity.
- Implement automated build, testing, and deployment workflows.

## 3. User Roles

The application supports three primary roles.

### 3.1 SuperAdmin

The SuperAdmin has complete administrative access.

Responsibilities:
- Manage users and user accounts.
- Assign and manage user roles.
- View and manage all events.
- Monitor event registrations.
- Access administrative dashboards.
- Oversee platform activities.

### 3.2 EventOrganiser

Event organisers are responsible for managing their own events.

Responsibilities:
- Create new events.
- Edit event details.
- Publish and manage events.
- Set event capacity and registration details.
- View participant registrations.
- Monitor bookings for their events.

### 3.3 Participant

Participants can discover and register for events.

Responsibilities:
- Browse published events.
- View event details.
- Register for available events.
- Complete payment for paid events.
- Access booking history.
- View and download tickets.
- Cancel eligible bookings.

## 4. Key Features

### 4.1 Authentication and User Management

- User registration and login.
- Secure password handling.
- JWT-based authentication.
- Role-based authorization.
- Protected routes and API endpoints.
- User profile management.

### 4.2 Event Management

- Create, update, view, and delete events.
- Publish and unpublish events.
- Manage event descriptions, dates, venues, and categories.
- Configure event capacity.
- View event details.
- Restrict organisers to managing their own events.

### 4.3 Event Registration and Booking

- Browse and register for available events.
- Validate event availability.
- Prevent duplicate registrations.
- Prevent registrations beyond event capacity.
- View booking history.
- Cancel eligible bookings.
- Maintain booking records.

### 4.4 Payment Management

- Secure payment processing through payment gateway integration.
- Handle successful and failed payment transactions.
- Maintain payment and booking status.
- Associate transactions with participant bookings.
- Support payment verification.

### 4.5 Ticket Management

- Generate tickets for confirmed bookings.
- Provide access to booking and ticket details.
- Allow participants to view and download tickets.
- Validate ticket ownership and booking status.

### 4.6 Administrative Dashboard

- Overview of platform activity.
- User and role management.
- Event management.
- Registration monitoring.
- Centralized administrative access.

### 4.7 Event Organiser Dashboard

- View created events.
- Manage event information.
- Monitor registrations.
- Track event capacity and availability.
- Access participant booking information.

### 4.8 Participant Dashboard

- View available events.
- Access registered events.
- View booking history.
- Manage eligible cancellations.
- Access confirmed tickets.

---

## 5. Technology Stack

| Layer | Technologies |
|---|---|
| Frontend | Angular 20 |
| Programming Language | TypeScript |
| UI | HTML5, SCSS |
| Backend | ASP.NET Core Web API |
| Framework | .NET 8 |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core |
| Authentication | JWT |
| API Documentation | Swagger / OpenAPI |
| Version Control | Git and GitHub |
| CI/CD | GitHub Actions |
| Cloud Platform | Microsoft Azure |
| Package Management | npm and NuGet |

---

## 6. System Architecture

The application follows a layered architecture that separates business logic, database operations, API communication, and user interface responsibilities.

```text
                  Angular Frontend
                         |
                         |
                  ASP.NET Core API
                         |
             -------------------------
             |           |           |
          Core      Infrastructure  Services
             |           |
             |      Entity Framework
             |           |
             -------- SQL Server
```

### Architecture Layers

**1. XYZEvents.API**
- Handles incoming HTTP requests.
- Contains API controllers.
- Manages authentication and authorization.
- Exposes RESTful endpoints.
- Handles request validation and responses.

**2. XYZEvents.Core**
- Contains core business entities.
- Defines interfaces and DTOs.
- Maintains application contracts.
- Keeps business logic independent of infrastructure.

**3. XYZEvents.Infrastructure**
- Implements repository and service interfaces.
- Handles database operations.
- Integrates Entity Framework Core.
- Manages data persistence and migrations.

**4. XYZEvents.Web**
- Contains the Angular frontend.
- Provides user interfaces and dashboards.
- Handles API communication.
- Implements routing, guards, and frontend services.

---

## 7. Project Structure

```text
XYZEvents/
│
├── XYZEvents.API/
│   ├── Controllers/
│   ├── Middleware/
│   ├── Properties/
│   └── Program.cs
│
├── XYZEvents.Core/
│   ├── Entities/
│   ├── DTOs/
│   ├── Interfaces/
│   └── Services/
│
├── XYZEvents.Infrastructure/
│   ├── Data/
│   ├── Repositories/
│   ├── Services/
│   └── Migrations/
│
├── XYZEvents.Web/
│   ├── ClientApp/
│   │   ├── src/
│   │   │   ├── app/
│   │   │   ├── assets/
│   │   │   └── environments/
│   │   ├── angular.json
│   │   └── package.json
│   │
│   └── XYZEvents.Web.csproj
│
├── .github/
│   └── workflows/
│       └── ci.yml
│
├── XYZEvents.sln
├── README.md
└── .gitignore
```

---

## 8. Database Design

The application uses Microsoft SQL Server as its relational database.

Entity Framework Core is used for database interaction and object-relational mapping.

The database manages information related to:

| Entity | Purpose |
|---|---|
| Users | Stores user account information. |
| Roles | Maintains application roles. |
| Events | Stores event details. |
| Registrations / Bookings | Maintains participant registrations. |
| Payments | Stores payment transaction details. |
| Tickets | Maintains ticket information. |

Relationships between entities maintain data consistency and support event registration, payment processing, and ticket generation.

---

## 9. Application Workflow

### Step 1: User Authentication
Users register or log in using their credentials. The application authenticates users and provides access according to their assigned roles.

### Step 2: Event Creation
Event organisers create events by providing event details, schedules, venues, and capacity.

### Step 3: Event Publishing
Organisers publish events, making them available to participants.

### Step 4: Event Discovery
Participants browse published events and view their details.

### Step 5: Registration and Payment
Participants register for events. Paid events proceed through the payment process.

### Step 6: Booking Confirmation
Successful registration and payment result in a confirmed booking.

### Step 7: Ticket Generation
Tickets are generated for confirmed bookings and made accessible to participants.

### Step 8: Event Administration
Organisers and administrators monitor events, bookings, and participant information through their respective dashboards.

---

## 10. Installation and Setup

### Prerequisites

Install the following software:

- .NET 8 SDK
- Node.js 22
- npm
- Angular CLI
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)
- Git

### Clone the Repository

```bash
git clone https://github.com/jyotsana20/XYZEvents.git
```

Navigate to the project directory:

```bash
cd XYZEvents
```

### Restore Backend Dependencies

```bash
dotnet restore XYZEvents.sln
```

### Install Frontend Dependencies

```bash
cd XYZEvents.Web/ClientApp
npm install
```

---

## 11. Configuration

### Database Configuration

Configure the SQL Server connection string in the appropriate local application configuration.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=XYZEventsDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Use your own SQL Server instance and credentials.

### JWT Configuration

Configure JWT authentication settings securely using local configuration or environment variables.

Do not commit secrets, database passwords, or private API keys to the repository.

### Payment Gateway Configuration

Configure the payment gateway credentials and callback or webhook settings using secure environment-specific configuration.

---

## 12. Running the Application

### Run the Backend

From the solution root:

```bash
dotnet build XYZEvents.sln
```

Navigate to the API project:

```bash
cd XYZEvents.API
```

Start the API:

```bash
dotnet run
```

### Run the Frontend

Open another terminal:

```bash
cd XYZEvents.Web/ClientApp
```

Install dependencies if not already installed:

```bash
npm install
```

Start Angular:

```bash
npm start
```

Frontend URL:

```text
http://localhost:4200
```

The backend URL and Swagger endpoint are determined by the API launch settings.

---

## 13. API Documentation

The backend exposes RESTful APIs through ASP.NET Core Web API.

Swagger / OpenAPI provides interactive API documentation for exploring and testing available endpoints.

API functionality is organized around:

- Authentication and user management.
- Event management.
- Event registration and bookings.
- Payment processing.
- Ticket management.
- Administrative operations.

The Swagger interface can be accessed through the configured API URL when the backend is running.

---

## 14. Testing

The application is validated through backend and frontend testing.

### Backend Testing
- API endpoint validation.
- Authentication and authorization checks.
- Event management validation.
- Registration and booking validation.
- Database operation testing.
- Payment and ticket workflow validation.

### Frontend Testing
- Component testing.
- Form validation.
- Routing and navigation.
- Role-based interface access.
- API integration testing.
- User workflow validation.

### Build Validation

Backend:

```bash
dotnet build XYZEvents.sln --configuration Release
```

Frontend:

```bash
npm run build
```

---

## 15. CI/CD Pipeline

GitHub Actions is used to automate the project's build and validation workflow.

Workflow file:

```text
.github/workflows/ci.yml
```

### Continuous Integration (CI)

The CI pipeline performs the following operations:

1. Checks out the source code.
2. Sets up the .NET 8 SDK.
3. Restores backend dependencies.
4. Builds the .NET solution.
5. Sets up Node.js.
6. Installs Angular dependencies.
7. Builds the Angular application.
8. Reports the workflow status.

The workflow is triggered automatically on pushes to the `main` branch and pull requests targeting `main`.

### Continuous Deployment (CD)

The deployment workflow automates application publishing and deployment to the configured Azure environment.

The deployment process includes:

- Building production-ready application artifacts.
- Publishing the backend application.
- Building the Angular frontend.
- Deploying application artifacts to Azure.
- Configuring environment-specific settings.
- Validating the deployed application.

---

## 16. Deployment

The application is deployed using Microsoft Azure cloud services.

The deployment environment provides:

- Cloud hosting for the backend API.
- Hosting for the Angular frontend.
- Database connectivity.
- Secure application configuration.
- Application monitoring and logging.
- Automated deployment through CI/CD workflows.

Environment-specific configuration and credentials are maintained securely and separately from the source code.

---

## 17. Security

Security is implemented across the frontend, backend, and database layers.

Key security measures include:

- JWT-based authentication.
- Role-based access control.
- Secure password storage.
- Protected API endpoints.
- Backend validation of user permissions.
- Organiser ownership validation.
- Event capacity validation.
- Prevention of duplicate registrations.
- Payment status verification.
- Ticket and booking ownership validation.
- Secure storage of application secrets.

---

## 18. Application Screenshots

Screenshots of the application can be added here to demonstrate the user interface and major workflows.

Suggested screenshots:

- Login and registration page.
- SuperAdmin dashboard.
- Event organiser dashboard.
- Participant dashboard.
- Event listing page.
- Event details page.
- Event creation form.
- Booking and registration page.
- Payment confirmation page.
- Ticket details page.

---

## 19. Future Scope

Potential improvements include:

- Advanced analytics and reporting.
- QR-code-based ticket verification.
- Automated email and SMS notifications.
- Advanced event recommendations.
- Mobile application integration.
- Improved scalability and performance.
- Additional payment gateway options.

---

## 20. Contributors

Project: XYZ Events – Event Management System

Repository: [XYZEvents on GitHub](https://github.com/jyotsana20/XYZEvents)

Program: Wipro COE – .NET Full Stack Capstone Project

---

XYZ Events – Simplifying Event Creation, Registration and Management.