using TerminoBooking.Application.Abstractions;
using TerminoBooking.Domain;

namespace TerminoBooking.UnitTests.Application
{
    // Lažne implementacije sučelja za testove: podatke drže u memoriji umjesto u bazi.
    // Tako testiramo Application sloj bez baze, brzo i bez ikakvih postavki.

    public class FakeClock : IClock
    {
        public FakeClock(DateTime now)
        {
            Now = now;
        }

        public DateTime Now { get; set; }
    }

    public class FakeUnitOfWork : IUnitOfWork
    {
        public int SaveCount { get; private set; }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveCount++;
            return Task.CompletedTask;
        }
    }

    public class FakeAppointmentRepository : IAppointmentRepository
    {
        public List<Appointment> Items { get; } = new();

        public Task<Appointment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(Items.FirstOrDefault(a => a.Id == id));
        }

        public Task<IReadOnlyList<Appointment>> GetForStaffMemberAsync(Guid staffMemberId, DateTime from, DateTime to, CancellationToken cancellationToken = default)
        {
            IReadOnlyList<Appointment> result = Items
                .Where(a => a.StaffMemberId == staffMemberId && a.Start < to && from < a.End)
                .ToList();
            return Task.FromResult(result);
        }

        public Task AddAsync(Appointment appointment, CancellationToken cancellationToken = default)
        {
            Items.Add(appointment);
            return Task.CompletedTask;
        }
    }

    public class FakeTimeBlockRepository : ITimeBlockRepository
    {
        public List<TimeBlock> Items { get; } = new();

        public Task<IReadOnlyList<TimeBlock>> GetForStaffMemberAsync(Guid staffMemberId, DateTime from, DateTime to, CancellationToken cancellationToken = default)
        {
            IReadOnlyList<TimeBlock> result = Items
                .Where(tb => tb.StaffMemberId == staffMemberId && tb.Start < to && from < tb.End)
                .ToList();
            return Task.FromResult(result);
        }
    }

    public class FakeStaffMemberRepository : IStaffMemberRepository
    {
        public List<StaffMember> Items { get; } = new();

        public Task<StaffMember?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(Items.FirstOrDefault(s => s.Id == id));
        }
    }

    public class FakeServiceRepository : IServiceRepository
    {
        public List<Service> Items { get; } = new();

        public Task<Service?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(Items.FirstOrDefault(s => s.Id == id));
        }
    }

    public class FakeClientRepository : IClientRepository
    {
        public List<Client> Items { get; } = new();

        public Task<Client?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(Items.FirstOrDefault(c => c.Id == id));
        }
    }
}
