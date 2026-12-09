using Microsoft.EntityFrameworkCore;
using TerminoBooking.Application.Abstractions;
using TerminoBooking.Domain;

namespace TerminoBooking.Infrastructure.Persistence.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly TerminoBookingDbContext _dbContext;

        public AppointmentRepository(TerminoBookingDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Appointment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Appointments.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
        }

        public async Task<IReadOnlyList<Appointment>> GetForStaffMemberAsync(Guid staffMemberId, DateTime from, DateTime to, CancellationToken cancellationToken = default)
        {
            // Ista formula preklapanja kao u domeni: termin zahvaća razdoblje
            // ako počinje prije njegova kraja i završava nakon njegova početka.
            return await _dbContext.Appointments
                .Where(a => a.StaffMemberId == staffMemberId && a.Start < to && from < a.End)
                .OrderBy(a => a.Start)
                .ToListAsync(cancellationToken);
        }

        public async Task AddAsync(Appointment appointment, CancellationToken cancellationToken = default)
        {
            await _dbContext.Appointments.AddAsync(appointment, cancellationToken);
        }
    }
}
