# Contract Approval Backend

ASP.NET Core Web API for the Mini Contract Approval System.

## Requirements Covered

- Contract API endpoints from the documentation.
- JWT login backed by ASP.NET Core Identity user tables.
- SQL Server persistence through Entity Framework Core.
- Audit logging to console and SQL Server, including action, user, contract id, status change, result, error, and duration.

## Database

Default connection string is in `ContractApprovalBE/appsettings.json`.

```json
"DefaultConnection": "Server=localhost;Database=ContractApprovalBE;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
```

Update it if your SQL Server instance name is different, then run:

```bash
dotnet restore
dotnet ef database update --project ContractApprovalBE/ContractApprovalBE.csproj
```

## Run

```bash
dotnet run --project ContractApprovalBE/ContractApprovalBE.csproj
```

Default HTTP URL from `launchSettings.json`:

```text
http://localhost:5155
```

Swagger UI:

```text
http://localhost:5155/swagger
```

Use `POST /api/auth/login` in Swagger to get a token, then click **Authorize** and paste the JWT token.

## Auth

The project uses ASP.NET Core Identity with the default database tables:

- `AspNetUsers`
- `AspNetRoles`
- `AspNetUserClaims`
- `AspNetUserLogins`
- `AspNetUserRoles`
- `AspNetUserTokens`
- `AspNetRoleClaims`

On application startup, it seeds the default admin user from `ContractApprovalBE/appsettings.json` if that user does not exist yet.

Login:

```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "admin@example.com",
  "password": "password"
}
```

Use the returned token as:

```http
Authorization: Bearer {token}
```

All `/api/contracts` and `/api/audit-logs` endpoints require the bearer token.

## Endpoints

| Method | Endpoint | Purpose |
| --- | --- | --- |
| POST | `/api/auth/login` | Issue JWT token |
| GET | `/api/contracts` | Return paginated/searchable/sortable contracts |
| POST | `/api/contracts` | Create contract with Draft status |
| POST | `/api/contracts/{id}/submit` | Submit Draft contract |
| POST | `/api/contracts/{id}/approve` | Approve Submitted contract |
| POST | `/api/contracts/{id}/reject` | Reject Submitted contract |
| GET | `/api/audit-logs` | Return persisted audit logs |

Create contract body:

```json
{
  "contractNumber": "C-001",
  "customerName": "Example Customer",
  "contractValue": 1000000
}
```

List contracts with pagination, search, and sorting:

```http
GET /api/contracts?page=1&pageSize=10&search=TES&sortBy=createdAt&sortDirection=desc
Authorization: Bearer {token}
```

Supported query params:

```text
page, pageSize, search, sortBy, sortDirection
```

Supported `sortBy` values:

```text
createdAt, id, contractNumber, customerName, contractValue, status
```

Default sort is `createdAt desc`, then `Id desc`.

`ContractNumber` must be unique. Duplicate create requests return `400 Bad Request`.

## Workflow Rules

- New contract status is always `Draft`.
- Only `Draft` contracts can be submitted.
- Only `Submitted` contracts can be approved.
- Only `Submitted` contracts can be rejected.
- Invalid transitions return `400 Bad Request`.
- Missing contracts return `404 Not Found`.
- Missing or invalid JWT returns `401 Unauthorized`.

## Audit Logs

Audit logs are written to:

- Console output, for live debugging while the app runs.
- SQL Server table `AuditLogs`, for persistent audit history.

Look for `AuditStart` and `AuditEnd` entries in the console.

Example fields:

```text
Function=ApproveContract Action=APPROVE_CONTRACT User=admin ContractId=1 OldStatus=Submitted NewStatus=Approved Result=Success DurationMs=12
```

The `AuditLogs` table stores:

```text
Id, Timestamp, CorrelationId, FunctionName, Action, Username, ContractId,
OldStatus, NewStatus, RequestBodySummary, Result, ErrorMessage, DurationMs, CreatedAt
```

Read latest audit logs:

```http
GET /api/audit-logs?take=100
Authorization: Bearer {token}
```

Optional query filters:

```text
take, contractId, result, action
```
