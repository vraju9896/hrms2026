# HRMS 2026: Microservice-based HR Management System

**The starting point of a modular HRMS (Human Resource Management System) built as small .NET services. This repo has the shared domain entities and the first service, a Shared Master Data API with full CRUD over REST and Swagger docs.**

> 🔗 **Live demo:** coming soon

![.NET](https://img.shields.io/badge/.NET_6-512BD4?style=flat&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=flat&logo=csharp&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core_Web_API-5C2D91?style=flat&logo=dotnet&logoColor=white)
![Entity Framework Core](https://img.shields.io/badge/EF_Core-6DB33F?style=flat&logo=nuget&logoColor=white)
![Oracle](https://img.shields.io/badge/Oracle_DB-F80000?style=flat&logo=oracle&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-2496ED?style=flat&logo=docker&logoColor=white)
![Swagger](https://img.shields.io/badge/Swagger-85EA2D?style=flat&logo=swagger&logoColor=black)

## The problem it solves

Small and mid-size companies often run HR on spreadsheets: employee records, banks for salary transfer, departments and masters all live in different files. A single big HR application is hard to change and scale.

This project splits HR into small services that each own one area and talk over REST. Common master data (banks, and later departments, designations and more) lives in one **Shared Service** that every other module can use.

## Features

- **Shared Master Data API** with full CRUD for banks: `GET`, `GET by id`, `POST`, `PUT`, `DELETE` on `/api/banks`.
- **Generic repository pattern** (`IRepository<T>`), so a new master table needs only an entity and a controller.
- **Audit fields on every record**: created/updated date and user, from a shared `AuditableEntity` base class.
- **Oracle database via EF Core**, with table and column names mapped to uppercase automatically.
- **Swagger / OpenAPI UI** for trying the API in the browser.
- **Docker-ready**: Dockerfile for a Linux container.
- **Shared entities library** (`HRMS.Entities`) reused across services.

### Planned modules

Employee master, attendance, leave, payroll and an API gateway (roadmap).

## Tech stack

| Layer | Technology |
| --- | --- |
| API | ASP.NET Core 6 Web API, C# |
| Data access | Entity Framework Core 7, Oracle provider |
| Mapping | AutoMapper |
| API docs | Swashbuckle (Swagger) |
| Container | Docker (Linux) |

## Folder structure

```
HRMSPortal.sln
HRMS.Entities/            Shared base classes (Entity, AuditableEntity) and master entities
SharedService/            Shared Master Data API
  Controllers/            REST controllers (BanksController)
  Data/                   DbContext and generic repository
  DTO/                    Data transfer objects
  Dockerfile
  appsettings.json        Connection string (placeholder values)
```

## Setup

Requirements: .NET 6 SDK and an Oracle database (Oracle XE or the Oracle container image works for local development).

```bash
git clone https://github.com/vraju9896/hrms2026.git
cd hrms2026
```

1. Set your database connection. The safest way is .NET user secrets, so the password never goes into git:

   ```bash
   cd SharedService
   dotnet user-secrets set "ConnectionStrings:AppConn" "Data Source=//localhost:1521/ORCLCDB;User Id=<user>;Password=<password>;"
   ```

   (Or edit the placeholder in `SharedService/appsettings.json` locally, and do not commit it.)

2. Create a `BANK` table in Oracle, or add EF Core migrations:

   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

3. Run the API:

   ```bash
   dotnet restore
   dotnet run
   ```

4. Open Swagger at `https://localhost:7178/swagger`.

### Run with Docker

```bash
docker build -f SharedService/Dockerfile -t hrms-shared-service .
docker run -p 8080:80 -e ConnectionStrings__AppConn="<your connection string>" hrms-shared-service
```

## Screenshots

_Screenshots coming soon._ Add images to `docs/screenshots/` and link them here, for example:

```markdown
![Swagger UI](docs/screenshots/swagger.png)
```

## Contact

**Raju Dilip Vishwakarma**
Website: [rajuvishwakarma.com](https://rajuvishwakarma.com)
Email: [info@distinctinfoedge.com](mailto:info@distinctinfoedge.com)
