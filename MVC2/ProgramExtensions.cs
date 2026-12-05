using Microsoft.EntityFrameworkCore;
using MVC2.Contexts;
using MVC2.DataSeeding;

namespace MVC2
{
    public static class ProgramExtensions
    {
        public static async Task<WebApplication> MigrationAndSeedData(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();

            if((await dbContext.Database.GetPendingMigrationsAsync()).Any())
            {
               await dbContext.Database.MigrateAsync();  //Update-Database
            }

            var folderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
            await GymDataSeeding.SeedAsync(dbContext, folderPath);
            return app;
        }
    }
}
