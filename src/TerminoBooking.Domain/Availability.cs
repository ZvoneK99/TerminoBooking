
namespace TerminoBooking.Domain
{
    public enum Availability
    {
        Available,
        OutsideWorkingHours,
        OverlapsAppointment,
        OverlapsTimeBlock
    }
}
