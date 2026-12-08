# Student Management API

A RESTful Web API built using **ASP.NET Core Web API and C#** to manage student records. The project demonstrates CRUD operations, SQL Server database integration, JWT authentication, role-based authorization, and layered architecture.

## Features

- **Student Management:** Create, view, update, and delete student records.
- **JWT Authentication:** Secure API endpoints using JSON Web Tokens.
- **Role-Based Authorization:** Separate Admin and User permissions.
- **Entity Framework Core:** Database operations using EF Core.
- **SQL Server:** Store student information in a relational database.
- **DTOs:** Control data transferred between clients and the API.
- **AutoMapper:** Map DTOs to model objects.
- **Service Layer:** Separate business logic from controllers.
- **Data Validation:** Validate student details using Data Annotations.
- **Global Exception Handling:** Handle unexpected application errors.
- **Logging:** Track application activities using ILogger.
- **Swagger UI:** Test and explore API endpoints.

## Technologies Used

| Technology | Purpose |
|---|---|
| C# | Programming language |
| ASP.NET Core Web API (.NET 11) | Backend framework |
| SQL Server | Database |
| Entity Framework Core | ORM and database operations |
| AutoMapper | Object mapping |
| JWT | Authentication |
| Swagger | API documentation and testing |
| Visual Studio | Development environment |

## Project Structure

```text
StudentManagementAPI/
│
├── Controllers/
│   ├── StudentsController.cs
│   └── AuthController.cs
│
├── Data/
│   └── ApplicationDbContext.cs
│
├── DTOs/
│   ├── CreateStudentDto.cs
│   ├── UpdateStudentDto.cs
│   └── LoginDto.cs
│
├── Models/
│   └── Student.cs
│
├── Profiles/
│   └── StudentProfile.cs
│
├── Services/
│   └── StudentService.cs
│
├── Migrations/
│
├── appsettings.json
├── Program.cs
└── README.md
```

## Database Configuration

1. Install SQL Server and SQL Server Management Studio.
2. Create a database named `StudentDB`.
3. Configure the connection string in `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=StudentDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

4. Apply Entity Framework Core migrations using Visual Studio's Package Manager Console:

```powershell
Update-Database
```

## Run the Project

1. Clone the repository.
2. Open `StudentManagementAPI.sln` in Visual Studio.
3. Configure your SQL Server connection string.
4. Apply the database migration using `Update-Database`.
5. Run the project using **F5**.
6. Open Swagger:

```text
https://localhost:7253/swagger/index.html
```

The port may differ depending on your local launch settings.

## Authentication

The API uses JWT authentication.

**Demo Admin account**

- Username: `admin`
- Password: `admin123`

**Demo User account**

- Username: `user`
- Password: `user123`

Send a POST request to:

```text
/api/Auth/login
```

Example request:

```json
{
  "username": "admin",
  "password": "admin123"
}
```

Copy the returned JWT token and authorize in Swagger using the Authorize option.

**Note:** These are demonstration credentials implemented for learning purposes. Replace hard-coded credentials with a secure user-management system before production use.

## API Endpoints

| Method | Endpoint | Description | Access |
|---|---|---|---|
| POST | `/api/Auth/login` | Login and generate JWT | Public |
| GET | `/api/Students` | Get all students | Admin, User |
| GET | `/api/Students/{id}` | Get student by ID | Admin, User |
| POST | `/api/Students` | Add a student | Admin |
| PUT | `/api/Students/{id}` | Update a student | Admin |
| DELETE | `/api/Students/{id}` | Delete a student | Admin |

## Student Example

```json
{
  "name": "Rahul Sharma",
  "age": 21,
  "email": "rahul@gmail.com",
  "course": "Computer Engineering"
}
```

## Learning Outcomes

Through this project, I gained practical experience in:

- Building RESTful APIs using ASP.NET Core.
- Implementing CRUD operations.
- Connecting APIs with SQL Server.
- Using Entity Framework Core and migrations.
- Implementing JWT authentication and role-based authorization.
- Understanding DTOs, AutoMapper, and Service Layer architecture.
- Implementing logging and exception handling.
- Testing APIs using Swagger.

## Future Improvements

- Database-based user registration and authentication.
- Password hashing and secure role management.
- Pagination and searching for student records.
- Deployment to a cloud platform.

---

**Project:** Student Management API  
**Framework:** ASP.NET Core Web API  
**Database:** SQL Server  
**Language:** C#
## API Documentation – Swagger

The following screenshot shows the Swagger UI documentation for the Student Management API.

![Swagger API Overview](Screenshots/swagger-overview.png)