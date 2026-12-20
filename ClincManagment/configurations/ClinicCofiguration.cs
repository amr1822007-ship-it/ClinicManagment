using ClincManagment.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClincManagment.configurations
{
    public class ClinicCofiguration : IEntityTypeConfiguration<clinic>
    {
        public void Configure(EntityTypeBuilder<clinic> builder)
        {
            builder.HasKey(c => c.id);
            builder.Property(c => c.name).IsRequired().HasMaxLength(100);
            builder.HasIndex(c => c.name).IsUnique();
            builder.Property(c => c.speciality).IsRequired().HasMaxLength(100);
            builder.Property(c => c.location).IsRequired().HasMaxLength(200);
            builder.Property(c => c.phone).IsRequired().HasMaxLength(20);
        }
    }
}
