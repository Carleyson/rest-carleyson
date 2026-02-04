using EvolveDb;
using Microsoft.Data.SqlClient;
using Serilog;

namespace RestASPNETcarleyson.Configurations
{
    public static class EvolveConfig
    {
        public static IServiceCollection AddEvolveMigration(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
        {
            if (environment.IsDevelopment())
            {
                var connectionString = configuration["MSSQLServerSQLConnection:MSSQLServerSQLConnectionString"];
                if (string.IsNullOrEmpty(connectionString))
                    throw new ArgumentNullException("Connection string for MSSQL Server is null or empty.");
                try
                {
                    using var evolveConnection = new SqlConnection(connectionString);
                    var evolve = new Evolve(evolveConnection, msg => Log.Information(msg))
                    {
                        Locations = new[] { "db/migrations", "db/dataset" },
                        IsEraseDisabled = true,
                    };
                    evolve.Migrate();
                }
                catch (Exception ex)
                {
                    Log.Fatal("Database migration failed.", ex);
                    throw;
                }
            }
            return services;
        }
    }
}
