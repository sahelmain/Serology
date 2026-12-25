# Serology

A teaching application for simulated laboratory coursework. Faculty configure quality controls and review student submissions. Students enter simulated chemistry or serology results, review reports and inspect trends on Levey–Jennings charts. Use fictional classroom examples.

## Inside the dashboard

The [faculty review screen](client/src/pages/FacultyView/Simple_Faculty_Review_Controls.tsx) opens a [detail view](client/src/pages/General/Serology/SerologyLeveyJennings.tsx) for the selected item. The same API response drives a D3 trend chart and a paginated table. The chart shows changes over time. The table lets the reviewer find the corresponding date, initials and comment.

```mermaid
flowchart LR
    A[Faculty review] --> B[React detail page]
    B --> C[ASP.NET report API]
    C --> D[Report rows]
    D --> E[D3 chart]
    D --> F[TanStack table]
```

The [student form](client/src/pages/General/Serology/SerologyTestInputPage.tsx) uses [handwritten example arrays](client/src/utils/SerologyMockData.js) for classroom inputs. Some arrays are empty. A new installation needs simulation records in the database for the review chart to show history.

## My contribution to this version

I [fixed the TypeScript build](https://github.com/sahelmain/Serology/commit/ecd10f53d4414fe3cfb321763ec3a880c1cd8e1d) by giving partially saved forms their own draft type and handling an optional field used by the shared input component. I also documented how to start the client and API together and removed generated Visual Studio files from version control.

## Code map

| Area | Entry point |
| --- | --- |
| Student and faculty routes | [React and TypeScript client](client/src/App.tsx) |
| Serology screens and charts | [Serology pages](client/src/pages/General/Serology/) |
| ASP.NET Core services, identity and routes | [API startup](api/Medical-Information.API/Medical-Information.API/Program.cs) and [controllers](api/Medical-Information.API/Medical-Information.API/Controllers/) |
| Database models and schema changes | [EF Core contexts](api/Medical-Information.API/Medical-Information.API/Data/) and [migrations](api/Medical-Information.API/Medical-Information.API/Migrations/) |

The runnable projects live in `api/` and `client/`. The two legacy references at the root, `MIS_Backup` and `MIS_Serology`, have no submodule URLs and can be left empty.

## Run locally

Use the .NET 8 SDK, EF Core 8 CLI, SQL Server, Node.js 20 and npm. Start both terminals at the repository root. You can run the two build commands without setting up a database.

### 1. Build the API

```sh
cd api/Medical-Information.API/Medical-Information.API
dotnet build
```

For local development, provide the following environment variables in the API process. The names use the .NET double underscore convention.

| Variable | Local setting |
| --- | --- |
| `ConnectionStrings__MedicalInformationConnectionString` | SQL Server connection string for the simulation database |
| `ConnectionStrings__MedicalInformationAuthConnectionString` | SQL Server connection string for a separate identity database |
| `Jwt__Key` | A fresh local signing secret. For example, use `export Jwt__Key="$(openssl rand -hex 32)"` in a POSIX shell. |
| `Jwt__Issuer` | `https://localhost:7214` |
| `Jwt__Audience` | `http://localhost:3000` |

Use dedicated development databases. Keep credentials out of source control. With the .NET development HTTPS certificate trusted and `dotnet-ef` 8 installed, apply the existing migrations and start the API.

```sh
dotnet ef database update --context MedicalInformationDbContext
dotnet ef database update --context MedicalInformationAuthDbContext
dotnet run --launch-profile https
```

Check the [local Swagger UI](https://localhost:7214/swagger) for the API routes.

### 2. Build and start the client

In the second terminal, set the API base URL before starting React. Include the `/api` prefix and omit the trailing slash.

```sh
cd client
npm ci
export REACT_APP_API_URL=https://localhost:7214/api
npm run build
npm start
```

Open [the local client](http://localhost:3000). The root route redirects to sign-in. Use the registration screen to create a local test account. The identity migration seeds the Admin and Student roles.
