# BJJ Tracker

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4)
![C#](https://img.shields.io/badge/C%23-239120)
![EF Core](https://img.shields.io/badge/EF%20Core-9.0-512BD4)
![SQL Server](https://img.shields.io/badge/SQL%20Server-2019-CC2927)
![Docker](https://img.shields.io/badge/Docker-Compose-2496ED)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-7952B3)

BJJ Tracker is a web application built with ASP.NET Core MVC for owners of Brazilian Jiu-Jitsu academies and for the people who practice this sport.

## Features

**For academies**
- Create the academy and manage its training schedule.
- Create training sessions with a valid date, time and duration.
- See who attends the trainings and what type of training each practitioner attends.
- Share techniques with their name, position, description and a video link.

**For practitioners**
- Browse the schedule of every academy and attend its training sessions.
- See when and which training sessions they have attended.
- Track their sparring sessions for every attended training: the partner, the partner's belt, the partner's academy and the result.
- Watch the techniques uploaded by the academies to prepare for future sessions.

## Technologies

**Back-end**
- C# and ASP.NET Core MVC on .NET 9
- Entity Framework Core with SQL Server
- ASP.NET Core Identity (login, registration and roles)

**Front-end**
- Razor views (HTML with C#) with a shared layout, partial views and sections
- Bootstrap 5 for the responsive design
- jQuery with jQuery Validation for client-side validation

**Infrastructure**
- Docker Compose runs SQL Server 2019 in a container, so no local SQL Server installation is needed

## Getting started

### Prerequisites
- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- Git
- EF Core CLI tool: `dotnet tool install --global dotnet-ef --version 9.*`

### Setup
1. Clone the repository and open its folder:
   ```
   git clone https://github.com/stefanovstefan562-ops/BJJTracker.git
   cd BJJTracker
   ```
2. Create the `.env` file from the example, then open it in a text editor (for example in Notepad) and replace `YOUR_PASSWORD` with your own SQL Server password (see the requirements in the table below):
   ```
   copy .env.example .env
   ```
3. Start SQL Server in Docker:
   ```
   docker compose up -d
   ```
4. Store the connection string in user secrets. Replace `YOUR_PASSWORD` with the same password that you set in `.env`:
   ```
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=BjjTrackerDb;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
   ```
5. Create the database by applying the migrations:
   ```
   dotnet ef database update
   ```
6. Run the application with the HTTPS profile and open https://localhost:7298:
   ```
   dotnet run --launch-profile https
   ```
   If the browser shows a certificate warning, run `dotnet dev-certs https --trust` once.

### Environment variables
| Name | Where | Description |
|---|---|---|
| `MSSQL_SA_PASSWORD` | `.env` | Password of the SQL Server `sa` user. It must have at least 8 characters, with upper-case, lower-case letters and digits. Avoid the characters `;` and `"`, because the same password is used in the connection string. |
| `ConnectionStrings:DefaultConnection` | user secrets | Connection string to the `BjjTrackerDb` database. |

### Roles and permissions
The application has four roles. The roles are created automatically when the application starts.

| Role | How to get it | What it can do |
|---|---|---|
| `User` | The built-in guest account has only this role. It is also added to every registered account | Read-only access: the academies, the techniques and the upcoming trainings on the home page |
| `Academy` | Choose **Academy** when registering | Manage the own academy and its training sessions, share techniques |
| `Practitioner` | Choose **Practitioner** when registering | Manage the own practitioner profile, record attendances and sparring sessions |
| `Administrator` | Created from the configuration (see below) | Access to the Admin area and read access to the training sessions, practitioners, attendances and sparring sessions |

Academies and practitioners can change or delete only their own records (academy, training sessions, attendances and sparring sessions). This is checked on the server and not only in the interface. The techniques are a shared catalog, so every academy can add and edit them.

### Guest mode
The login page has a **Continue as guest** button. It signs in a built-in guest account without a registration and without a password, so a visitor can explore the application. The guest has only the `User` role and can only read: the list of academies, the techniques and the upcoming trainings on the home page. The other pages are protected on the server, so typing their address gives *Access denied*.

The guest account is created automatically when the application starts. Its password is random and is never stored or shown, so it can only be used through the button.

### Administrator account
The administrator is not registered through the website. It is created at startup from two user secrets. Replace the values with your own:
```
dotnet user-secrets set "Admin:Email" "YOUR_ADMIN_EMAIL"
dotnet user-secrets set "Admin:Password" "YOUR_ADMIN_PASSWORD"
```
The password must meet the Identity password rules. After the next start, log in with these credentials and use the **Admin** link in the menu.

### First use
Register a new account and choose **Academy** or **Practitioner**, or use **Continue as guest** on the login page.

### Basic flow
**Academy**
1. Register as an Academy and create the academy profile.
2. Create training sessions with a valid date, time and duration.
3. See who attends the trainings and what type of training each practitioner attends.
4. Share techniques with their name, position, description and a video link.

**Practitioner**
1. Register as a Practitioner and create the practitioner profile.
2. Choose a training session from the schedule of any academy and record the attendance.
3. Check when and which training sessions you have attended.
4. For every attended training, add a sparring session: who you sparred with, their belt and academy, and the result.
5. Watch the techniques uploaded by the academies to prepare for future sessions.

## Architecture

The application is an ASP.NET Core MVC project (.NET 9) split into layers. Each layer has one responsibility, and the layers talk to each other through interfaces that are registered with dependency injection.

```
Controllers  ->  Services  ->  Repositories  ->  Data (EF Core, SQL Server)
     |               |
 ViewModels      Models (entities)
     |
   Views
```

### Project structure

| Folder | Purpose |
|---|---|
| `Controllers` | MVC controllers. They handle requests, check ownership and roles, and call the services. They contain no database code. |
| `Services` | Business logic (for example the rules for attendances and sparring sessions). Controllers depend on service interfaces. |
| `Repositories` | Generic repository over EF Core. Services use it instead of working with `DbContext` directly. |
| `Data` | `ApplicationDbContext`, EF Core migrations and the `DbSeeder` that fills the database with sample data. |
| `Models` | Entities (`Models/Enums` holds the enumerations). |
| `ViewModels` | Models used by the views. Entities are never sent directly to the browser, which also protects against over-posting. |
| `Mapping` | AutoMapper profiles that map entities to ViewModels and back. |
| `Validation` | Custom validation attributes. |
| `TagHelpers` | Custom tag helper (`<duration>`). |
| `ViewComponents` | `UpcomingTrainings` view component, shown on the home page. |
| `Views` | Razor views, one folder per controller, plus `Shared` (layout, partials, `Components`). |
| `Areas/Admin` | Administration area, available only to the `Administrator` role. |
| `Areas/Identity` | ASP.NET Core Identity pages (Login, Register), including the "Continue as guest" button. |
| `wwwroot` | Static files (CSS, JavaScript). |
| `.github/workflows` | GitHub Actions workflow. |
| `BjjTracker.Tests` | Unit tests for the services (`Services` folder). |

### Entities

`Academy`, `Practitioner`, `TrainingSession`, `Attendance`, `SparringSession`, `Technique` and `ApplicationUser` (the Identity user).

Enumerations (`Models/Enums`): `BeltRank`, `SparringResult`, `TechniquePosition`, `TypeOfTheTraining`.

### Services

Each service has an interface and an implementation, and is registered with dependency injection:

`AcademyService`, `PractitionerService`, `TrainingSessionService`, `AttendanceService`, `SparringSessionService`, `TechniqueService`.

### Repositories

`IRepository<T>` and its generic implementation `Repository<T>` provide the common data access (read, add, update, delete) for all entities.

### Design decisions

- **Generic repository + services.** Data access is in one place; the business rules are in services, so they can be unit tested without a web server.
- **ViewModels + AutoMapper.** The views depend only on ViewModels, so a change in an entity does not break the pages.
- **Dependency injection.** Services, repositories and the `DbContext` are registered in `Program.cs` and injected through constructors.
- **Pagination.** Lists use a reusable `PagedResult<T>`.
- **Areas.** The administration part is separated from the public part and protected at the area level.
- **Shared techniques catalog.** Techniques are a shared catalog; any academy can add and edit them.