# Build and Execution Guide

## 1. Purpose

This document describes the procedures for restoring dependencies, building, running, and verifying the Business Operations &amp; Payment Management application.

It also maintains a record of technical issues encountered during development, including:

- Build and compilation errors
- NuGet dependency and package compatibility issues
- Configuration problems
- Runtime and application startup issues
- API execution and connectivity issues
- Environment-specific execution problems
- IDE and MSBuild integration issues

This is a living document. It will be updated as the project evolves and new execution-related issues are encountered.

## 2. Development Environment

| Component              | Current Configuration                      |
| ---------------------- | ------------------------------------------ |
| IDE                    | JetBrains Rider                            |
| Operating System       | Windows                                    |
| Framework              | .NET 10                                    |
| Target Framework       | `net10.0`                                  |
| SDK                    | .NET SDK 10.0.101                          |
| MSBuild                | 18.0.6                                     |
| API Framework          | [ASP.NET](http://ASP.NET) Core Web API     |
| API Project            | `BusinessOperations.API`                   |
| Application Project    | `BusinessOperations.Application`           |
| Domain Project         | `BusinessOperations.Domain`                |
| Infrastructure Project | `BusinessOperations.Infrastructure`        |
| Solution               | `BusinessOperations.PaymentManagement.sln` |
| Database               | PostgreSQL 16 (integration pending)        |
| API Documentation      | OpenAPI                                    |

The .NET SDK is managed through JetBrains Rider. The system-wide PATH is not currently configured to expose the `dotnet` command. Therefore, Rider's terminal is the primary environment for executing .NET CLI commands.

The SDK and MSBuild versions above were verified from Rider's terminal using `dotnet --info`.

### 2.1 Solution Structure

The solution currently contains four projects:

```
BusinessOperations.PaymentManagement/
│
├── BusinessOperations.API/
│
├── BusinessOperations.Application/
│
├── BusinessOperations.Domain/
│
├── BusinessOperations.Infrastructure/
│
├── doc/
│   ├── EXECUTIVE_OVERVIEW.md
│   ├── ARCHITECTURE.md
│   ├── DEVELOPMENT_PLAN.md
│   ├── TESTING_STRATEGY.md
│   └── BUILD_EXECUTION.md
│
├── BusinessOperations.PaymentManagement.sln
└── README.md
```

The solution follows a layered monolithic architecture.

### 2.2 Project References

The following project references have been configured and verified:

| Source Project                      | References                  |
| ----------------------------------- | --------------------------- |
| `BusinessOperations.API`            | Application, Infrastructure |
| `BusinessOperations.Application`    | Domain                      |
| `BusinessOperations.Domain`         | None                        |
| `BusinessOperations.Infrastructure` | Application, Domain         |

The Domain project has no project dependencies.

The solution build has been verified successfully with these references in place.

## 3. NuGet Package Restore

NuGet packages must be restored before building the solution, particularly after modifying package references.

### Procedure in Rider

1. Open the solution in JetBrains Rider.
2. Locate `BusinessOperations.PaymentManagement.sln` in the Solution Explorer.
3. Use Rider's NuGet package restore functionality.
4. Wait for package resolution to complete.
5. Check the installed package versions in Rider's NuGet window.

### Alternative: .NET CLI

From the solution root directory, open Rider's terminal and execute:

```
dotnet restore BusinessOperations.PaymentManagement.sln
```

This is the standard CLI restore command. The solution's successful build also confirms that its required dependencies could be resolved.

### Current Package References

The API project currently references:

| Package                        | Version | Purpose                                            |
| ------------------------------ | ------- | -------------------------------------------------- |
| `Microsoft.AspNetCore.OpenApi` | 10.0.1  | [ASP.NET](http://ASP.NET) Core OpenAPI integration |
| `Microsoft.OpenApi`            | 2.7.5   | OpenAPI document model and functionality           |

The explicit `Microsoft.OpenApi` reference is required to resolve the dependency vulnerability described in Section 9.

Additional package references, including Entity Framework Core and Npgsql, will be introduced when database integration begins.

## 4. Building the Solution

### 4.1 Procedure in Rider

1. Open the solution in JetBrains Rider.
2. Select **Build → Build Solution**.
3. Wait for the build operation to finish.
4. Inspect the Build output.
5. Confirm that all four projects build successfully.

### 4.2 Alternative: .NET CLI

From the solution root directory, execute:

```
dotnet build BusinessOperations.PaymentManagement.sln
```

This command has been executed successfully from Rider's terminal.

### Expected Result

A successful build should report:

- Build completed successfully.
- Zero errors.
- No unresolved dependency or vulnerability warnings.

### Current Build Result

**Status: Successful**

The solution has been built successfully after resolving the OpenAPI dependency warning and configuring all four projects and their references.

| Result           | Value      |
| ---------------- | ---------- |
| Build status     | Successful |
| Errors           | 0          |
| Warnings         | 0          |
| Target Framework | `net10.0`  |
| Projects built   | 4          |

## 5. Running the API

The application currently has two launch profiles configured in `BusinessOperations.API/Properties/launchSettings.json`.

| Profile | URL                                                |
| ------- | -------------------------------------------------- |
| HTTP    | [`http://localhost:5150`](http://localhost:5150)   |
| HTTPS   | [`https://localhost:7291`](https://localhost:7291) |

The HTTPS profile also exposes the HTTP endpoint.

### Recommended Execution Profile

Use the **HTTPS** launch profile in Rider.

### Procedure

1. Select the HTTPS run configuration from Rider's run configuration selector.
2. Click the Run button.
3. Inspect the Run output.
4. Confirm that the application starts and listens on the configured HTTPS endpoint.

The application currently uses the Development environment for both launch profiles.

### Alternative: .NET CLI

The following is the corresponding CLI command for running the API project from the solution root:

```
dotnet run --project .\BusinessOperations.API\BusinessOperations.API.csproj
```

The Rider HTTPS launch profile remains the recommended execution method because it uses the configured launch settings.

**Verification status:** Application startup and the configured endpoints were verified through Rider. The CLI run command is documented as an alternative; separate CLI execution has not yet been recorded.

## 6. OpenAPI Verification

OpenAPI is enabled through [ASP.NET](http://ASP.NET) Core's OpenAPI integration.

The application maps the OpenAPI document in the Development environment.

### Verification URL

[`https://localhost:7291/openapi/v1.json`](https://localhost:7291/openapi/v1.json)

### Expected Result

The browser should display a JSON document containing:

- OpenAPI specification version
- API information
- Server URL
- Registered API paths

### Current Verification Result

**Status: Successful**

The following response was received:

```
{
  "openapi": "3.1.1",
  "info": {
    "title": "BusinessOperations.API | v1",
    "version": "1.0.0"
  },
  "servers": [
    {
      "url": "https://localhost:7291/"
    }
  ],
  "paths": {}
}
```

The empty `paths` object is expected at the current stage because no business API endpoints have been implemented yet.

As controllers and endpoints are added, their API definitions should appear in the generated OpenAPI document.

## 7. Important Runtime Behaviour

### 7.1 Root URL Returns 404

The following URLs currently return HTTP 404:

- [`https://localhost:7291`](https://localhost:7291)
- [`http://localhost:5150`](http://localhost:5150)

This is expected.

The application does not currently map a root (`/`) endpoint. The absence of a root endpoint does not indicate that the application has failed to start.

Use the OpenAPI verification URL to confirm the current API documentation endpoint.

### 7.2 OpenAPI Document Has No API Paths

The OpenAPI document currently contains:

```
"paths": {}
```

This is expected because no business API controllers or endpoints have been implemented.

Once the first business endpoint is created, the OpenAPI document should be checked again to verify that the endpoint is registered.

## 8. Build and Execution Issues Log

This section records issues actually encountered during development.

### Issue 001 — Vulnerable Microsoft.OpenApi NuGet Dependency

**Date:** 7 December 2026

**Category:** NuGet dependency security / Build warning

**Observed Behaviour**

The initial build succeeded but produced one NuGet vulnerability warning:

```
Warning NU1903:
Package 'Microsoft.OpenApi' 2.0.0 has a known high severity vulnerability.

https://github.com/advisories/GHSA-v5pm-xwqc-g5wc
```

Build result before the fix:

- Build succeeded.
- Zero errors.
- One warning.

**Investigation**

The project directly referenced:

```
<PackageReference Include="Microsoft.AspNetCore.OpenApi"
                  Version="10.0.1"/>
```

The underlying `Microsoft.OpenApi` package was being resolved as a transitive dependency at version 2.0.0.

The security advisory identified the affected package version range and the patched version 2.7.5.

**Root Cause**

The [ASP.NET](http://ASP.NET) Core OpenAPI integration brought in a vulnerable transitive version of `Microsoft.OpenApi`.

**Resolution**

An explicit package reference was added to `BusinessOperations.API.csproj`:

```
<ItemGroup>
    <PackageReference Include="Microsoft.AspNetCore.OpenApi"
                      Version="10.0.1"/>
    <PackageReference Include="Microsoft.OpenApi"
                      Version="2.7.5"/>
</ItemGroup>
```

This ensures that the project resolves the explicitly referenced patched package version.

**Verification**

After the change:

1. Rider recognized both packages as installed.
2. The solution was rebuilt.
3. The build completed successfully.
4. The build reported zero errors and zero warnings.
5. The OpenAPI JSON endpoint was tested again.
6. The OpenAPI document loaded successfully.

**Final Status:** Resolved and verified.

### Issue 002 — Temporary Rider/MSBuild Connection Failure

**Date:** 8 December 2026

**Category:** IDE / MSBuild integration

**Observed Behaviour**

After creating the Application, Domain, and Infrastructure class library projects, Rider temporarily displayed the API project as failed to load.

The IDE reported an MSBuild connection failure.

**Investigation**

The following command was executed in Rider's terminal:

```
dotnet --info
```

The output confirmed:

- .NET SDK: 10.0.101
- MSBuild: 18.0.6
- .NET Runtime: 10.0.1
- [ASP.NET](http://ASP.NET) Core Runtime: 10.0.1
- Architecture: x64

The SDK was available through Rider's managed .NET environment.

The following command was then executed:

```
dotnet build BusinessOperations.PaymentManagement.sln
```

**Root Cause**

The exact underlying cause of the temporary Rider/MSBuild connection failure has not been established.

**Resolution / Recovery**

The solution was built successfully from Rider's terminal using the .NET CLI.

Following the successful build, Rider recovered and the project-load issue was no longer observed.

**Verification**

1. Confirmed SDK and MSBuild versions using `dotnet --info`.
2. Built the complete solution.
3. Confirmed successful compilation.
4. Confirmed that Rider recognized the projects again.

**Final Status:** Recovered; underlying cause not established.

## 9. Execution Issue Recording Template

New execution issues should be recorded using the following structure:

### Issue NNN — Issue Title

**Date:**

**Category:**

**Observed Behaviour:**

Describe the actual error, warning, or unexpected behaviour.

**Investigation:**

Record the investigation steps and relevant findings.

**Root Cause:**

Explain the identified cause. If the cause is not yet established, state that explicitly.

**Resolution:**

Describe the changes made to resolve the issue.

**Verification:**

Record the tests or execution steps used to confirm the resolution.

**Final Status:** Resolved / Open / Workaround Applied / Recovered

---

## 10. Current Execution Status

| Activity                                    | Status                  |
| ------------------------------------------- | ----------------------- |
| Rider project setup                         | Completed               |
| .NET SDK configuration in Rider             | Verified                |
| Four-project solution creation              | Completed               |
| Project references                          | Configured and verified |
| NuGet package resolution                    | Completed               |
| OpenAPI dependency vulnerability resolution | Completed               |
| Solution build                              | Successful              |
| Build warnings                              | 0                       |
| HTTPS application startup                   | Verified                |
| OpenAPI endpoint                            | Verified                |
| Business API endpoints                      | Pending                 |
| PostgreSQL integration                      | Pending                 |
| Entity Framework Core integration           | Pending                 |
| Payment gateway integration                 | Pending                 |
| Automated test execution                    | Pending                 |

## 11. Maintenance Guidelines

1. Update this document whenever a significant build or execution issue is encountered.
2. Record the actual error message rather than relying only on a paraphrased description.
3. Document the root cause only after sufficient investigation.
4. If the root cause is unknown, explicitly record that it has not been established.
5. Record the resolution and the verification evidence.
6. Keep resolved issues in the document as a historical technical reference.
7. Update the current execution status as development progresses.
8. Distinguish between commands that have been verified and commands documented as standard procedures but not yet executed.
9. Keep environment versions and project structure current as the solution evolves.

The objective is to maintain a practical technical record of the project's development and execution experience.
