using TerminoBooking.Application.Appointments;
using TerminoBooking.Application.Exceptions;
using TerminoBooking.Domain;

namespace TerminoBooking.UnitTests.Application
{
    public class GetAvailableSlotsHandlerTests
    {
        private static readonly DateTime Monday = BookingTestContext.Monday;
        private static readonly DateOnly MondayDate = DateOnly.FromDateTime(Monday);

        [Fact]
        public async Task HandleAsync_EmptyDay_ReturnsSlotsEvery15MinutesWithinWorkingHours()
        {
            // Arrange: radi 8–16, usluga traje 30 minuta.
            var context = new BookingTestContext();

            // Act
            var slots = await context.CreateSlotsHandler().HandleAsync(Query(context, MondayDate));

            // Assert: od 8:00 do 15:30, svakih 15 minuta = 31 termin.
            Assert.Equal(31, slots.Count);
            Assert.Equal(new AvailableSlot(Monday.AddHours(8), Monday.AddHours(8).AddMinutes(30)), slots.First());
            Assert.Equal(new AvailableSlot(Monday.AddHours(15).AddMinutes(30), Monday.AddHours(16)), slots.Last());
        }

        [Fact]
        public async Task HandleAsync_SkipsTimesTakenByAppointment()
        {
            // Arrange: termin 10:00–10:30.
            var context = new BookingTestContext();
            await context.CreateBookHandler().HandleAsync(context.BookCommand(Monday.AddHours(10)));

            // Act
            var starts = (await context.CreateSlotsHandler().HandleAsync(Query(context, MondayDate)))
                .Select(s => s.Start)
                .ToList();

            // Assert: 9:45 bi završio u 10:15, a 10:15 počinje usred termina.
            Assert.Contains(Monday.AddHours(9).AddMinutes(30), starts);
            Assert.DoesNotContain(Monday.AddHours(9).AddMinutes(45), starts);
            Assert.DoesNotContain(Monday.AddHours(10), starts);
            Assert.DoesNotContain(Monday.AddHours(10).AddMinutes(15), starts);
            Assert.Contains(Monday.AddHours(10).AddMinutes(30), starts);
        }

        [Fact]
        public async Task HandleAsync_SkipsTimesDuringTimeBlock()
        {
            // Arrange: pauza 12:00–13:00.
            var context = new BookingTestContext();
            context.TimeBlocks.Items.Add(new TimeBlock(context.StaffMember.Id, Monday.AddHours(12), Monday.AddHours(13), "Pauza"));

            // Act
            var starts = (await context.CreateSlotsHandler().HandleAsync(Query(context, MondayDate)))
                .Select(s => s.Start)
                .ToList();

            // Assert
            Assert.Contains(Monday.AddHours(11).AddMinutes(30), starts);
            Assert.DoesNotContain(Monday.AddHours(11).AddMinutes(45), starts);
            Assert.DoesNotContain(Monday.AddHours(12).AddMinutes(30), starts);
            Assert.Contains(Monday.AddHours(13), starts);
        }

        [Fact]
        public async Task HandleAsync_SkipsTimesAlreadyInThePast()
        {
            // Arrange: "sad" je ponedjeljak u 14:10.
            var context = new BookingTestContext();
            context.Clock.Now = Monday.AddHours(14).AddMinutes(10);

            // Act
            var slots = await context.CreateSlotsHandler().HandleAsync(Query(context, MondayDate));

            // Assert: prvi slobodan je 14:15, zadnji 15:30.
            Assert.Equal(Monday.AddHours(14).AddMinutes(15), slots.First().Start);
            Assert.Equal(6, slots.Count);
        }

        [Fact]
        public async Task HandleAsync_OnDayOff_ReturnsNoSlots()
        {
            var context = new BookingTestContext();
            var tuesday = MondayDate.AddDays(1);

            var slots = await context.CreateSlotsHandler().HandleAsync(Query(context, tuesday));

            Assert.Empty(slots);
        }

        [Fact]
        public async Task HandleAsync_UnknownStaffMember_ThrowsNotFound()
        {
            var context = new BookingTestContext();
            var query = new GetAvailableSlotsQuery(Guid.NewGuid(), context.Haircut.Id, MondayDate);

            await Assert.ThrowsAsync<NotFoundException>(() => context.CreateSlotsHandler().HandleAsync(query));
        }

        private static GetAvailableSlotsQuery Query(BookingTestContext context, DateOnly date)
        {
            return new GetAvailableSlotsQuery(context.StaffMember.Id, context.Haircut.Id, date);
        }
    }
}
