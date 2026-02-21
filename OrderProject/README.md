# Order Management API

## Overview

This project is a RESTful Web API built using ASP.NET Core and Entity Framework Core.

It demonstrates clean layered architecture, business rule enforcement, and controlled order lifecycle management using enum-based state transitions.

---

## Tech Stack

- ASP.NET Core Web API (.NET)
- Entity Framework Core (Code First)
- SQL Server
- Dependency Injection
- Async / Await Programming
- Enum-based Domain Modeling
- Global Exception Middleware
- Swagger (OpenAPI)

---

## Architecture

Controller → Service Layer → DbContext → Database

- Controllers handle HTTP requests and map results to status codes.
- Services contain business logic and enforce order lifecycle rules.
- DbContext handles database interaction.
- Middleware handles centralized exception logging and response formatting.

---

## Order Lifecycle

Each order has a controlled status transition model:

- Pending → Completed
- Pending → Cancelled

Invalid transitions are prevented:

- Completed → Cancelled ❌
- Completed → Completed ❌
- Cancelled → Completed ❌

Lifecycle operations are handled through dedicated endpoints:

PATCH /api/order/{id}/complete  
PATCH /api/order/{id}/cancel  

---

## Features

- Create, Read, Update, Delete Orders
- Enum-based status modeling
- Controlled state transitions
- Business rule validation in service layer
- Proper HTTP status code mapping
- Global exception middleware
- Async database operations

---

## API Endpoints

### Create Order
POST /api/order

### Get All Orders
GET /api/order

### Get Order By ID
GET /api/order/{id}

### Update Order
PUT /api/order/{id}

### Delete Order
DELETE /api/order/{id}

### Complete Order
PATCH /api/order/{id}/complete

### Cancel Order
PATCH /api/order/{id}/cancel

---

## How to Run

1. Clone the repository
2. Configure connection string in `appsettings.json`
3. Run migrations:
	Add-Migration InitialCreate
    Update-Database
4. Run the project
5. Test endpoints using Swagger

---

## Purpose

This project was built to demonstrate backend development skills including:

- Clean architecture
- Enum-based domain modeling
- Service-layer business rule enforcement
- RESTful lifecycle endpoint design
- Centralized exception handling
- Async EF Core usage 