using System.Data;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<EstimateRepository>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/estimates", StringComparison.OrdinalIgnoreCase))
    {
        context.Response.Headers.CacheControl = "no-store, no-cache, must-revalidate";
        context.Response.Headers.Pragma = "no-cache";
        context.Response.Headers.Expires = "0";
    }

    await next();
});

app.MapGet("/estimates", async (
    EstimateRepository repository,
    CancellationToken cancellationToken) =>
{
    try
    {
        var result = await repository.GetAllAsync(cancellationToken);

        return Results.Ok(result);
    }
    catch (SqlException)
    {
        return Results.Problem(
            title: "Azure SQL query failed",
            detail: "Check the Azure SQL connection string, credentials, firewall rules, and whether the Estimate table exists.",
            statusCode: StatusCodes.Status500InternalServerError);
    }
    catch (InvalidOperationException exception)
    {
        return Results.Problem(
            title: "Azure SQL configuration is incomplete",
            detail: exception.Message,
            statusCode: StatusCodes.Status500InternalServerError);
    }
});

app.Run();

internal sealed record Estimate(
    int EstimateId,
    DateOnly EstimateDate,
    string CustomerName,
    string Phone,
    string Email,
    string City,
    string State,
    string ZipCode,
    decimal Amount);

internal sealed record EstimateSearchResponse(
    IReadOnlyList<Estimate> Data,
    decimal TotalAmount);

internal sealed class EstimateRepository(IConfiguration configuration)
{
    private readonly string _connectionString = ResolveConnectionString(configuration);

    private static string ResolveConnectionString(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("AzureSql")
            ?? throw new InvalidOperationException("Connection string 'AzureSql' is not configured.");

        if (!connectionString.Contains("{your_password}", StringComparison.Ordinal))
        {
            return connectionString;
        }

        var password = configuration["AzureSql:Password"]
            ?? Environment.GetEnvironmentVariable("AZURE_SQL_PASSWORD");

        if (string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Azure SQL password is not configured. Set AzureSql:Password or the AZURE_SQL_PASSWORD environment variable.");
        }

        return connectionString.Replace("{your_password}", password, StringComparison.Ordinal);
    }

    public async Task<EstimateSearchResponse> GetAllAsync(CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT
                EstimateId,
                EstimateDate,
                CustomerName,
                Phone,
                Email,
                City,
                State,
                ZipCode,
                Amount,
                SUM(Amount) OVER () AS TotalAmount
            FROM Estimate
            ORDER BY EstimateDate DESC, EstimateId DESC;
            """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);

        var estimates = new List<Estimate>();
        decimal totalAmount = 0;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            totalAmount = reader.GetDecimal(reader.GetOrdinal("TotalAmount"));
            estimates.Add(new Estimate(
                reader.GetInt32(reader.GetOrdinal("EstimateId")),
                DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("EstimateDate"))),
                reader.GetString(reader.GetOrdinal("CustomerName")),
                reader.GetString(reader.GetOrdinal("Phone")),
                reader.GetString(reader.GetOrdinal("Email")),
                reader.GetString(reader.GetOrdinal("City")),
                reader.GetString(reader.GetOrdinal("State")),
                reader.GetString(reader.GetOrdinal("ZipCode")),
                reader.GetDecimal(reader.GetOrdinal("Amount"))));
        }

        return new EstimateSearchResponse(estimates, totalAmount);
    }
}
