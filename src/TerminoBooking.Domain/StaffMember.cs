
namespace TerminoBooking.Domain
{
    public class StaffMember
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }

        private readonly List<WorkingHours> _workingHours = new();
        public IReadOnlyList<WorkingHours> WorkingHours => _workingHours;

        public StaffMember(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Ime zaposlenika je obavezno.", nameof(name));

            Id = Guid.NewGuid();
            Name = name;
        }

        public void AddWorkingHours(WorkingHours workingHours)
        {
            if (_workingHours.Any(wh => wh.Day == workingHours.Day))
                throw new InvalidOperationException("Radno vrijeme za taj dan je već postavljeno.");

            _workingHours.Add(workingHours);
        }

        public bool IsWorkingAt(DateTime start, DateTime end)
        {
            return _workingHours.Any(wh => wh.Covers(start, end));
        }
    }
}
