using TerminoBooking.Domain;

namespace TerminoBooking.Application.Exceptions
{
    // Termin se ne može rezervirati jer vrijeme nije slobodno.
    public class BookingConflictException : Exception
    {
        public BookingConflictException(Availability reason)
            : base(CreateMessage(reason))
        {
            Reason = reason;
        }

        public Availability Reason { get; }

        private static string CreateMessage(Availability reason)
        {
            return reason switch
            {
                Availability.OutsideWorkingHours => "Zaposlenik ne radi u to vrijeme.",
                Availability.OverlapsAppointment => "Zaposlenik već ima termin u to vrijeme.",
                Availability.OverlapsTimeBlock => "Zaposlenik nije dostupan u to vrijeme.",
                _ => "Termin nije moguće rezervirati."
            };
        }
    }
}
