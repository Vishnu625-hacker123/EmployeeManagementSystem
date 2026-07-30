# Employee Management System API

A RESTful Employee Management System built using ASP.NET Core Web API. This project demonstrates clean architecture principles with Repository Pattern, Service Layer, Entity Framework Core, SQL Server, and JWT Authentication.

---

## 🚀 Features

- Employee CRUD Operations
- JWT Authentication
- User Login API
- Role-based Authentication Ready
- Entity Framework Core
- SQL Server Integration
- Repository Pattern
- Service Layer
- AutoMapper
- Global Exception Handling Middleware
- Request Logging Middleware
- Swagger API Documentation

---

## 🛠 Tech Stack

- ASP.NET Core 8 Web API
- C#
- Entity Framework Core
- SQL Server
- JWT Authentication
- AutoMapper
- Swagger / OpenAPI
- Git & GitHub

---

## 📂 Project Structure

```
EmployeeManagementSystem.API
│
├── Controllers
├── Services
├── Repositories
├── Models
├── DTOs
├── Data
├── Middleware
├── Configurations
└── Mappings
```

---

## 🔐 Authentication

The API uses JWT (JSON Web Token) authentication.

### Login Endpoint

```
POST /api/Auth/login
```

Request Body

```json
{
  "username": "admin",
  "password": "admin123"
}
```

Response

```json
{
  "token": "your-jwt-token"
}
```

Use the token in the Authorization header:

```
Bearer your-jwt-token
```

---

## 📌 API Endpoints

### Authentication

- POST `/api/Auth/login`

### Employees

- GET `/api/Employee`
- GET `/api/Employee/{id}`
- POST `/api/Employee`
- PUT `/api/Employee/{id}`
- DELETE `/api/Employee/{id}`

---

## ▶️ Running the Project

1. Clone the repository

```
git clone https://github.com/Vishnu625-hacker123/EmployeeManagementSystem.git
```

2. Open the solution in Visual Studio.

3. Update the SQL Server connection string in:

```
appsettings.json
```

4. Run the project.

5. Open Swagger and test the APIs.

---

## 🎯 Future Improvements

- Password Hashing using BCrypt
- Refresh Tokens
- Role-Based Authorization
- Unit Testing
- Docker Support
- Azure Deployment

---

## 👨‍💻 Author

**Vishnu Vardhan**

GitHub:
https://github.com/Vishnu625-hacker123