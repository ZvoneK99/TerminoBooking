using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TerminoBooking.Infrastructure.Persistence
{
    // Koristi ga samo alat "dotnet ef" (migracije), kad aplikacija nije pokrenuta.
    // Connection string se čita iz varijable okruženja, a ako je nema,
    // koristi se lokalna razvojna baza iz Dockera (vidi README).
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<TerminoBookingDbContext>
    {
        private const string LocalDevelopmentConnectionString =
            "Host=localhost;Port=5432;Database=terminobooking;Username=postgres;Password=termino_dev";

        public TerminoBookingDbContext CreateDbContext(string[] args)
        {
            var connectionString = Environment.GetEnvironmentVariable("TERMINOBOOKING_CONNECTION_STRING");
            if (string.IsNullOrWhiteSpace(connectionString))
                connectionString = LocalDevelopmentConnectionString;

            var options = new DbContextOptionsBuilder<TerminoBookingDbContext>()
                .UseNpgsql(connectionString)
                .Options;

            return new TerminoBookingDbContext(options);
        }
    }
}
