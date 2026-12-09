using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TerminoBooking.Domain;

namespace TerminoBooking.Infrastructure.Persistence.Configurations
{
    public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            builder.ToTable("Appointments");
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Id).ValueGeneratedNever();

            builder.Property(a => a.Start).IsRequired();
            builder.Property(a => a.End).IsRequired();

            // Status spremamo kao tekst ("Confirmed", "Cancelled"...), da se u bazi lako čita.
            builder.Property(a => a.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            // Strani ključevi: termin ne može pokazivati na nepostojećeg klijenta,
            // zaposlenika ili uslugu. Restrict znači da se oni ne mogu obrisati dok imaju termine.
            builder.HasOne<Client>().WithMany().HasForeignKey(a => a.ClientId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<StaffMember>().WithMany().HasForeignKey(a => a.StaffMemberId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Service>().WithMany().HasForeignKey(a => a.ServiceId).OnDelete(DeleteBehavior.Restrict);

            // Najčešći upit: "termini ovog zaposlenika u ovom razdoblju".
            builder.HasIndex(a => new { a.StaffMemberId, a.Start });
        }
    }
}
