
namespace TerminoBooking.Domain
{
    public record WorkingHours
    {
        public DayOfWeek Day { get; private set; }
        public TimeOnly Start { get; private set; }
        public TimeOnly End { get; private set; }

        public WorkingHours(DayOfWeek day, TimeOnly start, TimeOnly end)
        {
            if (start >= end)
                throw new ArgumentException("Početak radnog vremena mora biti prije kraja.", nameof(start));

            Day = day;
            Start = start;
            End = end;
        }

        public bool Covers(DateTime start, DateTime end)
        {
            if (start.DayOfWeek != Day)
                return false;

            // Termin koji prelazi u sljedeći dan nikad nije unutar jednog radnog dana.
            if (start.Date != end.Date)
                return false;

            var startTime = TimeOnly.FromDateTime(start);
            var endTime = TimeOnly.FromDateTime(end);

            return startTime >= Start && endTime <= End;
        }
    }
}
