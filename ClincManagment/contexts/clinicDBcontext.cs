using ClincManagment.Entites;
using Microsoft.EntityFrameworkCore;

namespace ClincManagment.contexts
{
    public class clinicDBcontext : DbContext
    {
        public clinicDBcontext(DbContextOptions<clinicDBcontext> options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(clinicDBcontext).Assembly);
        }
        public DbSet<clinic> clinics { get; set; }
    }
}