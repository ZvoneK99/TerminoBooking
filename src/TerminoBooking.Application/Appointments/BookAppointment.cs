using TerminoBooking.Application.Abstractions;
using TerminoBooking.Application.Exceptions;
using TerminoBooking.Domain;

namespace TerminoBooking.Application.Appointments
{
    // Podaci koje klijent šalje kad rezervira termin.
    public record BookAppointmentCommand(Guid ClientId, Guid StaffMemberId, Guid ServiceId, DateTime Start);

    // Rezervacija termina: spaja sva pravila iz domene u jedan korak.
    public class BookAppointmentHandler
    {
        private readonly IClientRepository _clients;
        private readonly IStaffMemberRepository _staffMembers;
        private readonly IServiceRepository _services;
        private readonly IAppointmentRepository _appointments;
        private readonly ITimeBlockRepository _timeBlocks;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IClock _clock;

        public BookAppointmentHandler(
            IClientRepository clients,
            IStaffMemberRepository staffMembers,
            IServiceRepository services,
            IAppointmentRepository appointments,
            ITimeBlockRepository timeBlocks,
            IUnitOfWork unitOfWork,
            IClock clock)
        {
            _clients = clients;
            _staffMembers = staffMembers;
            _services = services;
            _appointments = appointments;
            _timeBlocks = timeBlocks;
            _unitOfWork = unitOfWork;
            _clock = clock;
        }

        public async Task<Guid> HandleAsync(BookAppointmentCommand command, CancellationToken cancellationToken = default)
        {
            // 1. Postoje li klijent, zaposlenik i usluga?
            var client = await _clients.GetByIdAsync(command.ClientId, cancellationToken)
                ?? throw new NotFoundException("Klijent", command.ClientId);

            var staffMember = await _staffMembers.GetByIdAsync(command.StaffMemberId, cancellationToken)
                ?? throw new NotFoundException("Zaposlenik", command.StaffMemberId);

            var service = await _services.GetByIdAsync(command.ServiceId, cancellationToken)
                ?? throw new NotFoundException("Usluga", command.ServiceId);

            // 2. Napravi termin. Konstruktor sam odbije termin u prošlosti i izračuna kraj.
            var appointment = new Appointment(client.Id, staffMember.Id, service, command.Start, _clock.Now);

            // 3. Je li zaposlenik slobodan u to vrijeme?
            var existingAppointments = await _appointments.GetForStaffMemberAsync(staffMember.Id, appointment.Start, appointment.End, cancellationToken);
            var timeBlocks = await _timeBlocks.GetForStaffMemberAsync(staffMember.Id, appointment.Start, appointment.End, cancellationToken);
            var schedule = new StaffSchedule(staffMember, existingAppointments, timeBlocks);

            var availability = schedule.CheckAvailability(appointment.Start, appointment.End);
            if (availability != Availability.Available)
                throw new BookingConflictException(availability);

            // 4. Spremi.
            await _appointments.AddAsync(appointment, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return appointment.Id;
        }
    }
}
