using TerminoBooking.Application.Abstractions;
using TerminoBooking.Application.Exceptions;

namespace TerminoBooking.Application.Appointments
{
    public record CancelAppointmentCommand(Guid AppointmentId);

    // Otkazivanje termina. Pravila (24 sata, samo potvrđen termin) su u domeni.
    public class CancelAppointmentHandler
    {
        private readonly IAppointmentRepository _appointments;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IClock _clock;

        public CancelAppointmentHandler(IAppointmentRepository appointments, IUnitOfWork unitOfWork, IClock clock)
        {
            _appointments = appointments;
            _unitOfWork = unitOfWork;
            _clock = clock;
        }

        public async Task HandleAsync(CancelAppointmentCommand command, CancellationToken cancellationToken = default)
        {
            var appointment = await _appointments.GetByIdAsync(command.AppointmentId, cancellationToken)
                ?? throw new NotFoundException("Termin", command.AppointmentId);

            appointment.Cancel(_clock.Now);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
