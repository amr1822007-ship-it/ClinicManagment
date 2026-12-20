using System.Text.Json.Serialization;
using System.Text.Json;
using ClincManagment.contexts;
using Microsoft.EntityFrameworkCore;
using ClincManagment.Entites;
using System.Data.Common;

namespace ClincManagment.Dataseeding
{
    public static class ClinicDataseeder
    {
        public static async Task seedAsync(clinicDBcontext dbcontext, string filepath , ILogger logger , CancellationToken ct = default)
        {
            if (!await dbcontext.clinics.AnyAsync(ct)){
                var clinics = LoadFromJson<clinic>(filepath, "clinics.json");
                dbcontext.clinics.AddRange(clinics);
                logger.LogInformation($"Seeding {clinics.Count} clinics");
            }

            if(dbcontext.ChangeTracker.HasChanges()){
                await dbcontext.SaveChangesAsync(ct);
            }
        }

        public static List<T> LoadFromJson<T> (string folder , string filename)
        {
            var path = Path.Combine(folder, filename);
            if(!File.Exists(path))
            {
                throw new FileNotFoundException($"File not found: {path}");
            }
            
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path), options) ?? new List<T>();
        }
    }
}
