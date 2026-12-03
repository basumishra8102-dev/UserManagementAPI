
# User Management API

A simple RESTful Web API built with ASP.NET Core and C# to manage user records through CRUD operations.

## Project Features

- Create new users.
- Retrieve all users.
- Retrieve a user by ID.
- Update existing users.
- Delete users.
- Validate user input using Data Annotations.
- Prevent duplicate email addresses.
- Handle unexpected errors using custom exception middleware.
- Log incoming HTTP requests and response status codes.

## Technologies Used

- C#
- ASP.NET Core Web API
- .NET 10
- REST API
- Data Annotations
- Custom Middleware

## API Endpoints

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | `/api/users` | Get all users |
| GET | `/api/users/1` | Get user by ID |
| POST | `/api/users` | Create a new user |
| PUT | `/api/users/1` | Update a user |
| DELETE | `/api/users/1` | Delete a user |

## Sample User JSON

Use this JSON body for POST and PUT requests:

```json
{
  "name": "Rahul Sharma",
  "email": "rahul@example.com",
  "age": 25
}
```

## Validation Rules

- Name is required and must contain 2–50 characters.
- Email is required and must have a valid email format.
- Age must be between 18 and 100.
- Duplicate email addresses are not allowed.

## Middleware

1. ExceptionHandlingMiddleware handles unexpected server errors.
2. RequestLoggingMiddleware logs HTTP requests and response status codes.

## How to Run

1. Install the .NET 10 SDK.
2. Clone this repository.
3. Open a terminal in the project folder.
4. Run:

```bash
dotnet restore
dotnet run
```

The API will start at the local URL displayed in the terminal.

## Important Note

This project currently uses in-memory storage. User records are not permanently saved and will be lost when the application restarts.

## Copilot Contribution

GitHub Copilot assisted in creating CRUD endpoints, developing the user model, implementing validation, and writing custom middleware. It also helped identify and debug potential coding issues and improve code readability.

## Author

Developed as part of the Back-End Development with .NET course.
