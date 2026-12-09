using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TerminoBooking.Domain;

namespace TerminoBooking.Infrastructure.Persistence.Configurations
{
    public class ServiceConfiguration : IEntityTypeConfiguration<Service>
    {
        public void Configure(EntityTypeBuilder<Service> builder)
        {
            builder.ToTable("Services");
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Id).ValueGeneratedNever();

            builder.Property(s => s.Name).HasMaxLength(200).IsRequired();

            // TimeSpan se u PostgreSQL-u sprema kao "interval".
            builder.Property(s => s.Duration).IsRequired();

            // Novac: 10 znamenki, od toga 2 iza decimalne točke.
            builder.Property(s => s.Price).HasPrecision(10, 2);
        }
    }
}
