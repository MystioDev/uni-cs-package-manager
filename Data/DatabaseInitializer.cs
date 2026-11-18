using Microsoft.EntityFrameworkCore;

namespace uni_cs_package_manager.Data;

public static class DatabaseInitializer
{
    public static void Initialize()
    {
        using var context = new AppDbContext();
        context.Database.Migrate();
        DatabaseSeeder.SeedIfEmpty(context);
    }
}
