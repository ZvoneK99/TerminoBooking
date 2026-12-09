
namespace TerminoBooking.Application.Exceptions
{
    // Traženi podatak ne postoji, npr. termin s tim Id-jem.
    public class NotFoundException : Exception
    {
        public NotFoundException(string entityName, Guid id)
            : base($"{entityName} s Id-jem {id} ne postoji.")
        {
            EntityName = entityName;
            Id = id;
        }

        public string EntityName { get; }
        public Guid Id { get; }
    }
}
