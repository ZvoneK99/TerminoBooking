
namespace TerminoBooking.Application.Abstractions
{
    // "Koliko je sad sati". U aplikaciji vraća pravo vrijeme, a u testovima izmišljeno.
    public interface IClock
    {
        DateTime Now { get; }
    }
}
