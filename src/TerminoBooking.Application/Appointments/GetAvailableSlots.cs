using TerminoBooking.Application.Abstractions;
using TerminoBooking.Application.Exceptions;
using TerminoBooking.Domain;

namespace TerminoBooking.Application.Appointments
{
    public record GetAvailableSlotsQuery(Guid StaffMemberId, Guid ServiceId, DateOnly Date);

    public record AvailableSlot(DateTime Start, DateTime End);

    // Svi slobodni termini zaposlenika za jednu uslugu na jedan dan.
    // Termini se nude svakih 15 minuta unutar radnog vremena.
    public class GetAvailableSlotsHandler
    {
        public static readonly TimeSpan SlotInterval = TimeSpan.FromMinutes(15);

        private readonly IStaffMemberRepository _staffMembers;
        private readonly IServiceRepository _services;
        private readonly IAppointmentRepository _appointments;
        private readonly ITimeBlockRepository _timeBlocks;
        private readonly IClock _clock;

        public GetAvailableSlotsHandler(
            IStaffMemberRepository staffMembers,
            IServiceRepository services,
            IAppointmentRepository appointments,
            ITimeBlockRepository timeBlocks,
            IClock clock)
        {
            _staffMembers = staffMembers;
            _services = services;
            _appointments = appointments;
            _timeBlocks = timeBlocks;
            _clock = clock;
        }

        public async Task<IReadOnlyList<AvailableSlot>> HandleAsync(GetAvailableSlotsQuery query, CancellationToken cancellationToken = default)
        {
            var staffMember = await _staffMembers.GetByIdAsync(query.StaffMemberId, cancellationToken)
                ?? throw new NotFoundException("Zaposlenik", query.StaffMemberId);

            var service = await _services.GetByIdAsync(query.ServiceId, cancellationToken)
                ?? throw new NotFoundException("Usluga", query.ServiceId);

            var workingHours = staffMember.WorkingHours.FirstOrDefault(wh => wh.Day == query.Date.DayOfWeek);
            if (workingHours is null)
                return [];

            var dayStart = query.Date.ToDateTime(workingHours.Start);
            var dayEnd = query.Date.ToDateTime(workingHours.End);

            var appointments = await _appointments.GetForStaffMemberAsync(staffMember.Id, dayStart, dayEnd, cancellationToken);
            var timeBlocks = await _timeBlocks.GetForStaffMemberAsync(staffMember.Id, dayStart, dayEnd, cancellationToken);
            var schedule = new StaffSchedule(staffMember, appointments, timeBlocks);

            var now = _clock.Now;
            var slots = new List<AvailableSlot>();

            for (var start = dayStart; start + service.Duration <= dayEnd; start += SlotInterval)
            {
                if (start < now)
                    continue;

                var end = start + service.Duration;
                if (schedule.CheckAvailability(start, end) == Availability.Available)
                    slots.Add(new AvailableSlot(start, end));
            }

            return slots;
        }
    }
}
