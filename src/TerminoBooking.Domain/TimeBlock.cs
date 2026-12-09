
namespace TerminoBooking.Domain
{
    // Vrijeme kad zaposlenik nije slobodan za termine: pauza, godišnji, bolovanje
    // ili zauzeće preuzeto iz vanjskog kalendara.
    public class TimeBlock
    {
        public Guid Id { get; private set; }
        public Guid StaffMemberId { get; private set; }
        public DateTime Start { get; private set; }
        public DateTime End { get; private set; }
        public string? Reason { get; private set; }

        public TimeBlock(Guid staffMemberId, DateTime start, DateTime end, string? reason)
        {
            if (staffMemberId == Guid.Empty)
                throw new ArgumentException("Zaposlenik je obavezan.", nameof(staffMemberId));

            if (start >= end)
                throw new ArgumentException("Početak zauzeća mora biti prije kraja.", nameof(start));

            Id = Guid.NewGuid();
            StaffMemberId = staffMemberId;
            Start = start;
            End = end;
            Reason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
        }

        public bool OverlapsWith(DateTime start, DateTime end)
        {
            return Start < end && start < End;
        }
    }
}
