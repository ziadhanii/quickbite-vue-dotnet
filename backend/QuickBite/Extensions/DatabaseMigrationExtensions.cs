using Microsoft.EntityFrameworkCore;

namespace QuickBite.Extensions;

public static class DatabaseMigrationExtensions
{
    /// <summary>
    /// Applies pending EF Core migrations on startup so a fresh container (or a brand new
    /// database) comes up with the schema it needs without a manual step.
    /// </summary>
    public static async Task MigrateDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await dbContext.Database.MigrateAsync();
    }
}
