# ASP.NET Core MVC & Web API — CRUD & Authentication Collection

A structured collection of **ASP.NET Core** learning and reference applications built with **C#**, **Entity Framework Core**, and **SQL Server (LocalDB)**. The repository progresses from basic Entity Framework Core seeding and MVC CRUD applications to Cookie-based Authentication, BCrypt/Identity password hashing, Role-Based Authorization, and a layered RESTful Web API.

---

## Table of Contents

- [Repository Overview](#repository-overview)
- [Projects Breakdown](#projects-breakdown)
  - [1. PassengerManagementSystem (MVC CRUD + Role-Based Auth)](#1-passengermanagementsystem-mvc-crud--role-based-auth)
  - [2. AuthApp (Cookie Auth + Identity PasswordHasher)](#2-authapp-cookie-auth--identity-passwordhasher)
  - [3. AuthPassengerApp (Cookie Auth + BCrypt + Role Dashboard)](#3-authpassengerapp-cookie-auth--bcrypt--role-dashboard)
  - [4. StudentManagementSystem (MVC CRUD)](#4-studentmanagementsystem-mvc-crud)
  - [5. EmployeeManagementSystem (MVC Read + Auto-Migration & Seeding)](#5-employeemanagementsystem-mvc-read--auto-migration--seeding)
  - [6. EmployeeManagement.API — Layered Architecture (`crud_asp`)](#6-employeemanagementapi--layered-architecture-crud_asp)
  - [7. EmployeeManagement.API — Direct DbContext (`crud_asp_net`)](#7-employeemanagementapi--direct-dbcontext-crud_asp_net)
- [Tech Stack](#tech-stack)
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [Folder Notes](#folder-notes)

---

## Repository Overview

| Project | Path | Type | Target Framework | Key Features |
| :--- | :--- | :--- | :--- | :--- |
| **PassengerManagementSystem** | [`PassengerManagementSystem/`](./PassengerManagementSystem) | ASP.NET Core MVC | `.NET 8.0` | Full Passenger CRUD, Cookie Auth, BCrypt hashing, Admin-only Delete |
| **AuthApp** | [`AuthApp/AuthApp/`](./AuthApp/AuthApp) | ASP.NET Core MVC | `.NET 8.0` | Cookie Auth, `PasswordHasher<User>`, Role-based `[Authorize]` |
| **AuthPassengerApp** | [`AuthPassengerApp/AuthPassengerApp/`](./AuthPassengerApp/AuthPassengerApp) | ASP.NET Core MVC | `.NET 8.0` | Register/Login/Logout, BCrypt hashing, Role-aware Dashboard |
| **StudentManagementSystem** | [`StudentManagementSystem/StudentManagementSystem/`](./StudentManagementSystem/StudentManagementSystem) | ASP.NET Core MVC | `.NET 8.0` | Full Student CRUD with EF Core & Razor Views |
| **EmployeeManagementSystem** | [`EmployeeManagementSystem/EmployeeManagementSystem/`](./EmployeeManagementSystem/EmployeeManagementSystem) | ASP.NET Core MVC | `.NET 8.0` | Auto-migration & database seeding on startup, Employee listing |
| **EmployeeManagement.API (Layered)** | [`crud_asp/APIs/EmployeeManagement.API/`](./crud_asp/APIs/EmployeeManagement.API) | ASP.NET Core Web API | `.NET 10.0` | Repository & Service layers, DTOs, `ApiResponse<T>`, Global Exception Middleware, Swagger |
| **EmployeeManagement.API (Direct)** | [`crud_asp_net/api/`](./crud_asp_net/api) | ASP.NET Core Web API | `.NET 8.0` | Direct `AppDbContext` CRUD (`GET`, `POST`, `PUT`, `PATCH`, `DELETE`) |

---

## Projects Breakdown

### 1. PassengerManagementSystem (MVC CRUD + Role-Based Auth)
The most complete MVC application in the repository, combining authenticated user accounts with role-restricted CRUD operations:
- **Authentication (`AccountController`)**:
  - User registration with duplicate-email validation and **BCrypt** (`BCrypt.Net-Next`) password hashing.
  - Cookie authentication (`CookieAuthenticationDefaults.AuthenticationScheme`) issuing claims for `Name`, `Email`, and `Role`.
  - Default route opens at `/Account/Login`.
- **CRUD & Authorization (`PassengerController`)**:
  - Protected with `[Authorize]` so unauthenticated requests redirect to login.
  - Full `Index`, `Create`, and `Edit` workflows for `Passenger` records (`Id`, `Name`, `Email`, `Phone`).
  - `Delete` action guarded by `[Authorize(Roles = "Admin")]` with role-aware UI feedback in `Views/Passenger/Index.cshtml`.
- **Database**: `ApplicationDbContext` (`Passengers`, `Users`) targeting `(localdb)\MSSQLLocalDB` (`PassengerManagementSystemDb`).
- **Docs included**: `steps.txt`, `step2.txt`, and implementation step guides (`.docx` / `.pdf`).

### 2. AuthApp (Cookie Auth + Identity PasswordHasher)
Focused demonstration of ASP.NET Core Cookie Authentication and role claims:
- Uses `Microsoft.AspNetCore.Identity.PasswordHasher<User>` to hash and verify passwords without full ASP.NET Identity scaffolding.
- Demonstrates `[Authorize(Roles = "Admin")]` on `AdminController` and `[Authorize]` on `StudentController`.
- Database: `AuthAppDb`.

### 3. AuthPassengerApp (Cookie Auth + BCrypt + Role Dashboard)
Clean authentication flow with a role-displaying dashboard:
- `AccountController` handles `Register` (checks duplicate email, hashes password with `BCrypt.Net-Next`), `Login` (creates `ClaimsPrincipal` cookie), and `Logout`.
- `DashboardController` (`[Authorize]`) reads `ClaimTypes.Role` and renders a styled role badge in `Views/Dashboard/Index.cshtml`.
- Includes `building_guide.txt` and `FolderStructure.txt`.
- Database: `AuthPassengerAppDb`.

### 4. StudentManagementSystem (MVC CRUD)
Straightforward ASP.NET Core MVC CRUD reference application:
- `Student` entity (`Id`, `Name`, `Email`, `Phone`).
- `StudentController` implements `Index`, `Create` (GET/POST), `Edit` (GET/POST), and `Delete` (POST) with Bootstrap-styled Razor views.
- Database: `StudentManagementSystemDb`.

### 5. EmployeeManagementSystem (MVC Read + Auto-Migration & Seeding)
Demonstrates automatic EF Core migration and initial data seeding in `Program.cs`:
- On startup, resolves `ApplicationDbContext`, runs `context.Database.Migrate()`, and seeds 3 sample `Employee` records (`Alice Smith`, `Bob Jones`, `Charlie Brown`) if the table is empty.
- `EmployeesController` renders all employees at `/Employees`.
- Database: `EmployeeDb`.

### 6. EmployeeManagement.API — Layered Architecture (`crud_asp`)
A structured RESTful Web API (`net10.0`) demonstrating clean separation of concerns:
- **Architecture**: `EmployeesController` → `IEmployeeService` / `EmployeeService` → `IEmployeeRepository` / `EmployeeRepository` → `AppDbContext`.
- **Endpoints (`/api/employees`)**:
  - `GET /api/employees` — Retrieve all employees
  - `GET /api/employees/{id}` — Retrieve employee by ID
  - `POST /api/employees` — Create employee (supports optional manual `Id` or auto-incremented `Id` inside a `Serializable` transaction, plus email uniqueness check)
  - `PUT /api/employees/{id}` — Update employee fields with email uniqueness validation
  - `DELETE /api/employees/{id}` — Delete employee by ID
- **Cross-Cutting Concerns**:
  - Consistent `ApiResponse<T>` envelope (`Success`, `Message`, `Data`, `Errors`) for both success and model-validation failures (`InvalidModelStateResponseFactory`).
  - `ExceptionHandlingMiddleware` translating `NotFoundException` (`404`), `DuplicateKeyException` (`409`), `ValidationException` (`400`), and unexpected errors (`500`) into JSON responses.
  - DTOs (`CreateEmployeeDto`, `UpdateEmployeeDto`, `EmployeeDto`) with DataAnnotations validation.
  - Swagger/OpenAPI enabled in Development via `Swashbuckle.AspNetCore`.

### 7. EmployeeManagement.API — Direct DbContext (`crud_asp_net`)
A minimal Web API (`net8.0`) illustrating direct EF Core usage inside `EmployeesController`:
- Supports `GET`, `POST`, `PUT`, `PATCH`, and `DELETE` on `/api/employees` with inline validation rules.
- Accompanied by study notes (`concepts.txt`, `installations.txt`, `my_note.txt`).

---

## Tech Stack

- **Frameworks**: ASP.NET Core MVC & ASP.NET Core Web API (`.NET 8.0`, `.NET 10.0` for `crud_asp` API)
- **Language**: C# (Nullable enabled, Implicit Usings)
- **ORM & Database**: Entity Framework Core (`Microsoft.EntityFrameworkCore.SqlServer`) & SQL Server LocalDB (`(localdb)\MSSQLLocalDB`)
- **Authentication & Security**: ASP.NET Core Cookie Authentication, `BCrypt.Net-Next`, `Microsoft.AspNetCore.Identity.PasswordHasher<T>`
- **API Tooling**: Swashbuckle / Swagger UI (`Microsoft.AspNetCore.OpenApi`, `Swashbuckle.AspNetCore`)
- **Frontend (MVC)**: Razor Views, Bootstrap, jQuery Validation

---

## Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (root [`global.json`](./global.json) pins `8.0.412` for `.NET 8` projects; [`.NET 10.0 SDK`](https://dotnet.microsoft.com/download/dotnet/10.0) is required for `crud_asp/APIs/EmployeeManagement.API`)
- SQL Server LocalDB (included with Visual Studio / SQL Server Express)
- EF Core CLI tool (optional, for running migrations manually):
  ```bash
  dotnet tool install --global dotnet-ef
  ```

---

## Getting Started

1. **Clone the repository**
   ```bash
   git clone https://github.com/TheBinaryNumberSystem/dotnet_mvc_crud_n_auth.git
   cd dotnet_mvc_crud_n_auth
   ```

2. **Navigate to the project you want to run** (for example, `PassengerManagementSystem`):
   ```bash
   cd PassengerManagementSystem
   ```

3. **Verify the connection string** in `appsettings.json`:
   All projects default to `(localdb)\MSSQLLocalDB` with Windows Integrated Security (`Trusted_Connection=True`). Update `ConnectionStrings:DefaultConnection` if using a different SQL Server instance.

4. **Apply Entity Framework Core migrations**
   ```bash
   dotnet ef database update
   ```
   *(Note: `EmployeeManagementSystem` runs `context.Database.Migrate()` automatically on startup.)*

5. **Run the application**
   ```bash
   dotnet run
   ```
   > **Note on `global.json`**: The root `global.json` pins SDK `8.0.412`. If running `crud_asp/APIs/EmployeeManagement.API` (which targets `net10.0`) from inside the repository tree on a machine with both SDKs installed, run it from a shell/environment targeting .NET 10 or adjust `global.json` temporarily.

---

## Folder Notes

- [`New folder/EmployeeManagement.API/`](./New%20folder/EmployeeManagement.API) contains an identical copy of [`crud_asp/APIs/EmployeeManagement.API/`](./crud_asp/APIs/EmployeeManagement.API) preserved from the workspace history.
- [`EmployeeManagement.zip`](./EmployeeManagement.zip) is an archived snapshot of the Employee Management project.
