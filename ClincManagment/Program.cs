using ClincManagment.contexts;
using ClincManagment.profile;
using ClincManagment.Repositores.classes;
using ClincManagment.Repositores.interfaces;
using ClincManagment.services.classes;
using ClincManagment.services.interfaces;
using ClinicManagment.Exceptions;
using ClinicManagment.services.classes;
using ClinicManagment.services.interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClincManagment
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            #region services
            // Add services to the container.

            builder.Services.AddControllers();
            //builder.Services.AddOpenApi();

            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<clinicDBcontext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            builder.Services.AddAutoMapper(config =>
            {
                config.AddProfile(new MappingProfile());
            });

            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped< IClinicservice, clinicService>();
            builder.Services.AddScoped<IPatientService, PatientService>();
            builder.Services.AddExceptionHandler<GlobalExceptionHandler>().AddProblemDetails();
            #endregion 

            #region middlewares
            var app = builder.Build();
            await app.migrateANDseedAsync();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                //app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            
            app.UseHttpsRedirection();

            app.UseAuthorization();

            
            app.MapControllers();

            app.Run();
            #endregion
        }
    }
}
