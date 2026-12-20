using ClincManagment.contexts;
using ClincManagment.Dataseeding;
using Microsoft.EntityFrameworkCore;

namespace ClincManagment
{
    public static class ProgramExtentions
    {
        public static async Task migrateANDseedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var dbcontext = scope.ServiceProvider.GetRequiredService<clinicDBcontext>();


            var logger = scope.ServiceProvider.GetRequiredService<ILogger<clinicDBcontext>>();

            var pending = (await dbcontext.Database.GetPendingMigrationsAsync()).ToList();

            if(pending.Count > 0)
            {
                logger.LogInformation($"Applying {pending.Count} pending migrations");
                await dbcontext.Database.MigrateAsync();
            }

            var filespath = Path.Combine(app.Environment.ContentRootPath, "Dataseeding", "SeedData");
            await ClinicDataseeder.seedAsync(dbcontext, filespath, logger);
        }
    }
}
