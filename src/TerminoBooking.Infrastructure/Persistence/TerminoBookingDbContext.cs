using Microsoft.EntityFrameworkCore;
using TerminoBooking.Domain;

namespace TerminoBooking.Infrastructure.Persistence
{
    // Veza s bazom. Svaki DbSet je jedna tablica, a pravila mapiranja
    // (imena stupaca, duljine, indeksi...) su u mapi Configurations.
    public class TerminoBookingDbContext : DbContext
    {
        public TerminoBookingDbContext(DbContextOptions<TerminoBookingDbContext> options)
            : base(options)
        {
        }

        public DbSet<Client> Clients => Set<Client>();
        public DbSet<StaffMember> StaffMembers => Set<StaffMember>();
        public DbSet<Service> Services => Set<Service>();
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<TimeBlock> TimeBlocks => Set<TimeBlock>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Učita sve klase iz ovog projekta koje implementiraju IEntityTypeConfiguration.
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(TerminoBookingDbContext).Assembly);
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            // Zasad radimo s lokalnim vremenom salona (vidi "Known limitations" u README-u),
            // pa vrijeme spremamo bez vremenske zone.
            configurationBuilder.Properties<DateTime>().HaveColumnType("timestamp without time zone");
        }
    }
}
