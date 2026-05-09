using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace SSC.Persistence.Context
{
    public sealed class ApplicationDbContextFactory
        : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        private const string DesignTimeConnectionString =
            "server=localhost;port=3306;database=lcs_ssc;user=[DB_USERNAME];password=[DB_PASSWORD];Allow User Variables=True;SslMode=none;Connection Timeout=60;";

        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
                ?? "Development";

            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true)
                .AddJsonFile($"appsettings.{environment}.json", optional: true)
                .AddJsonFile(Path.Combine("SSC.API", "appsettings.json"), optional: true)
                .AddJsonFile(Path.Combine("SSC.API", $"appsettings.{environment}.json"), optional: true)
                .AddJsonFile(Path.Combine("..", "SSC.API", "appsettings.json"), optional: true)
                .AddJsonFile(Path.Combine("..", "SSC.API", $"appsettings.{environment}.json"), optional: true)
                .AddEnvironmentVariables()
                .Build();

            var connectionString = configuration.GetConnectionString("SSC_ConnectionString");
            if (string.IsNullOrWhiteSpace(connectionString)
                || connectionString.Contains("[DB_PORT]", StringComparison.Ordinal)
                || connectionString.Contains("[DB_SERVER]", StringComparison.Ordinal))
            {
                connectionString = DesignTimeConnectionString;
            }

            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            optionsBuilder.UseMySql(
                connectionString,
                new MySqlServerVersion(new Version(8, 0, 0)),
                mySqlOptions =>
                {
                    mySqlOptions.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
                });

            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}
