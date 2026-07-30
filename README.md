# Library Management System

A simple ASP.NET Core MVC library management application built with .NET 10.0. This project includes user authentication, role-based dashboards, and modules for managing books, magazines, newspapers, and reports.

## 🚀 Project Overview

This application is designed as a centralized library management system that separates user roles and features into dedicated controllers and views. It uses standard ASP.NET Core MVC patterns with a clean folder structure for models, views, controllers, and static assets.

## 📁 Project Structure

- `Program.cs`
  - Entry point for the application and ASP.NET Core pipeline configuration.

- `LibraryManagementSystem.csproj`
  - Project file defining target framework, package references, and build settings.

- `appsettings.json`
  - Base application configuration.

- `appsettings.Development.json`
  - Local development configuration overrides.

- `Controllers/`
  - `AccountController.cs` — handles login, authentication, and account actions.
  - `BooksController.cs` — manages book-related pages and operations.
  - `HomeController.cs` — handles home/dashboard views and public landing pages.
  - `LibrarianController.cs` — librarian-specific dashboard and role features.
  - `MagazinesController.cs` — magazine module actions.
  - `NewspapersController.cs` — newspaper module actions.
  - `ReportsController.cs` — analytics and reporting pages.
  - `TeacherController.cs` — teacher-specific dashboard and related features.

- `Models/`
  - `Book.cs` — book domain model.
  - `Magazine.cs` — magazine domain model.
  - `Newspaper.cs` — newspaper domain model.
  - `LoginViewModel.cs` — view model for login functionality.
  - `ErrorViewModel.cs` — view model used by error pages.
  - `UserAnalytics.cs` — analytics data model for user or reporting information.

- `Helpers/`
  - `SessionExtensions.cs` — extension methods for session handling and data storage.

- `Views/`
  - `Account/` — login views.
  - `Books/` — book listing and create views.
  - `Home/` — dashboard, index, and privacy views.
  - `Librarian/` — librarian dashboard view.
  - `Magazines/` — magazine index view.
  - `Newspapers/` — newspaper index view.
  - `Reports/` — report view pages.
  - `Teacher/` — teacher dashboard view.
  - `Shared/` — layout and shared view fragments.

- `wwwroot/`
  - `css/` — application styles, including `site.css` and `login.css`.
  - `js/` — client-side JavaScript, including `site.js`.
  - `lib/` — third-party libraries such as Bootstrap, jQuery, and validation plugins.

- `Properties/`
  - `launchSettings.json` — launch and debug profile settings.

## ✨ Key Features

- Role-based dashboards for librarians, teachers, and general users
- Book management functionality with create/list views
- Magazine and newspaper sections for content organization
- Reports and analytics support via dedicated controller and view
- Session-based state handling using custom session helpers
- Responsive and clean UI powered by Bootstrap and Razor views

## 🛠️ Running the Application

1. Open the project in Visual Studio or Visual Studio Code.
2. Restore NuGet packages.
3. Build the solution.
4. Run the application using the development profile.

If using command line:

```bash
dotnet restore
dotnet build
dotnet run
```

Then open the browser at the address shown in the console, typically `https://localhost:5001` or `http://localhost:5000`.

## 🌐 Application Flow

- `Program.cs` configures the web host and middleware pipeline.
- `HomeController` provides the landing and dashboard pages.
- `AccountController` manages login and authentication workflow.
- Role-specific controllers (`LibrarianController`, `TeacherController`) provide specialized views and functionality.
- Content controllers (`BooksController`, `MagazinesController`, `NewspapersController`) display and manage library assets.
- `ReportsController` provides reporting pages and analytics.

## 🧩 Notes

- The `bin/` and `obj/` directories contain build output and should usually be excluded from source control.
- This project uses server-rendered Razor views and classic MVC conventions.

## 💡 Improvements

Potential future enhancements:

- Add database persistence with Entity Framework Core
- Introduce role-based authentication and authorization policies
- Expand CRUD operations for magazines and newspapers
- Add unit and integration tests for controllers and views

---

## 📌 Contact

If you need help understanding or extending this application, feel free to ask for clarifications on any controller, view, or model.
