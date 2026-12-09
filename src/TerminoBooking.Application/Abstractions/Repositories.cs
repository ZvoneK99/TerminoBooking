using TerminoBooking.Domain;

namespace TerminoBooking.Application.Abstractions
{
    // Sučelja za dohvat i spremanje podataka. Application sloj ne zna gdje su podaci
    // (PostgreSQL, memorija u testovima...), nego samo što može tražiti.
    // Prave implementacije dolaze u Infrastructure sloju.

    public interface IAppointmentRepository
    {
        Task<Appointment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        // Svi termini zaposlenika koji zahvaćaju vrijeme od "from" do "to".
        Task<IReadOnlyList<Appointment>> GetForStaffMemberAsync(Guid staffMemberId, DateTime from, DateTime to, CancellationToken cancellationToken = default);

        Task AddAsync(Appointment appointment, CancellationToken cancellationToken = default);
    }

    public interface ITimeBlockRepository
    {
        // Sva zauzeća zaposlenika koja zahvaćaju vrijeme od "from" do "to".
        Task<IReadOnlyList<TimeBlock>> GetForStaffMemberAsync(Guid staffMemberId, DateTime from, DateTime to, CancellationToken cancellationToken = default);
    }

    public interface IStaffMemberRepository
    {
        Task<StaffMember?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    }

    public interface IServiceRepository
    {
        Task<Service?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    }

    public interface IClientRepository
    {
        Task<Client?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
