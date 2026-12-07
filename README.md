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

**Search and pagination**
- The techniques and the training sessions can be searched and are shown on pages of 5 records.

**Guest mode**
- Anyone can explore the application as a guest, without registration.

## Technologies

**Back-end**
- C# and ASP.NET Core MVC on .NET 9
- Entity Framework Core with SQL Server
- ASP.NET Core Identity (login, registration and roles)
- AutoMapper for mapping between entities and ViewModels
- xUnit, Moq and the EF Core InMemory provider for the unit tests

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
| `Administrator` | Created from the configuration (see below) | Access to the Admin area, a dashboard with the number of academies, practitioners, techniques, training sessions, attendances and sparring sessions, and read access to the training sessions, practitioners, attendances and sparring sessions |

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
| `Controllers` | MVC controllers. They handle requests, check ownership and roles, and call the services. The Admin dashboard reads its counters directly from the repositories. |
| `Services` | Business logic (for example the rules for attendances and sparring sessions). Controllers depend on service interfaces. |
| `Repositories` | Generic repository over EF Core. Services use it instead of working with `DbContext` directly. |
| `Data` | `ApplicationDbContext`, EF Core migrations and the `DbSeeder` that fills the database with sample data. |
| `Models` | Entities (`Models/Enums` holds the enumerations). |
| `ViewModels` | Models used by the views to show and edit data, so the forms bind only the fields that the user may change. |
| `Mapping` | AutoMapper profiles that map entities to ViewModels and back. |
| `Validation` | Custom validation attributes. |
| `TagHelpers` | Custom tag helper (`<duration>`). |
| `ViewComponents` | `UpcomingTrainings` view component, shown on the home page. |
| `Views` | Razor views, one folder per controller, plus `Shared` (layout, partials, `Components`). |
| `Areas/Admin` | Administration area with a dashboard of counters (`AdminDashboardViewModel`), available only to the `Administrator` role. |
| `Areas/Identity` | ASP.NET Core Identity pages (Login, Register), including the "Continue as guest" button. |
| `wwwroot` | Static files (CSS, JavaScript). |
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
- **ViewModels + AutoMapper.** The forms and the lists use ViewModels, so a change in an entity does not break the pages.
- **Dependency injection.** Services, repositories and the `DbContext` are registered in `Program.cs` and injected through constructors.
- **Pagination.** Lists use a reusable `PagedResult<T>`.
- **Areas.** The administration part is separated from the public part and protected at the area level.
- **Shared techniques catalog.** Techniques are a shared catalog; any academy can add and edit them.

## Validations

Every input is validated in three places.

**Client side.** The Razor views use the validation tag helpers together with jQuery Validation, so the user sees the error immediately, before the form is sent.

**Server side.** The client side can be bypassed, so every POST action checks `ModelState.IsValid` and returns the form with the error messages if the data is not valid. The rules are data annotations on the entities (`[Required]`, `[StringLength]`) and two custom validation attributes (folder `Validation`):

| Attribute | Used for | Rule |
|---|---|---|
| `DurationRangeAttribute` | Training session duration | At least 1 minute and no more than 6 hours. |
| `VideoUrlAttribute` | Technique video link | Optional. If filled in, it must be an absolute `http` or `https` address. Other schemes such as `javascript:` are rejected. |

Examples of the annotation rules: the academy name is required and has 3 to 100 characters, the first and last name of a practitioner are required and have 2 to 50 characters, the technique name is required and has 3 to 100 characters, and the sparring partner name is required and has 3 to 100 characters.

The business rules are checked on the server too, and the error is shown on the form:
- A practitioner cannot attend a training that has already taken place.
- A practitioner cannot attend the same training twice.
- A sparring session can be added only for a training that the practitioner has attended and that is not in the future.
- Academies and practitioners can change only their own records.

**Database.** EF Core turns the annotations into column constraints through the migrations (`NOT NULL` for required fields and a maximum length for the text columns). The relations are foreign keys. The database rejects invalid data even if the other two checks are skipped.

