# 📚 BiblioApp – Library Management System

**BiblioApp** is a web-based library management application developed with **ASP.NET Core MVC**, **Entity Framework Core**, **SQL Server**, and **ASP.NET Core Identity**.

The application aims to simplify library administration by providing a centralized platform for managing books, monitoring inventory, controlling access, and organizing different user spaces according to their roles.

## 🚀 Project Overview

BiblioApp is designed to provide an efficient and user-friendly solution for library management. It implements a role-based access control system, allowing administrators, librarians, members, and readers to access dedicated functionalities according to their permissions.

## ✨ Key Features

### 🔐 Authentication & Authorization
- Secure user authentication and logout.
- User management with ASP.NET Core Identity.
- Role-based access control.
- Restricted access to administrative functionalities.

### 📖 Book Management
- Browse the public book catalog.
- View detailed information about each book.
- Add, update, and delete books.
- Manage book inventory and available quantities.
- Validate the number of available copies.
- Display ISBN information.

### 🔎 Search & Inventory
- Search books by title, author, or ISBN.
- Manage book availability.
- Monitor the number of total and available copies.

### 👥 Role-Based User Spaces

| Role | Main Responsibilities |
|---|---|
| Admin | Manage books and access administrative functionalities. |
| Bibliothécaire | Manage the catalog, search books, and control inventory. |
| Membre | Access member-specific functionalities. |
| Lecteur | Access reader-specific functionalities. |

### 📋 Borrowing Section
- Display books that are currently unavailable.
- Provide visibility into book availability.

*Note: The application currently provides an availability overview rather than a complete loan-tracking workflow.*

## 🛠️ Technologies Used

| Technology | Purpose |
|---|---|
| C# | Main programming language |
| ASP.NET Core MVC | Web application framework |
| Entity Framework Core | ORM and database management |
| SQL Server | Relational database |
| ASP.NET Core Identity | Authentication and authorization |
| Razor Views | Dynamic user interfaces |
| HTML5 / CSS3 / JavaScript | Front-end development |
| Git & GitHub | Version control and project hosting |

## 🏗️ Project Architecture

The application follows the MVC (Model-View-Controller) architectural pattern.

- **Models:** Represent the application's data entities.
- **Views:** Provide the user interface using Razor.
- **Controllers:** Handle HTTP requests and application logic.
- **Data:** Contains database configuration and context.
- **Migrations:** Manage database schema changes.
- **Identity:** Handles authentication, users, and roles.

## ⚙️ Installation & Setup

### Prerequisites

- Visual Studio 2022/2026 or .NET 10 SDK.
- SQL Server Express LocalDB or a configured SQL Server instance.
- Entity Framework Core CLI (`dotnet-ef`).

### 1. Clone the repository

```bash
git clone https://github.com/YOUR-USERNAME/BiblioApp.git
cd BiblioApp
```

### 2. Restore dependencies

```bash
dotnet restore
```

### 3. Configure the database

Update the `DefaultConnection` connection string in:

`BiblioApp/appsettings.json`

Make sure your SQL Server instance is running and accessible.

### 4. Install Entity Framework CLI (if necessary)

```bash
dotnet tool install --global dotnet-ef
```

### 5. Apply database migrations

```bash
dotnet ef database update --project .\BiblioApp\BiblioApp.csproj
```

### 6. Run the application

```bash
dotnet run --project .\BiblioApp\BiblioApp.csproj --launch-profile https
```

Alternatively, open the solution in Visual Studio and press **F5** using the HTTPS launch profile.

## 🧪 Testing

The application can be tested through the following scenarios:

1. Browse the public book catalog without authentication.
2. Verify that unauthorized users cannot access book creation.
3. Test book creation, modification, and deletion as Admin.
4. Test book search by title, author, and ISBN as Bibliothécaire.
5. Verify inventory validation when available copies exceed total copies.
6. Check access restrictions for different user roles.

## 🎯 Project Objectives

This project demonstrates practical implementation of:

- ASP.NET Core MVC application development.
- Database design and management using SQL Server.
- Object-relational mapping with Entity Framework Core.
- Authentication and role-based authorization.
- CRUD operations and data validation.
- Separation of concerns through MVC architecture.
- Version control and collaborative development practices.

## 🔮 Future Improvements

- Complete book borrowing and returning workflows.
- Track borrowing history and due dates.
- Implement automatic overdue notifications.
- Add book reservations.
- Develop a dashboard with library statistics.
- Improve the user experience with advanced search and filtering.

## 👩‍💻 Author

**Developed as an academic software development project.**

