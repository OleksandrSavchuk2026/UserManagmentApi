# User Management API

A simple ASP.NET Core Minimal API for managing users with in-memory storage.

This project demonstrates:
- CRUD operations for users
- Custom middleware pipeline
- Token-based authentication
- Centralized error handling
- Request/response logging for auditing
- Input sanitization and validation

## Tech Stack

- C#
- ASP.NET Core Minimal API
- .NET 10

## Features

- Get all users
- Get a user by ID
- Create a user
- Update a user
- Delete a user
- Validate input data (name, email, phone)
- Reject duplicate emails
- Return consistent JSON errors

## Project Structure

```text
UserManagementApi/
	Middleware/
		AuthenticationMiddleware.cs
		ErrorHandlingMiddleware.cs
		LoggingMiddleware.cs
	Models/
		User.cs
		ErrorResponse.cs
		ValidationHelper.cs
	Program.cs
	request.http
	UserManagementApi.csproj
```

## Middleware Pipeline

Middleware is configured in this order:

1. `ErrorHandlingMiddleware`
	 - Catches unhandled exceptions
	 - Returns standardized JSON error responses

2. `AuthenticationMiddleware`
	 - Validates `Authorization: Bearer <token>` header
	 - Returns `401 Unauthorized` for missing/invalid tokens

3. `LoggingMiddleware`
	 - Logs incoming request method and path
	 - Logs outgoing response status code and response time

## Authentication

All API endpoints require a Bearer token (except excluded utility paths such as OpenAPI/Swagger related paths).

Example header:

```http
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.test_token_1
```

Sample valid tokens in development:

- `eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.test_token_1`
- `eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.test_token_2`
- `valid_token_for_testing`

## API Endpoints

Base URL (development):

```text
http://localhost:5183
```

- `GET /api/users` - Get all users
- `GET /api/users/{id}` - Get a user by ID
- `POST /api/users` - Create a user
- `PUT /api/users/{id}` - Update a user
- `DELETE /api/users/{id}` - Delete a user

## Request/Response Examples

### Get all users

```http
GET /api/users
Authorization: Bearer <valid_token>
```

### Create a user

```http
POST /api/users
Authorization: Bearer <valid_token>
Content-Type: application/json

{
	"name": "Alice Wilson",
	"email": "alice@example.com",
	"phoneNumber": "555-0004"
}
```

## Validation Rules

- `name` is required and must have a valid length
- `email` is required and must be valid
- `phoneNumber` is optional but must match expected format if provided
- `email` must be unique
- leading/trailing whitespace is sanitized before validation

## Running the Project

From the project directory:

```powershell
cd UserManagementApi
dotnet restore
dotnet run
```

## Testing the API

Use the included `request.http` file to run ready-made test scenarios:

- authentication tests (missing/invalid/valid token)
- GET tests
- POST tests (valid and invalid payloads)
- PUT tests
- DELETE tests

You can run these requests directly from VS Code REST Client-compatible tooling.

## Notes

- Data is stored in memory and resets on every restart.
- HTTPS redirection is enabled only outside Development environment.
- OpenAPI is available in Development.