## Security

| Threat | Protection |
|---|---|
| **XSS** | Razor encodes every value that is written in a view. The video link accepts only `http` and `https` addresses (`VideoUrlAttribute`), so `javascript:` links cannot be saved, and it is opened with `rel="noopener noreferrer"`. |
| **CSRF** | The `AutoValidateAntiforgeryToken` filter is registered globally, so every POST request needs a valid anti-forgery token. The forms generate the token with the form tag helper. |
| **SQL injection** | All queries are made through Entity Framework Core (LINQ), which sends the values as SQL parameters. The application has no hand-written SQL. |
| **Parameter tampering** | The controllers check that the record in the address belongs to the logged-in user before reading or changing it. The practitioner is always taken from the logged-in account, never from the form. The forms are bound to ViewModels and not to the entities, so fields that are not part of the ViewModel are ignored (no over-posting). |
| **Unauthorized access** | `[Authorize]` and `[Authorize(Roles = ...)]` on the controllers and the Admin area. Hiding a menu link is not used as protection: typing the address of a forbidden page gives *Access denied*. |
| **Secrets** | The SQL Server password is in the `.env` file and the connection string and the administrator credentials are in user secrets. None of them is stored in Git (`.env.example` contains only a placeholder). |
| **Guest account** | It has only the `User` role (read-only) and a random password that is never stored, so it can be used only through the **Continue as guest** button. |
| **Error pages** | A custom page for the status codes such as 404, and a custom error page for unhandled exceptions when the application runs outside the Development environment, so no stack traces or technical details are shown to the real users. |

## Seeding

The database is filled with data automatically when the application starts.

**In `Program.cs`**
- The four roles: `User`, `Academy`, `Practitioner` and `Administrator`.
- The administrator account, from the user secrets `Admin:Email` and `Admin:Password`.
- The read-only guest account used by the **Continue as guest** button.
- Every registered account that does not have the `User` role gets it.

**In `Data/DbSeeder.cs`** (sample data, so the application is not empty on the first run)

| Data | Count |
|---|---|
| Academies (Levski Fight Club, GFT, Pitbull MatSide) | 3 |
| Practitioners | 4 |
| Training sessions (the dates are relative to the current day, so some are upcoming) | 6 |
| Attendances | 4 |
| Sparring sessions | 2 |
| Techniques | 10 |

The seeding can run on every start without creating duplicates: the techniques are added only if there are none, and the sample academies, practitioners, trainings, attendances and sparring sessions are added only if the academy "Levski Fight Club" does not exist yet.

## Tests and coverage

The unit tests are in the `BjjTracker.Tests` project (xUnit, Moq and the EF Core InMemory provider). They cover the public methods of the six services, which hold the business logic of the application. The InMemory database is created fresh for every test, so the tests do not need SQL Server or Docker.

Run all tests from the solution folder:
```
dotnet test BjjTracker.sln
```

Create the coverage report (the tool is installed once with `dotnet tool install --global dotnet-reportgenerator-globaltool`):
```
dotnet test BjjTracker.sln --collect:"XPlat Code Coverage"
reportgenerator -reports:"BjjTracker.Tests\TestResults\*\coverage.cobertura.xml" -targetdir:coverage-report -reporttypes:Html
```
Open `coverage-report/index.html` in a browser. The `TestResults` and `coverage-report` folders are generated and are not stored in Git.

**Result:** 42 tests, all passing. The six services (`AcademyService`, `PractitionerService`, `TrainingSessionService`, `AttendanceService`, `SparringSessionService`, `TechniqueService`) have 100% line coverage.

## Demo video

[BJJ Tracker - Demo Video](https://www.youtube.com/watch?v=LirYQNDmAnw)

A short video (about 5 minutes, without narration) that shows the guest mode, the academy, the practitioner and the administrator roles.