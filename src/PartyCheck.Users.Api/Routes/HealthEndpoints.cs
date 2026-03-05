using System.Data.Common;
using PartyCheck.Users.Api.Infrastructure.Database;

namespace PartyCheck.Users.Api.Routes;

public static class HealthEndpoints
{
    public static void Map(RouteGroupBuilder group)
    {
        group.MapGet("/", Get);
        group.MapGet("/ping", Ping);
    }

    private static async Task<IResult> Get(IDbConnectionFactory connectionFactory, ILoggerFactory loggerFactory)
    {
        var logger = loggerFactory.CreateLogger("HealthCheck");
        string dbStatus;

        try
        {
            using var connection = connectionFactory.CreateConnection();
            if (connection is DbConnection dbConnection)
                await dbConnection.OpenAsync();
            else
                connection.Open();
            dbStatus = "Connected";
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Database health check failed");
            dbStatus = "Disconnected";
        }

        return TypedResults.Ok(new HealthResponse
        {
            Status = "Healthy",
            Timestamp = DateTime.UtcNow,
            Service = "PartyCheck.Users.Api",
            Database = dbStatus
        });
    }

    private static IResult Ping() =>
        TypedResults.Ok(new PingResponse { Status = "Pong", Timestamp = DateTime.UtcNow });
}
