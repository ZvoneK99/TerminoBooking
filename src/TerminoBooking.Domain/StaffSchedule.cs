
namespace TerminoBooking.Domain
{
    // Raspored jednog zaposlenika: radno vrijeme, postojeći termini i zauzeća.
    // Na jednom mjestu odlučuje je li zaposlenik slobodan u nekom vremenu,
    // pa ga koriste i rezervacija i traženje slobodnih termina.
    public class StaffSchedule
    {
        private readonly StaffMember _staffMember;
        private readonly IReadOnlyList<Appointment> _appointments;
        private readonly IReadOnlyList<TimeBlock> _timeBlocks;

        public StaffSchedule(StaffMember staffMember, IEnumerable<Appointment> appointments, IEnumerable<TimeBlock> timeBlocks)
        {
            ArgumentNullException.ThrowIfNull(staffMember);
            ArgumentNullException.ThrowIfNull(appointments);
            ArgumentNullException.ThrowIfNull(timeBlocks);

            _staffMember = staffMember;
            _appointments = appointments.Where(a => a.StaffMemberId == staffMember.Id).ToList();
            _timeBlocks = timeBlocks.Where(tb => tb.StaffMemberId == staffMember.Id).ToList();
        }

        public Availability CheckAvailability(DateTime start, DateTime end)
        {
            if (start >= end)
                throw new ArgumentException("Početak mora biti prije kraja.", nameof(start));

            if (!_staffMember.IsWorkingAt(start, end))
                return Availability.OutsideWorkingHours;

            if (_appointments.Any(a => a.OverlapsWith(start, end)))
                return Availability.OverlapsAppointment;

            if (_timeBlocks.Any(tb => tb.OverlapsWith(start, end)))
                return Availability.OverlapsTimeBlock;

            return Availability.Available;
        }
    }
}
