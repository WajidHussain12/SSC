namespace SSC.Application.Interfaces.Seeding
{
    public interface IDatabaseSeeder
    {
        Task SeedAsync(CancellationToken cancellationToken = default);
    }
}
