using Microsoft.Extensions.Logging;
using Npgsql;

namespace Infrastructure.DataContext;

public class Context(Logger<Context> logger)
{
    const string connectionString = "Server=localhost;Database=WorkSpace;User Id=postgres;Password=mansur211";
    public NpgsqlConnection GetConnection()
    {
        logger.LogInformation("Getting connection...");
        try
        {
            return new NpgsqlConnection(connectionString);
        }
        catch (System.Exception)
        {
            logger.LogError("Couldn't get the Npgsql connection");
            throw;
        }
    }
}
