using Microsoft.EntityFrameworkCore;
using TerminoBooking.Application.Abstractions;
using TerminoBooking.Domain;

namespace TerminoBooking.Infrastructure.Persistence.Repositories
{
    public class TimeBlockRepository : ITimeBlockRepository
    {
        private readonly TerminoBookingDbContext _dbContext;

        public TimeBlockRepository(TerminoBookingDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyList<TimeBlock>> GetForStaffMemberAsync(Guid staffMemberId, DateTime from, DateTime to, CancellationToken cancellationToken = default)
        {
            // Zauzeća se ovdje samo čitaju, pa ih EF ne mora pratiti (brže je).
            return await _dbContext.TimeBlocks
                .AsNoTracking()
                .Where(tb => tb.StaffMemberId == staffMemberId && tb.Start < to && from < tb.End)
                .OrderBy(tb => tb.Start)
                .ToListAsync(cancellationToken);
        }
    }
}
