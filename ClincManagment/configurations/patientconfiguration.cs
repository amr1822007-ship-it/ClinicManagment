using ClinicManagment.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Identity.Client;

namespace ClinicManagment.configurations
{
    public class patientconfiguration : IEntityTypeConfiguration<patient>
    {
        public void Configure(EntityTypeBuilder<patient> builder)
        {             
            builder.Property(p => p.Name).IsRequired().HasMaxLength(100);
            builder.Property(p => p.Phone).IsRequired().HasMaxLength(20);
            builder.HasIndex(p => p.Phone).IsUnique();

            builder.Property(p => p.email).IsRequired().HasMaxLength(100);
            builder.Property(p => p.gender).HasConversion<string>().HasMaxLength(10);
            builder.Property(p => p.dateofbirth).IsRequired();
        }
    }
}
