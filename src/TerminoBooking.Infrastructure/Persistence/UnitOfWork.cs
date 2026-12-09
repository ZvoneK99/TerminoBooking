using TerminoBooking.Application.Abstractions;

namespace TerminoBooking.Infrastructure.Persistence
{
    // DbContext već pamti sve promjene, pa "spremi sve odjednom" znači samo SaveChangesAsync.
    // Repozitoriji i UnitOfWork dijele isti DbContext unutar jednog zahtjeva (Scoped).
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TerminoBookingDbContext _dbContext;

        public UnitOfWork(TerminoBookingDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
