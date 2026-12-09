using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TerminoBooking.Domain;

namespace TerminoBooking.Infrastructure.Persistence.Configurations
{
    public class ClientConfiguration : IEntityTypeConfiguration<Client>
    {
        public void Configure(EntityTypeBuilder<Client> builder)
        {
            builder.ToTable("Clients");
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id).ValueGeneratedNever();

            builder.Property(c => c.Name).HasMaxLength(200).IsRequired();
            builder.Property(c => c.Email).HasMaxLength(320).IsRequired();
            builder.Property(c => c.Telephone).HasMaxLength(50);

            builder.HasIndex(c => c.Email);
        }
    }
}
