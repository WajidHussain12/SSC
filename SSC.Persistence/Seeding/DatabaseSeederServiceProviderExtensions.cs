using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SSC.Application.Interfaces.Seeding;
using SSC.Persistence.Options;

namespace SSC.Persistence.Seeding
{
    public static class DatabaseSeederServiceProviderExtensions
    {
        public static async Task RunDatabaseSeederAsync(
            this IServiceProvider serviceProvider,
            IConfiguration configuration,
            CancellationToken cancellationToken = default)
        {
            var seedSettings = configuration
                .GetSection(SeedSettings.SectionName)
                .Get<SeedSettings>() ?? new SeedSettings();

            if (!seedSettings.RunOnStartup)
            {
                return;
            }

            using var scope = serviceProvider.CreateScope();
            var logger = scope.ServiceProvider
                .GetRequiredService<ILoggerFactory>()
                .CreateLogger("DatabaseSeederStartup");

            logger.LogInformation("SeedSettings:RunOnStartup is enabled. Running database seed.");

            var databaseSeeder = scope.ServiceProvider.GetRequiredService<IDatabaseSeeder>();
            await databaseSeeder.SeedAsync(cancellationToken);
        }
    }
}
