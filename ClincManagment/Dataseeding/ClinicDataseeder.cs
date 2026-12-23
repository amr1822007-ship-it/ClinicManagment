
using ClincManagment.contexts;
using ClincManagment.Entites;
using ClinicManagment.Entites;
using Microsoft.EntityFrameworkCore;

using System.Text.Json;
using System.Text.Json.Serialization;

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

            if(!await dbcontext.patients.AnyAsync(ct))
            {
                var patients = LoadFromJson<patient>(filepath, "patients.json");
                dbcontext.patients.AddRange(patients);
                logger.LogInformation($"Seeding {patients.Count} patients");
            }

            if (dbcontext.ChangeTracker.HasChanges()){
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
            options.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path), options) ?? new List<T>();
        }
    }
}
