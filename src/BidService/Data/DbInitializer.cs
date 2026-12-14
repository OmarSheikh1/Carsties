using System.Reflection;
using DbUp;

namespace BidService.Data;

public class DbInitializer
{
    public static void InitDb(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        var connectionString = config.GetConnectionString("BidDbConnection");
        
        EnsureDatabase.For.PostgresqlDatabase(connectionString);

        var updater = DeployChanges.To
            .PostgresqlDatabase(connectionString)
            .WithScriptsAndCodeEmbeddedInAssembly(Assembly.GetExecutingAssembly())
            .LogToConsole()
            .Build();
        var result = updater.PerformUpgrade();

        if (!result.Successful)
        {
            throw result.Error;
        }
    }
}