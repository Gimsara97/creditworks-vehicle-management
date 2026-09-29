# CreditWorks Vehicle Management

A full-stack vehicle management application developed as part of the CreditWorks Software Engineer technical assessment.

The application allows users to register vehicles, view and sort existing vehicles, and configure vehicle categories based on vehicle weight.

A key design decision is that a vehicle's category is **derived dynamically** from its weight and the current category configuration rather than being permanently stored against the vehicle. This means that when category weight boundaries change, existing vehicles are automatically classified according to the new configuration.

---

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Technology Stack](#technology-stack)
- [Solution Architecture](#solution-architecture)
- [Project Structure](#project-structure)
- [Domain Model](#domain-model)
- [Database Design](#database-design)
- [Vehicle Category Design](#vehicle-category-design)
- [Category Configuration](#category-configuration)
- [Validation](#validation)
- [API](#api)
- [Frontend Architecture](#frontend-architecture)
- [Testing Strategy](#testing-strategy)
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [Database Setup](#database-setup)
- [Running the Backend](#running-the-backend)
- [Running the Frontend](#running-the-frontend)
- [Running Tests](#running-tests)
- [Production Build](#production-build)
- [Important Design Decisions](#important-design-decisions)
- [Assumptions and Trade-offs](#assumptions-and-trade-offs)
- [Possible Future Improvements](#possible-future-improvements)

---

# Overview

CreditWorks Vehicle Management is a small full-stack application for managing vehicles and configurable vehicle weight categories.

The system supports:

- registering vehicles;
- retrieving registered vehicles;
- sorting vehicles;
- retrieving manufacturers;
- configuring vehicle categories;
- automatically determining a vehicle's category from its weight;
- dynamically reclassifying existing vehicles when category configuration changes;
- validating category configurations to prevent invalid ranges.

The solution deliberately uses a straightforward layered architecture rather than introducing unnecessary abstractions for the size of the application.

---

# Features

## Vehicle Management

Users can:

- add a new vehicle;
- provide an owner name;
- select a manufacturer;
- enter the year of manufacture;
- enter vehicle weight;
- view registered vehicles;
- view the dynamically calculated vehicle category;
- sort the vehicle list.

## Manufacturer Management

The application provides a predefined set of manufacturers that can be selected when registering a vehicle.

Initial manufacturer data includes:

- Mazda
- Mercedes
- Honda
- Ferrari
- Toyota

## Vehicle Categories

Vehicles are categorised according to configurable weight ranges.

The initial configuration is:

| Category | Minimum Weight | Maximum Weight |
|---|---:|---:|
| Light | 0 kg | 500 kg |
| Medium | 500 kg | 2500 kg |
| Heavy | 2500 kg | No upper limit |

The ranges use **half-open interval semantics**:

```text
Light   [0, 500)
Medium  [500, 2500)
Heavy   [2500, ∞)
```

Therefore:

```text
499.99 kg  -> Light
500 kg     -> Medium
2499.99 kg -> Medium
2500 kg    -> Heavy
```

This prevents ambiguity at category boundaries.

## Category Configuration

Users can modify the complete category configuration.

The application supports:

- updating existing categories;
- adding new categories;
- removing categories;
- changing category names;
- changing minimum and maximum weights;
- changing icon keys.

The complete configuration is validated before it is persisted.

---

# Technology Stack

## Backend

- .NET 10
- ASP.NET Core Web API
- C#
- Entity Framework Core
- SQL Server
- LINQ
- OpenAPI

## Frontend

- React
- TypeScript
- Vite
- Native Fetch API
- CSS

## Testing

- xUnit
- ASP.NET Core `WebApplicationFactory`
- Unit tests
- Integration tests

## Development Tools

- Visual Studio
- Visual Studio Code
- Git
- GitHub
- SQL Server tooling

---

# Solution Architecture

The backend is separated into three main projects:

```text
                    React Frontend
                          |
                          |
                     HTTP / JSON
                          |
                          v
                +-------------------+
                |  CreditWorks.Api  |
                +-------------------+
                          |
                          |
                          v
                +-------------------+
                | CreditWorks.Core  |
                +-------------------+
                          ^
                          |
                          |
              +--------------------------+
              | CreditWorks.Infrastructure|
              +--------------------------+
                          |
                          |
                          v
                     SQL Server
```

The goal of this structure is to provide clear separation of concerns without overengineering the assignment.

---

## CreditWorks.Core

`CreditWorks.Core` contains the core application and business concepts.

Responsibilities include:

- domain entities;
- business validation;
- category resolution;
- category configuration validation;
- business rules.

Examples include:

```text
Vehicle
VehicleCategory
Manufacturer
VehicleValidator
CategoryValidator
CategoryConfigurationValidator
VehicleCategoryResolver
```

Business rules are kept outside controllers wherever they benefit from independent testing and reuse.

---

## CreditWorks.Infrastructure

`CreditWorks.Infrastructure` contains persistence-related concerns.

Responsibilities include:

- Entity Framework Core;
- application `DbContext`;
- SQL Server configuration;
- entity configuration;
- relationships;
- indexes;
- constraints;
- seed data.

The infrastructure layer is responsible for how application data is persisted.

---

## CreditWorks.Api

`CreditWorks.Api` exposes the application through HTTP.

Responsibilities include:

- API controllers;
- request/response contracts;
- dependency injection configuration;
- CORS configuration;
- OpenAPI configuration;
- application startup.

Controllers primarily coordinate HTTP requests, validation, business rules, and persistence.

---

# Project Structure

The repository is structured approximately as follows:

```text
creditworks-vehicle-management/
|
+-- src/
|   |
|   +-- CreditWorks.Api/
|   |
|   +-- CreditWorks.Core/
|   |
|   +-- CreditWorks.Infrastructure/
|
+-- tests/
|   |
|   +-- CreditWorks.UnitTests/
|   |
|   +-- CreditWorks.IntegrationTests/
|
+-- frontend/
|   |
|   +-- src/
|   |   |
|   |   +-- api/
|   |   |
|   |   +-- components/
|   |   |
|   |   +-- pages/
|   |   |
|   |   +-- types/
|   |   |
|   |   +-- styles/
|   |
|   +-- package.json
|   +-- package-lock.json
|
+-- README.md
+-- .gitignore
+-- CreditWorks.sln
```

---

# Domain Model

The application contains three primary domain entities.

## Vehicle

Represents a registered vehicle.

Typical properties include:

```text
Id
OwnerName
ManufacturerId
YearOfManufacture
WeightKg
CreatedAtUtc
```

A vehicle stores its physical/business data but does **not** persist a category ID.

The category is calculated dynamically from `WeightKg`.

---

## Manufacturer

Represents a vehicle manufacturer.

Typical properties:

```text
Id
Name
```

A manufacturer can be associated with multiple vehicles.

Relationship:

```text
Manufacturer
     |
     | 1
     |
     | *
     v
Vehicle
```

---

## VehicleCategory

Represents a configurable weight category.

Typical properties:

```text
Id
Name
MinWeightKg
MaxWeightKg
IconKey
```

`MaxWeightKg` is nullable.

A `null` maximum means that the category has no upper weight limit.

For example:

```text
Heavy
MinWeightKg = 2500
MaxWeightKg = null
```

means:

```text
2500 kg and above
```

---

# Database Design

The primary database tables are:

```text
Manufacturers
Vehicles
VehicleCategories
```

## Manufacturers

```text
Manufacturers
--------------------------
Id
Name
```

Manufacturer names are unique.

---

## Vehicles

```text
Vehicles
--------------------------
Id
OwnerName
ManufacturerId
YearOfManufacture
WeightKg
CreatedAtUtc
```

`ManufacturerId` references `Manufacturers`.

Conceptually:

```text
Vehicles.ManufacturerId
          |
          v
Manufacturers.Id
```

---

## VehicleCategories

```text
VehicleCategories
--------------------------
Id
Name
MinWeightKg
MaxWeightKg
IconKey
```

Category names are unique.

Weight constraints are also enforced through application validation and database configuration where appropriate.

---

# Vehicle Category Design

One of the main design decisions in the application is that a vehicle does **not** store a `CategoryId`.

Instead, category membership is derived from:

```text
Vehicle.WeightKg
        +
Current VehicleCategory configuration
        |
        v
Resolved Category
```

For example:

```text
Configuration:

Light   [0, 500)
Medium  [500, 2500)
Heavy   [2500, infinity)

Vehicle weight:
2200 kg

Result:
Medium
```

If the configuration later changes to:

```text
Light   [0, 500)
Medium  [500, 2000)
Heavy   [2000, infinity)
```

the same vehicle becomes:

```text
2200 kg -> Heavy
```

No update to the vehicle record is required.

## Why CategoryId Is Not Stored

Persisting a category ID would duplicate derived state.

For example:

```text
Vehicle:
WeightKg = 2200
CategoryId = Medium
```

If the category configuration changed so that Heavy starts at 2000 kg, the persisted `CategoryId` would become stale.

By deriving the category dynamically:

```text
Category = Resolve(
    vehicle.WeightKg,
    currentCategoryConfiguration
)
```

the current configuration always determines the current category.

---

# Category Range Semantics

Categories use half-open ranges.

The rule is conceptually:

```text
MinWeightKg <= VehicleWeight
AND
(
    MaxWeightKg is null
    OR
    VehicleWeight < MaxWeightKg
)
```

For example:

```text
Light:
0 <= weight < 500

Medium:
500 <= weight < 2500

Heavy:
2500 <= weight
```

This ensures that a boundary value belongs to exactly one category.

For example:

```text
500 kg
```

does not belong to both Light and Medium.

It belongs only to:

```text
Medium
```

---

# Category Configuration

Category configuration is treated as a single logical configuration rather than as unrelated records.

The frontend submits the complete proposed configuration to:

```http
PUT /api/categories/configuration
```

The backend then:

```text
Receive complete configuration
          |
          v
Validate individual categories
          |
          v
Check duplicate names
          |
          v
Check duplicate IDs
          |
          v
Validate complete range configuration
          |
          v
Verify supplied IDs exist
          |
          v
Begin database transaction
          |
          +----------------+
          |                |
          v                v
    Update existing     Add new
          |
          v
    Remove omitted categories
          |
          v
      Save changes
          |
          v
         Commit
```

---

## Updating Existing Categories

An item containing an existing ID represents an existing category.

Example:

```json
{
  "id": 2,
  "name": "Medium",
  "minWeightKg": 500,
  "maxWeightKg": 2000,
  "iconKey": "airport_shuttle"
}
```

The existing category with ID `2` is updated.

---

## Adding Categories

An item without an ID represents a new category.

Example:

```json
{
  "name": "Large",
  "minWeightKg": 2000,
  "maxWeightKg": 4000,
  "iconKey": "local_shipping"
}
```

The API creates a new category.

---

## Removing Categories

The submitted configuration represents the desired final state.

If an existing category is omitted from the request, it is removed.

For example, if the database currently contains:

```text
1 - Light
2 - Medium
3 - Heavy
```

and the submitted configuration contains:

```text
1 - Light
3 - Heavy
```

category `2` is considered removed.

---

# Atomic Category Updates

A category configuration update may contain:

- updates;
- inserts;
- deletes.

These operations represent one logical business operation.

They are therefore executed inside a database transaction.

Conceptually:

```text
BEGIN TRANSACTION

UPDATE existing categories
INSERT new categories
DELETE removed categories
SAVE

Success -> COMMIT

Failure -> ROLLBACK
```

This prevents partially applied category configurations.

---

# Validation

Validation is intentionally performed at multiple levels.

```text
Frontend Validation
        |
        v
Backend / Business Validation
        |
        v
Database Constraints
```

Each layer has a different responsibility.

## Frontend Validation

Frontend validation provides immediate feedback and improves user experience.

Examples include:

- required owner name;
- manufacturer selection;
- valid year;
- positive vehicle weight;
- category name requirements;
- category range validation.

Frontend validation is **not** considered authoritative.

A client can bypass the React application and call the API directly.

---

## Backend Validation

The API enforces business rules regardless of which client calls it.

Examples include:

- valid vehicle input;
- valid category input;
- positive weight;
- valid category ranges;
- unique category names;
- valid category IDs;
- no duplicate category IDs;
- no gaps between categories;
- no overlapping categories.

---

## Category Configuration Validation

A category may be individually valid while the overall configuration is invalid.

For example:

```text
Light   0 - 500
Medium  600 - 2500
Heavy   2500 - infinity
```

Each category may have a valid minimum and maximum individually, but there is a gap:

```text
500 - 600
```

The configuration validator rejects this.

Similarly:

```text
Light   0 - 600
Medium  500 - 2500
```

contains an overlap:

```text
500 - 600
```

and is rejected.

A valid configuration requires adjacent boundaries to be continuous.

Conceptually:

```text
Current.MaxWeightKg == Next.MinWeightKg
```

---

# API

The backend exposes REST-style HTTP endpoints.

> Exact development ports depend on the local launch configuration.

## Vehicles

### Retrieve Vehicles

```http
GET /api/vehicles
```

Returns registered vehicles together with their manufacturer and dynamically resolved category information.

Sorting can be supplied using query parameters supported by the API.

Example:

```http
GET /api/vehicles?sortBy=weight&sortDirection=desc
```

---

### Create Vehicle

```http
POST /api/vehicles
```

Example request:

```json
{
  "ownerName": "John Smith",
  "manufacturerId": 1,
  "yearOfManufacture": 2022,
  "weightKg": 1850.50
}
```

The API:

1. validates the request;
2. verifies the manufacturer;
3. loads the current category configuration;
4. resolves the vehicle category;
5. stores the vehicle;
6. returns the created representation.

---

## Manufacturers

### Retrieve Manufacturers

```http
GET /api/manufacturers
```

Returns available manufacturers ordered by name.

---

## Categories

### Retrieve Categories

```http
GET /api/categories
```

Returns the current vehicle category configuration.

---

### Update Category Configuration

```http
PUT /api/categories/configuration
```

The request body is an array representing the complete desired configuration.

Example:

```json
[
  {
    "id": 1,
    "name": "Light",
    "minWeightKg": 0,
    "maxWeightKg": 500,
    "iconKey": "directions_car"
  },
  {
    "id": 2,
    "name": "Medium",
    "minWeightKg": 500,
    "maxWeightKg": 2500,
    "iconKey": "airport_shuttle"
  },
  {
    "id": 3,
    "name": "Heavy",
    "minWeightKg": 2500,
    "maxWeightKg": null,
    "iconKey": "local_shipping"
  }
]
```

The API validates and applies the complete configuration atomically.

---

# HTTP Status Codes

The API uses standard HTTP status codes where appropriate.

Examples include:

| Status | Meaning |
|---|---|
| `200 OK` | Successful retrieval or update |
| `201 Created` | Resource successfully created |
| `400 Bad Request` | Invalid request or configuration |
| `404 Not Found` | Requested resource does not exist |
| `409 Conflict` | Request conflicts with a uniqueness/domain constraint |
| `500 Internal Server Error` | Unexpected server failure |

For example, duplicate category names return a conflict response.

---

# OpenAPI

The backend exposes OpenAPI metadata in the development environment.

After starting the API, use the OpenAPI endpoint configured by the ASP.NET Core application to inspect the available endpoints and schemas.

The exact local URL depends on the port assigned by the launch configuration.

---

# CORS

The frontend and backend run on different origins during development.

For example:

```text
Frontend:
http://localhost:5173

Backend:
https://localhost:<API_PORT>
```

ASP.NET Core CORS configuration allows the expected frontend development origin to call the API.

The configuration is intentionally restricted rather than allowing arbitrary origins where possible.

---

# Frontend Architecture

The React application uses a simple layer-based structure.

```text
frontend/src/
|
+-- api/
|
+-- components/
|
+-- pages/
|
+-- types/
|
+-- styles/
```

This was chosen to keep the frontend easy to understand and proportional to the size of the application.

---

## API Layer

The `api` directory contains HTTP communication.

For example:

```text
httpClient.ts
vehicleApi.ts
manufacturerApi.ts
categoryApi.ts
```

`httpClient.ts` centralises common behaviour such as:

- API base URL;
- JSON headers;
- response handling;
- API error handling.

Feature-specific API modules then provide operations such as:

```text
getVehicles()
createVehicle()
getManufacturers()
getCategories()
updateCategoryConfiguration()
```

---

## Components

The `components` directory contains reusable UI components.

Examples include:

```text
AddVehicleForm
Loading
Layout
```

---

## Pages

The `pages` directory contains page-level components.

Examples:

```text
VehiclesPage
CategoriesPage
```

Pages coordinate:

- loading data;
- local state;
- API calls;
- user actions;
- page-level rendering.

---

## Types

The `types` directory contains TypeScript interfaces representing application and API contracts.

Examples include:

```text
Vehicle
Manufacturer
Category
CategoryConfigurationItem
```

This provides compile-time type checking and improves refactoring and IDE support.

---

## Styling

The application uses straightforward CSS rather than introducing a UI framework.

This keeps the frontend lightweight and avoids unnecessary dependencies for the scope of the assessment.

---

# Frontend State Management

The frontend primarily uses React's built-in:

```text
useState
useEffect
useCallback
```

Global state management such as Redux was intentionally not introduced because application state is small and primarily local to individual pages.

Adding a global state-management library would increase complexity without providing significant benefit for the current requirements.

---

# HTTP Client

The frontend uses the browser's native Fetch API.

A separate HTTP client abstraction handles common behaviour.

This avoids adding an additional HTTP dependency when the required operations are straightforward JSON requests.

---

# Environment Configuration

The frontend API base URL is provided using a Vite environment variable:

```env
VITE_API_BASE_URL=https://localhost:<API_PORT>
```

This avoids hard-coding environment-specific API addresses throughout the source code.

---

# Testing Strategy

The backend contains separate unit and integration test projects.

```text
tests/
|
+-- CreditWorks.UnitTests/
|
+-- CreditWorks.IntegrationTests/
```

---

## Unit Tests

Unit tests focus on isolated business rules.

Examples include category resolution and validation behaviour.

Important boundary cases include:

```text
499.99 kg -> Light
500 kg    -> Medium

2499.99 kg -> Medium
2500 kg    -> Heavy
```

Additional tests cover invalid scenarios such as non-positive vehicle weights and situations where no category matches.

Unit tests are:

- fast;
- isolated;
- deterministic;
- independent of HTTP and database infrastructure.

---

## Integration Tests

Integration tests verify multiple application components working together.

They exercise areas such as:

```text
HTTP
 |
 v
ASP.NET Core routing
 |
 v
Controller
 |
 v
Dependency Injection
 |
 v
Entity Framework Core
 |
 v
Database
```

A particularly important scenario verifies dynamic category resolution.

Example:

```text
Initial configuration:

Medium [500, 2500)
Heavy  [2500, infinity)

Vehicle:
2200 kg

Result:
Medium
```

The category configuration is then changed:

```text
Medium [500, 2000)
Heavy  [2000, infinity)
```

The same existing vehicle should then resolve as:

```text
Heavy
```

without updating the vehicle record itself.

This verifies the central design decision that category membership is derived rather than persisted.

---

# Prerequisites

Before running the project, install:

## Backend

- .NET 10 SDK
- SQL Server or SQL Server LocalDB

Verify the .NET SDK:

```bash
dotnet --version
```

The project was developed using .NET 10.

---

## Frontend

Install Node.js and npm.

Verify:

```bash
node --version
npm --version
```

---

# Getting Started

Clone the repository:

```bash
git clone <REPOSITORY_URL>
```

Navigate to the repository:

```bash
cd creditworks-vehicle-management
```

---

# Database Setup

The backend uses SQL Server through Entity Framework Core.

Review the connection string configuration in the ASP.NET Core application and update it if necessary for your local SQL Server environment.

A typical LocalDB connection string may look similar to:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=CreditWorksVehicleManagement;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

Use the actual connection string configuration expected by the project.

No credentials or production secrets should be committed to source control.

---

# Running the Backend

From the repository root:

```bash
dotnet restore
```

Build the solution:

```bash
dotnet build
```

Run the API:

```bash
dotnet run --project src/CreditWorks.Api
```

The terminal will display the HTTP/HTTPS address used by ASP.NET Core.

For example:

```text
https://localhost:<API_PORT>
```

Keep the API running while using the frontend.

---

# Running the Frontend

Open another terminal.

Navigate to:

```bash
cd frontend
```

Install dependencies:

```bash
npm install
```

Create a local environment file if required.

For example:

```text
frontend/.env
```

Configure the API address:

```env
VITE_API_BASE_URL=https://localhost:<API_PORT>
```

The port must match the ASP.NET Core API address displayed when the backend starts.

Start the React development server:

```bash
npm run dev
```

Vite normally displays an address similar to:

```text
http://localhost:5173
```

Open the displayed URL in a browser.

---

# Running Tests

From the repository root, run all backend tests:

```bash
dotnet test
```

This runs both:

```text
CreditWorks.UnitTests
CreditWorks.IntegrationTests
```

To run only unit tests:

```bash
dotnet test tests/CreditWorks.UnitTests
```

To run only integration tests:

```bash
dotnet test tests/CreditWorks.IntegrationTests
```

A successful run should report:

```text
failed: 0
```

---

# Production Build

## Backend

From the repository root:

```bash
dotnet build --configuration Release
```

---

## Frontend

From:

```text
frontend/
```

run:

```bash
npm install
npm run build
```

The production frontend output is generated by Vite in the configured build output directory, normally:

```text
dist/
```

---

# Manual Verification

The following scenarios are useful for verifying the application.

## Vehicle Category Boundaries

Create vehicles with:

```text
499.99 kg
500 kg
2499.99 kg
2500 kg
```

Expected:

```text
499.99 -> Light
500    -> Medium
2499.99 -> Medium
2500    -> Heavy
```

---

## Dynamic Reclassification

Create a vehicle weighing:

```text
2200 kg
```

With:

```text
Medium [500, 2500)
Heavy  [2500, infinity)
```

it should display:

```text
Medium
```

Change the configuration to:

```text
Medium [500, 2000)
Heavy  [2000, infinity)
```

The existing vehicle should now display:

```text
Heavy
```

without the vehicle being edited.

---

## Invalid Gap

The following configuration should be rejected:

```text
Light   0 - 500
Medium  600 - 2500
Heavy   2500 - infinity
```

because there is a gap between 500 and 600.

---

## Invalid Overlap

The following should also be rejected:

```text
Light   0 - 600
Medium  500 - 2500
Heavy   2500 - infinity
```

because the Light and Medium categories overlap.

---

# Important Design Decisions

## 1. Category Is Derived Rather Than Persisted

The category of a vehicle depends on:

```text
Vehicle weight
+
Current category configuration
```

Therefore category membership is calculated dynamically rather than stored as a foreign key on the vehicle.

This prevents stale category data when configuration boundaries change.

---

## 2. Half-Open Weight Ranges

Ranges use:

```text
[minimum, maximum)
```

rather than making both boundaries inclusive.

This prevents a boundary value from matching two categories.

For example:

```text
Light  [0, 500)
Medium [500, 2500)
```

means exactly 500 kg belongs only to Medium.

---

## 3. Complete Category Configuration Updates

Category ranges depend on neighbouring ranges.

Changing one boundary can affect another category.

For that reason, category configuration is submitted and validated as a complete set rather than treating each category update as an unrelated operation.

---

## 4. Transactional Configuration Persistence

Updating a configuration can involve:

```text
UPDATE
INSERT
DELETE
```

These operations are persisted within a database transaction so the configuration is either fully applied or not applied.

---

## 5. Backend Validation Is Authoritative

React performs validation for usability, but all important business rules are independently validated by the backend.

The API therefore remains safe even if it is called directly without the React application.

---

## 6. Server-Side Sorting

Vehicle sorting is performed through the backend query rather than retrieving all data and sorting it in React.

This allows the database to perform ordering and provides consistent API-level sorting semantics.

---

## 7. `AsNoTracking()` for Read-Only Queries

Read-only Entity Framework queries use `AsNoTracking()` where appropriate.

This avoids unnecessary EF Core change tracking when returned entities will not be modified.

---

## 8. Cancellation Tokens

Asynchronous database operations accept and propagate `CancellationToken` where appropriate.

This allows database work to be cancelled when the corresponding HTTP request is aborted.

---

## 9. No Generic Repository Layer

A generic repository layer was intentionally not added.

EF Core's `DbContext` and `DbSet` already provide the querying and unit-of-work behaviour required for this application.

Adding generic repositories would introduce another abstraction without providing sufficient value for the current scope.

---

## 10. No CQRS or MediatR

The application is intentionally small.

Introducing CQRS, MediatR, command/query handlers and additional application layers would increase complexity without being justified by the requirements.

The architecture instead focuses on clear separation between:

```text
Business Rules
Persistence
HTTP API
Frontend
```

---

## 11. No Global Frontend State Management

Redux or another global state-management solution was not introduced because the application's state is small and primarily page-local.

React's built-in state management is sufficient for the current requirements.

---

## 12. Native Fetch Instead of Axios

The browser Fetch API provides all HTTP functionality required by the application.

A small API abstraction centralises common request and error handling.

This avoids adding a dependency where it is not necessary.

---

# Error Handling

The frontend HTTP layer converts unsuccessful API responses into usable application errors.

The backend returns structured errors such as:

```json
{
  "error": "Category names must be unique."
}
```

or:

```json
{
  "errors": [
    "Validation error one.",
    "Validation error two."
  ]
}
```

The frontend displays these messages to the user where appropriate.

Unexpected server failures remain server-side failures rather than being treated as successful responses.

---

# Data Integrity

The application uses several complementary mechanisms to protect data integrity:

```text
Frontend validation
        |
        v
Backend validators
        |
        v
Configuration validation
        |
        v
EF Core/database constraints
        |
        v
Database transaction
```

This provides protection at both the application and persistence boundaries.

---

# Security Considerations

This assessment application does not include authentication or authorization because they are outside the current application scope.

For a production deployment, additional concerns would include:

- authentication;
- authorization;
- HTTPS enforcement;
- secure secret management;
- production CORS configuration;
- centralized exception handling;
- request logging;
- security headers;
- rate limiting where appropriate;
- production database credentials stored outside source control.

---

# Assumptions and Trade-offs

## Authentication

Authentication and authorization are not included because the assessment focuses on vehicle and category management functionality.

---

## Pagination

The vehicle list is expected to remain small for the assessment, so pagination is not currently required.

For a larger dataset, the API should support server-side pagination using operations such as:

```text
OrderBy
Skip
Take
```

and return pagination metadata.

---

## Frontend Routing

The application has a small number of views, so a full routing library is not required for the current scope.

If the application grew to require deep linking, nested routes, route parameters or browser-history-aware navigation, React Router or an equivalent routing solution would be appropriate.

---

## Runtime Frontend Schema Validation

TypeScript provides compile-time type checking but does not validate API responses at runtime.

For a larger production application, runtime schema validation could be introduced if required.

---

## Concurrent Configuration Editing

The current transaction protects the atomicity of an individual category configuration update.

It does not implement explicit optimistic concurrency between multiple administrators editing the configuration simultaneously.

If this became a production requirement, a configuration version or SQL Server `rowversion` strategy could be introduced to detect stale updates.

---

# Possible Future Improvements

Potential future improvements include:

- vehicle editing;
- vehicle deletion;
- owner-name search;
- manufacturer filtering;
- category filtering;
- server-side pagination;
- richer frontend validation;
- dedicated application/service layer if business complexity increases;
- centralized API exception handling;
- structured logging;
- optimistic concurrency for category configuration;
- authentication and authorization;
- frontend routing;
- additional automated test coverage;
- accessibility improvements;
- deployment configuration;
- CI/CD pipeline.

These are deliberately not introduced unless justified by application requirements.

---

# Development Philosophy

The implementation aims to balance:

```text
Correctness
Readability
Testability
Maintainability
Simplicity
```

The solution intentionally avoids introducing architectural patterns or dependencies solely for the sake of complexity.

The primary design goals are:

1. keep business rules explicit;
2. keep persistence concerns separate;
3. keep the HTTP API straightforward;
4. make category configuration safe and atomic;
5. ensure category calculations remain consistent when configuration changes;
6. provide meaningful automated tests;
7. keep the frontend simple and understandable.

---

# Final Build Verification

Before submitting or reviewing the application, the following commands can be used from a clean checkout.

## Backend

```bash
dotnet restore
dotnet build --configuration Release
dotnet test --configuration Release
```

## Frontend

```bash
cd frontend
npm install
npm run build
```

Then configure the frontend environment variable and run both applications according to the instructions above.

---

# Summary

CreditWorks Vehicle Management demonstrates a full-stack implementation using:

```text
React + TypeScript
        |
        v
ASP.NET Core Web API
        |
        v
Entity Framework Core
        |
        v
SQL Server
```

The core design centres around treating vehicle category membership as **derived state**.

```text
Vehicle Weight
       +
Current Category Configuration
       |
       v
Current Vehicle Category
```

This allows category configuration to change without creating stale category information on existing vehicles.

Category configuration is validated as a complete set and persisted transactionally, while unit and integration tests provide coverage for the application's core business rules and API behaviour.