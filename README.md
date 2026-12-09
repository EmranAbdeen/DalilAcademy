# Dalil Academy API
 
## Project Overview
 
Dalil Academy API is the backend of a learning management system (LMS). It lets an academy manage courses, instructors and students, enroll students in courses, and take payments through PayPal. Access is role-based (`Admin`, `Instructor`, `Student`) and secured with JWT. Built with ASP.NET Core 10 and PostgreSQL.

## Problem Statement
 
Academies that manage courses manually (spreadsheets, chats, cash transfers) struggle to track enrollments, payments and course ownership, which leads to duplicated data and mistakes.
 
Dalil Academy API solves this with one secured backend that stores courses, students and enrollments in a single database, tracks who has paid, and gives each role only the access it needs, all through a REST API that any web or mobile frontend can use.

## Features
 
- JWT authentication with three roles: `Admin`, `Instructor`, `Student`
- Courses, instructors and students CRUD, with paging
- Course image upload (stored under `wwwroot/images/courses`)
- Enrollments with status tracking
- PayPal payment flow (create order, then capture) in sandbox mode
- Currency conversion endpoint (ExchangeRate-API)
- Input validation (FluentValidation) and global error handling (ProblemDetails)
- Swagger UI in the Development environment
 
## Tech Stack
 
| Area | Technology |
|---|---|
| Framework | ASP.NET Core 10 (Web API, controllers) |
| Database | PostgreSQL via EF Core 10 + Npgsql (schema managed with EF Core Migrations) |
| Auth | JWT Bearer, BCrypt for password hashing |
| Validation | FluentValidation |
| Docs | Swashbuckle (Swagger UI) |
| External services | PayPal REST API, ExchangeRate-API |
 
## Project Structure
 
The solution follows a layered architecture (API → Infra → Core):
 
```
DalilAcademy/
├── DalilAcademy.API/                 # Presentation layer (entry point)
│   ├── Controllers/                  # Auth, Courses, Students, Instructors, Enrollments, Currency
│   ├── Middleware/
│   │   └── GlobalExceptionHandler.cs # Converts exceptions to ProblemDetails
│   ├── Properties/
│   │   └── launchSettings.json
│   ├── wwwroot/
│   │   └── images/courses/           # Uploaded course images
│   ├── appsettings.json
│   ├── DalilAcademy.API.http         # Sample requests
│   └── Program.cs                    # DI, JWT, Swagger, pipeline
│
├── DalilAcademy.Core/                # Domain layer (no external dependencies)
│   ├── Entities/                     # Course, Student, Instructor, Enrollment, Payment, User
│   ├── DTOs/                         # Request/response models
│   ├── Enums/                        # EnrollmentStatus, PaymentStatus
│   ├── Exceptions/                   # Custom application exceptions
│   ├── Mappings/                     # Entity ↔ DTO mapping
│   ├── Repository/                   # Repository interfaces
│   ├── Service/                      # Service interfaces
│   ├── Security/                     # IPasswordHasher, ITokenService
│   ├── Storage/                      # IImageService
│   └── Validators/                   # FluentValidation rules
│
├── DalilAcademy.Infra/               # Infrastructure layer
│   ├── Data/
│   │   ├── AppDbContext.cs           # DbContext + seed data
│   │   └── Configurations/           # EF Core entity configurations
│   ├── Migrations/                   # EF Core migrations
│   ├── Repository/                   # Repository implementations
│   ├── Service/                      # Business logic, PayPal gateway, currency service
│   ├── Security/                     # JWT token service, BCrypt hasher
│   └── Storage/                      # Image storage implementation
│
├── .gitignore
├── DalilAcademy.slnx
└── README.md
```

