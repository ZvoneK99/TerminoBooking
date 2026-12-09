using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TerminoBooking.Domain;

namespace TerminoBooking.Infrastructure.Persistence.Configurations
{
    public class StaffMemberConfiguration : IEntityTypeConfiguration<StaffMember>
    {
        public void Configure(EntityTypeBuilder<StaffMember> builder)
        {
            builder.ToTable("StaffMembers");
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Id).ValueGeneratedNever();

            builder.Property(s => s.Name).HasMaxLength(200).IsRequired();

            // Radno vrijeme nema vlastiti Id: pripada zaposleniku ("owned"),
            // pa se uvijek učitava i sprema zajedno s njim, u zasebnu tablicu.
            builder.OwnsMany(s => s.WorkingHours, wh =>
            {
                wh.ToTable("StaffWorkingHours");
                wh.WithOwner().HasForeignKey("StaffMemberId");

                // Ključ je (zaposlenik, dan): baza i sama brani dva radna vremena za isti dan.
                wh.HasKey("StaffMemberId", nameof(WorkingHours.Day));

                wh.Property(w => w.Day).ValueGeneratedNever();
                wh.Property(w => w.Start).IsRequired();
                wh.Property(w => w.End).IsRequired();
            });

            // Lista je izvana samo za čitanje, pa EF puni privatno polje _workingHours.
            builder.Navigation(s => s.WorkingHours).UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
