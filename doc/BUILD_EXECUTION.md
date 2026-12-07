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

This is a living document. It will be updated as the project evolves and new execution-related issues are encountered.

## 2. Development Environment

| Component         | Current Configuration                      |
| ----------------- | ------------------------------------------ |
| IDE               | JetBrains Rider                            |
| Framework         | .NET 10                                    |
| Target Framework  | `net10.0`                                  |
| SDK               | .NET SDK 10.0.101                          |
| API Framework     | [ASP.NET](http://ASP.NET) Core Web API     |
| API Project       | `BusinessOperations.API`                   |
| Solution          | `BusinessOperations.PaymentManagement.sln` |
| Database          | PostgreSQL 16 (integration pending)        |
| API Documentation | OpenAPI                                    |
| Operating System  | Windows                                    |

The .NET SDK is managed through JetBrains Rider. The system-wide PATH is not currently configured to expose the `dotnet` command. Therefore, Rider is the primary tool for building and running the solution.

## 3. NuGet Package Restore

NuGet packages must be restored before building the solution, particularly after modifying package references.

### Procedure

1. Open the solution in JetBrains Rider.
2. Locate `BusinessOperations.PaymentManagement.sln` in the Solution Explorer.
3. Use Rider's NuGet package restore functionality.
4. Wait for package resolution to complete.
5. Check the installed package versions in Rider's NuGet window.

### Current Package References

The API project currently references:

| Package                      | Version | Purpose                                            |
| ---------------------------- | ------- | -------------------------------------------------- |
| Microsoft.AspNetCore.OpenApi | 10.0.1  | [ASP.NET](http://ASP.NET) Core OpenAPI integration |
| Microsoft.OpenApi            | 2.7.5   | OpenAPI document model and functionality           |

The explicit `Microsoft.OpenApi` reference is required to resolve the dependency vulnerability described in Section 8.

## 4. Building the Solution

### Procedure

1. Open the solution in JetBrains Rider.
2. Select **Build → Build Solution**.
3. Wait for the build operation to finish.
4. Inspect the Build output.

### Expected Result

A successful build should report:

- Build completed successfully.
- Zero errors.
- No unresolved dependency or vulnerability warnings.

### Current Build Result

**Status: Successful**

The solution has been built successfully after resolving the OpenAPI dependency warning.

| Result           | Value      |
| ---------------- | ---------- |
| Build status     | Successful |
| Errors           | 0          |
| Warnings         | 0          |
| Target Framework | net10.0    |

## 5. Running the API

The application currently has two launch profiles configured in `Properties/launchSettings.json`.

| Profile                         | URL                                                |
| ------------------------------- | -------------------------------------------------- |
| HTTP                            | [`http://localhost:5150`](http://localhost:5150)   |
| HTTPS                           | [`https://localhost:7291`](https://localhost:7291) |
| HTTPS profile also exposes HTTP | [`http://localhost:5150`](http://localhost:5150)   |

### Recommended Execution Profile

Use the **HTTPS** launch profile in Rider.

### Procedure

1. Select the HTTPS run configuration from Rider's run configuration selector.
2. Click the Run button.
3. Inspect the Run output.
4. Confirm that the application starts and listens on the configured HTTPS endpoint.

The application currently uses the Development environment for both launch profiles.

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

The empty `paths` object is expected at the current stage because no business API controllers or endpoints have been implemented yet.

## 7. Important Runtime Behaviour

### Root URL Returns 404

The following URLs currently return HTTP 404:

- [`https://localhost:7291`](https://localhost:7291)
- [`http://localhost:5150`](http://localhost:5150)

This is expected.

The application does not currently map a root (`/`) endpoint. The absence of a root endpoint does not indicate that the application has failed to start.

Use the OpenAPI verification URL to confirm the current API documentation endpoint.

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

**Final Status:** Resolved / Open / Workaround Applied

---

## 10. Current Execution Status

| Activity                                    | Status     |
| ------------------------------------------- | ---------- |
| Rider project setup                         | Completed  |
| .NET SDK configuration in Rider             | Completed  |
| NuGet package resolution                    | Completed  |
| OpenAPI dependency vulnerability resolution | Completed  |
| Solution build                              | Successful |
| Build warnings                              | 0          |
| HTTPS application startup                   | Verified   |
| OpenAPI endpoint                            | Verified   |
| Business API endpoints                      | Pending    |
| PostgreSQL integration                      | Pending    |
| Automated test execution                    | Pending    |

## 11. Maintenance Guidelines

1. Update this document whenever a significant build or execution issue is encountered.
2. Record the actual error message rather than relying only on a paraphrased description.
3. Document the root cause only after sufficient investigation.
4. Record the resolution and the verification evidence.
5. Keep resolved issues in the document as a historical technical reference.
6. Update the current execution status as development progresses.

The objective is to maintain a practical technical record of the project's development and execution experience.
