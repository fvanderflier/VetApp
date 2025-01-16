namespace BuildingBlocks.Infrastructure.EFCore;

public interface IDataSeeder
{
    Task SeedAllAsync();
}
