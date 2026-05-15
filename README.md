# Insurance Estimate Search PoC

This is a minimal proof of concept for searching insurance estimates and returning an aggregated total amount from Azure SQL.

## Scope

- Estimate data is assumed to be pre-calculated.
- No pricing engine is included.
- No external system integration is included.
- The PoC focuses only on storing data, searching data, and aggregating `SUM(Amount)`.

## Components

- Azure SQL table and seed data: `sql/estimate.sql`
- .NET 8 minimal API: `Program.cs`
- Minimal HTML + JavaScript UI: `wwwroot/index.html`

## API

`GET /estimates`

Optional query parameters:

- `estimateId`
- `dateFrom`
- `dateTo`
- `customerName`

Example:

```http
GET /estimates?dateFrom=2026-04-01&dateTo=2026-04-30&customerName=Tanaka
```

Response shape:

```json
{
  "data": [
    {
      "estimateId": 1001,
      "estimateDate": "2026-04-01",
      "customerName": "Aya Tanaka",
      "phone": "555-0101",
      "email": "aya.tanaka@example.com",
      "city": "Seattle",
      "state": "WA",
      "zipCode": "98101",
      "amount": 1250.00
    }
  ],
  "totalAmount": 1250.00
}
```

## Data Flow

1. The UI sends search conditions to `/estimates` using `fetch`.
2. The API builds a parameterized SQL query and sends it to Azure SQL.
3. Azure SQL returns the filtered estimate rows and the windowed `SUM(Amount)`.
4. The API maps the result into JSON.
5. The UI renders the rows and total amount.

## Design Philosophy

- This is a PoC for fast validation, not a full production design.
- Estimate amounts are already calculated before they reach this system.
- The value being validated is simple search plus aggregation over stored estimate data.
- The architecture is intentionally simplified so the team can validate Azure SQL search behavior quickly.

## Run

1. Create the `Estimate` table and seed data by running `sql/estimate.sql` against your Azure SQL database.
2. Update the `ConnectionStrings:AzureSql` value in `appsettings.json`.
3. Start the app:

```powershell
dotnet run
```

4. Open `http://localhost:5000` or the HTTPS URL shown by ASP.NET Core at startup.
