
namespace TerminoBooking.Application.Abstractions
{
    // Sprema sve promjene odjednom: ili sve uspije, ili ništa.
    public interface IUnitOfWork
    {
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
