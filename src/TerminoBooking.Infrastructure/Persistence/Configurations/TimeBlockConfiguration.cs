using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TerminoBooking.Domain;

namespace TerminoBooking.Infrastructure.Persistence.Configurations
{
    public class TimeBlockConfiguration : IEntityTypeConfiguration<TimeBlock>
    {
        public void Configure(EntityTypeBuilder<TimeBlock> builder)
        {
            builder.ToTable("TimeBlocks");
            builder.HasKey(tb => tb.Id);
            builder.Property(tb => tb.Id).ValueGeneratedNever();

            builder.Property(tb => tb.Start).IsRequired();
            builder.Property(tb => tb.End).IsRequired();
            builder.Property(tb => tb.Reason).HasMaxLength(500);

            // Zauzeća nestaju zajedno sa zaposlenikom.
            builder.HasOne<StaffMember>().WithMany().HasForeignKey(tb => tb.StaffMemberId).OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(tb => new { tb.StaffMemberId, tb.Start });
        }
    }
}
