using TerminoBooking.Application.Abstractions;

namespace TerminoBooking.Infrastructure.Time
{
    // Pravi sat za aplikaciju. U testovima ga zamjenjuje FakeClock.
    public class SystemClock : IClock
    {
        public DateTime Now => DateTime.Now;
    }
}
