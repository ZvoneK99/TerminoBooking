using Microsoft.EntityFrameworkCore;
using TerminoBooking.Application.Abstractions;
using TerminoBooking.Domain;

namespace TerminoBooking.Infrastructure.Persistence.Repositories
{
    // Repozitoriji koji zasad samo dohvaćaju jedan zapis po Id-ju.

    public class StaffMemberRepository : IStaffMemberRepository
    {
        private readonly TerminoBookingDbContext _dbContext;

        public StaffMemberRepository(TerminoBookingDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<StaffMember?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            // Radno vrijeme je "owned", pa dolazi automatski zajedno sa zaposlenikom.
            return await _dbContext.StaffMembers.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        }
    }

    public class ServiceRepository : IServiceRepository
    {
        private readonly TerminoBookingDbContext _dbContext;

        public ServiceRepository(TerminoBookingDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Service?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Services.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        }
    }

    public class ClientRepository : IClientRepository
    {
        private readonly TerminoBookingDbContext _dbContext;

        public ClientRepository(TerminoBookingDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Client?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Clients.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        }
    }
}
