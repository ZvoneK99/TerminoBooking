namespace TerminoBooking.Domain
{
    public class Appointment
    {
        public Guid Id { get; private set; }
        public Guid ClientId { get; private set; }
        public Guid StaffMemberId { get; private set; }
        public Guid ServiceId { get; private set; }
        public DateTime Start { get; private set; }
        public DateTime End { get; private set; }
        public AppointmentStatus Status { get; private set; }

        // Samo za EF Core: kad čita termin iz baze, vrijednosti postavlja sam,
        // bez provjera iz javnog konstruktora (npr. "početak ne može biti u prošlosti").
        private Appointment() { }

        public Appointment(Guid clientId, Guid staffMemberId, Service service, DateTime start, DateTime now)
        {
            ArgumentNullException.ThrowIfNull(service);

            if (clientId == Guid.Empty)
                throw new ArgumentException("Klijent je obavezan.", nameof(clientId));

            if (staffMemberId == Guid.Empty)
                throw new ArgumentException("Zaposlenik je obavezan.", nameof(staffMemberId));

            if (start < now)
            {
                throw new ArgumentException("Početak termina ne može biti u prošlosti!", nameof(start));
            }

            Id = Guid.NewGuid();
            ClientId = clientId;
            StaffMemberId = staffMemberId;
            ServiceId = service.Id;
            Start = start;
            End = start + service.Duration;
            Status = AppointmentStatus.Confirmed;
        }
        public bool OverlapsWith(Appointment other)
        {
            if (Status == AppointmentStatus.Cancelled || other.Status == AppointmentStatus.Cancelled)
            {
                return false;
            }

            return Start < other.End && other.Start < End;
        }

        // Zauzima li ovaj termin dio vremena od start do end? Otkazani termin ne zauzima ništa.
        public bool OverlapsWith(DateTime start, DateTime end)
        {
            if (Status == AppointmentStatus.Cancelled)
                return false;

            return Start < end && start < End;
        }

        public void Cancel(DateTime now)
        {
            if (Status != AppointmentStatus.Confirmed)
                throw new InvalidOperationException("Može se otkazati samo potvrđen termin!");

            if (now > Start.AddHours(-24))
            {
                throw new InvalidOperationException("Termin se može otkazati najkasnije 24 sata prije početka!");
            }

            Status = AppointmentStatus.Cancelled;
        }

        public void Complete(DateTime now)
        {
            EnsureConfirmedAndStarted(now);
            Status = AppointmentStatus.Completed;
        }

        public void MarkAsNoShow(DateTime now)
        {
            EnsureConfirmedAndStarted(now);
            Status = AppointmentStatus.NoShow;
        }

        // Odrađen ili propušten može biti samo potvrđen termin koji je već počeo.
        private void EnsureConfirmedAndStarted(DateTime now)
        {
            if (Status != AppointmentStatus.Confirmed)
                throw new InvalidOperationException("Ova promjena je moguća samo za potvrđen termin.");

            if (now < Start)
                throw new InvalidOperationException("Termin još nije počeo.");
        }
    }
}