## Prerequisites
 
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- PostgreSQL (a local instance or a container)
- EF Core CLI tool: `dotnet tool install --global dotnet-ef`
- Optional: an [ExchangeRate-API](https://www.exchangerate-api.com/) key and a [PayPal sandbox](https://developer.paypal.com/) app, only needed for the currency and payment endpoints
 
## Getting Started
 
```bash
git clone https://github.com/EmranAbdeen/DalilAcademy.git
cd DalilAcademy
 
# 1. Configure secrets (see the table below)
cd DalilAcademy.API
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=dalilacademy;Username=postgres;Password=<your-password>"
dotnet user-secrets set "Jwt:Key" "<random-string-of-at-least-32-characters>"
dotnet user-secrets set "ExchangeRate:ApiKey" "<your-key>"
dotnet user-secrets set "PayPal:ClientId" "<sandbox-client-id>"
dotnet user-secrets set "PayPal:ClientSecret" "<sandbox-client-secret>"
cd ..
 
# 2. Create the database and apply migrations (also runs the seed data)
dotnet ef database update --project DalilAcademy.Infra --startup-project DalilAcademy.API
 
# 3. Run
dotnet run --project DalilAcademy.API --launch-profile https
```

## API Overview
 
All routes are prefixed with `/api`. Protected routes expect `Authorization: Bearer <token>`.
 
### Auth
 
| Method | Route | Access | Description |
|---|---|---|---|
| POST | `/Auth/login` | Public | Log in and receive a JWT |
| POST | `/Auth/register` | Public | Register a new student account |
| POST | `/Auth/instructors` | Admin | Create an instructor account |
 
### Courses
 
| Method | Route | Access | Description |
|---|---|---|---|
| GET | `/Courses` | Public | List courses (paged) |
| GET | `/Courses/{id}` | Public | Get a course |
| GET | `/Courses/count` | Public | Total number of courses |
| GET | `/Courses/my-courses` | Admin, Instructor | Courses owned by the current user |
| GET | `/Courses/{courseId}/students` | Admin, Instructor | Students enrolled in a course |
| GET | `/Courses/{courseId}/paid-students` | Admin | Students who paid for a course |
| POST | `/Courses` | Admin | Create a course |
| PUT | `/Courses/{id}` | Admin, Instructor | Update a course |
| DELETE | `/Courses/{id}` | Admin | Delete a course |
| POST | `/Courses/upload-image` | Admin | Upload a course image |
 
### Students
 
| Method | Route | Access | Description |
|---|---|---|---|
| GET | `/Students` | Admin | List students |
| GET | `/Students/{id}` | Admin | Get a student |
| GET | `/Students/{id}/courses` | Admin | Courses of a student |
| GET | `/Students/me` | Student | Current student's profile |
| POST | `/Students` | Admin | Create a student |
| PUT | `/Students/{id}` | Admin | Update a student |
| DELETE | `/Students/{id}` | Admin | Delete a student |
 
### Instructors (Admin only)
 
| Method | Route | Description |
|---|---|---|
| GET | `/Instructors` | List instructors |
| GET | `/Instructors/{id}` | Get an instructor |
| PUT | `/Instructors/{id}` | Update an instructor |
| DELETE | `/Instructors/{id}` | Delete an instructor |
 
### Enrollments and Payments
 
| Method | Route | Access | Description |
|---|---|---|---|
| POST | `/Enrollments` | Admin | Enroll a student in a course |
| PUT | `/Enrollments/{id}` | Admin | Update an enrollment |
| DELETE | `/Enrollments/{id}` | Admin | Remove an enrollment |
| GET | `/Enrollments/me` | Student | Current student's enrollments |
| POST | `/Enrollments/{id}/pay` | Admin | Create a PayPal order for an enrollment |
| POST | `/Enrollments/{id}/capture` | Admin | Capture the approved PayPal payment |
 
### Currency
 
| Method | Route | Access | Description |
|---|---|---|---|
| POST | `/Currency/convert` | Public | Convert an amount between currencies |
 
For request and response shapes, use the Swagger UI.

## Error Handling
 
Unhandled errors and domain exceptions are converted to `ProblemDetails` responses by `GlobalExceptionHandler`. Validation failures from FluentValidation are returned as `400 Bad Request`.
