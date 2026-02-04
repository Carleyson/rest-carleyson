using Microsoft.EntityFrameworkCore;
using RestASPNETcarleyson.Model.Context;

namespace RestASPNETcarleyson.Configurations
{
    public static class DatabaseConfig
    {
        public static IServiceCollection AddDataBaseConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration["MSSQLServerSQLConnection:MSSQLServerSQLConnectionString"];

            if (string.IsNullOrEmpty(connectionString))
                throw new ArgumentNullException("Connection string for MSSQL Server is null or empty.");

            services.AddDbContext<MSSQLCONTEXT>(options =>
                options.UseSqlServer(connectionString));
            return services;
        }
    }
}
