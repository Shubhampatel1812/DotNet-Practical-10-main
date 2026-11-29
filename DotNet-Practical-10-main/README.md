# Practical 10 – Student Management REST API

A beginner-friendly ASP.NET Core Web API project for **.NET Technologies – Experiment 10**. It demonstrates a Student model, REST API CRUD operations, custom request-logging middleware, and Swagger UI.

## Technology

- C#
- ASP.NET Core Web API
- .NET 8
- Swagger / OpenAPI (Swashbuckle)
- In-memory `List<Student>` (no database required)

## Project structure

```text
Practical10_StudentAPI/
├── Controllers/
│   └── StudentsController.cs
├── Middleware/
│   └── RequestLoggingMiddleware.cs
├── Models/
│   └── Student.cs
├── Properties/
│   └── launchSettings.json
├── .gitignore
├── appsettings.json
├── Practical10_StudentAPI.csproj
├── Program.cs
└── README.md
```

## Requirements

1. Install the **.NET 8 SDK**.
2. Install Visual Studio Code (optional) and the C# Dev Kit extension (recommended).

Check your SDK:

```bash
dotnet --version
```

The installed SDK should be version 8.x or a later SDK capable of targeting `net8.0`.

## Run the project

Open a terminal in the project folder (the folder containing `Practical10_StudentAPI.csproj`) and run:

```bash
dotnet restore
dotnet build
dotnet run
```

The included launch settings use these local addresses:

- HTTP: http://localhost:5080
- HTTPS: https://localhost:7080
- Swagger UI: https://localhost:7080/swagger

You can also open Swagger at http://localhost:5080/swagger. If HTTPS reports a development-certificate warning, run `dotnet dev-certs https --trust` and restart the application, or use the HTTP URL.

Stop the application with `Ctrl + C`.

## API endpoints

Base URL: `https://localhost:7080`

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/students` | Get all students |
| GET | `/api/students/{id}` | Get a student by ID |
| POST | `/api/students` | Add a student |
| PUT | `/api/students/{id}` | Update a student |
| DELETE | `/api/students/{id}` | Delete a student |

### Example POST body

```json
{
  "name": "Aarav Shah",
  "email": "aarav@example.com",
  "course": "Computer Engineering",
  "semester": 5
}
```

The API assigns the ID automatically.

### Example PUT body

```json
{
  "id": 1,
  "name": "Updated Student",
  "email": "updated@example.com",
  "course": "Computer Engineering",
  "semester": 6
}
```

## Initial sample data

The API starts with three sample students:

1. KIRTAN CHAUHAN
2. Ridham Patel
3. Preet Vora

## Middleware

`RequestLoggingMiddleware` logs the incoming HTTP method and path, calls the next middleware, and then logs the response status code. For example:

```text
Request: GET /api/students
Response Status: 200
```

## Important note about data

This practical uses a static in-memory list to match the college experiment. It does **not** use a database. Any students added, updated, or deleted are lost when the application stops or restarts.

## Push to GitHub

Create an empty repository on GitHub, then run these commands from this project folder (replace the URL with your repository URL):

```bash
git init
git add .
git commit -m "Initial commit: Student Management REST API"
git branch -M main
git remote add origin https://github.com/YOUR-USERNAME/YOUR-REPOSITORY.git
git push -u origin main
```

If Git is already initialized, do not run `git init` again. Add the files, commit, and push to your existing remote instead.
