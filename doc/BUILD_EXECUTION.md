# Build Execution Guide — V1

## 1. Purpose

This document describes the practical local build and development workflow for BOMS V1. It complements the Development Plan; it does not replace feature-level design or acceptance criteria.

## 2. Development Environment

- Windows development workstation.
- JetBrains Rider.
- .NET 10 SDK.
- PostgreSQL 16.
- Git.
- GitHub repository.

Docker and cloud services are not required for the initial V1 workflow.

## 3. Existing Solution

The current solution was created as:

`BusinessOperations.RetailManagement.sln`

The current project names are:
- `BusinessOperations.API`
- `BusinessOperations.Application`
- `BusinessOperations.Domain`
- `BusinessOperations.Infrastructure`

The payment-oriented solution/repository naming is now inconsistent with the approved V1 scope. **Do not rename automatically.** Decide and execute solution and GitHub repository renaming as a separate, reviewed maintenance task after the documentation has been approved.

## 4. Configuration and Secrets

- Keep connection strings and credentials out of source control.
- Use local development configuration or .NET user secrets as appropriate.
- Keep environment-specific configuration separate.
- Do not commit real customer information or credentials.
- Ensure test configuration points only to a test database.

## 5. Build and Verification Workflow

From the solution directory:

```powershell
dotnet --info
dotnet restore
dotnet build
dotnet test
```

Run commands from Rider's terminal or a PowerShell terminal. If the solution file is renamed, update the command path accordingly.

For focused development:
1. Run the relevant test project.
2. Build the affected project/solution.
3. Run integration tests against PostgreSQL for persistence-sensitive changes.
4. Review the diff and working tree.

## 6. Database Workflow

When persistence is introduced:
- Configure the PostgreSQL connection locally.
- Add EF Core migrations from the appropriate project/startup-project context.
- Review generated migration code before applying it.
- Apply migrations to the development database.
- Verify schema and constraints.
- Use a separate database for integration tests.

Exact EF Core CLI commands should be documented when the DbContext and design-time configuration have been implemented; do not invent commands tied to types or project names that may not yet exist.

## 7. Incremental Execution

Implement one vertical slice at a time:
- Tests first.
- Minimum implementation.
- Persistence/API integration.
- Verification.
- Documentation update.

Do not create speculative modules or folders before a concrete feature requires them.

## 8. Git Workflow

Before any commit:
```powershell
git status
git diff --check
git diff
```

Only commit or push after explicit approval. Keep commits focused and descriptive. Do not rewrite published history as part of routine scope changes.

## 9. Troubleshooting

When a build or test fails:
1. Capture the complete error output.
2. Identify whether the issue is restore, compilation, configuration, database connectivity or test behaviour.
3. Fix the underlying cause rather than suppressing the failure.
4. Rerun the smallest relevant verification, then the broader suite.
5. Confirm the final Git status.
