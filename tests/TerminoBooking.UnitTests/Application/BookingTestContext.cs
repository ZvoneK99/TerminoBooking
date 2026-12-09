using TerminoBooking.Application.Appointments;
using TerminoBooking.Domain;

namespace TerminoBooking.UnitTests.Application
{
    // Pripremljen "studio" za testove: jedan klijent, jedan zaposlenik (pon 8–16)
    // i usluga od 30 minuta. "Sad" je nedjelja 1. 12. 2030. u 9:00.
    public class BookingTestContext
    {
        public static readonly DateTime Monday = new DateTime(2030, 12, 2);

        public FakeClock Clock { get; } = new(new DateTime(2030, 12, 1, 9, 0, 0));
        public FakeUnitOfWork UnitOfWork { get; } = new();
        public FakeAppointmentRepository Appointments { get; } = new();
        public FakeTimeBlockRepository TimeBlocks { get; } = new();
        public FakeStaffMemberRepository StaffMembers { get; } = new();
        public FakeServiceRepository Services { get; } = new();
        public FakeClientRepository Clients { get; } = new();

        public Client Client { get; }
        public StaffMember StaffMember { get; }
        public Service Haircut { get; }

        public BookingTestContext()
        {
            Client = new Client("Ana Kovač", "ana@example.com", null);
            Clients.Items.Add(Client);

            StaffMember = new StaffMember("Ivan Horvat");
            StaffMember.AddWorkingHours(new WorkingHours(DayOfWeek.Monday, new TimeOnly(8, 0), new TimeOnly(16, 0)));
            StaffMembers.Items.Add(StaffMember);

            Haircut = new Service("Šišanje", TimeSpan.FromMinutes(30), 15m);
            Services.Items.Add(Haircut);
        }

        public BookAppointmentHandler CreateBookHandler()
        {
            return new BookAppointmentHandler(Clients, StaffMembers, Services, Appointments, TimeBlocks, UnitOfWork, Clock);
        }

        public CancelAppointmentHandler CreateCancelHandler()
        {
            return new CancelAppointmentHandler(Appointments, UnitOfWork, Clock);
        }

        public GetAvailableSlotsHandler CreateSlotsHandler()
        {
            return new GetAvailableSlotsHandler(StaffMembers, Services, Appointments, TimeBlocks, Clock);
        }

        public BookAppointmentCommand BookCommand(DateTime start)
        {
            return new BookAppointmentCommand(Client.Id, StaffMember.Id, Haircut.Id, start);
        }
    }
}
