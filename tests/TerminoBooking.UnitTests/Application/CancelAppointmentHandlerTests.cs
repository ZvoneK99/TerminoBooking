using TerminoBooking.Application.Appointments;
using TerminoBooking.Application.Exceptions;
using TerminoBooking.Domain;

namespace TerminoBooking.UnitTests.Application
{
    public class CancelAppointmentHandlerTests
    {
        private static readonly DateTime Monday = BookingTestContext.Monday;

        [Fact]
        public async Task HandleAsync_MoreThan24HoursBefore_CancelsAndSaves()
        {
            // Arrange: "sad" je nedjelja u 9:00, termin je u ponedjeljak u 10:00 (25 sati kasnije).
            var context = new BookingTestContext();
            var id = await context.CreateBookHandler().HandleAsync(context.BookCommand(Monday.AddHours(10)));

            // Act
            await context.CreateCancelHandler().HandleAsync(new CancelAppointmentCommand(id));

            // Assert
            Assert.Equal(AppointmentStatus.Cancelled, context.Appointments.Items.Single().Status);
            Assert.Equal(2, context.UnitOfWork.SaveCount);   // jednom kod rezervacije, jednom kod otkazivanja
        }

        [Fact]
        public async Task HandleAsync_LessThan24HoursBefore_Throws()
        {
            // Arrange: rezerviramo termin u ponedjeljak u 10:00, pa pomaknemo "sad" na 8:00 istog dana.
            var context = new BookingTestContext();
            var id = await context.CreateBookHandler().HandleAsync(context.BookCommand(Monday.AddHours(10)));
            context.Clock.Now = Monday.AddHours(8);   // 2 sata prije termina

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                context.CreateCancelHandler().HandleAsync(new CancelAppointmentCommand(id)));
            Assert.Equal(AppointmentStatus.Confirmed, context.Appointments.Items.Single().Status);
        }

        [Fact]
        public async Task HandleAsync_UnknownAppointment_ThrowsNotFound()
        {
            var context = new BookingTestContext();

            await Assert.ThrowsAsync<NotFoundException>(() =>
                context.CreateCancelHandler().HandleAsync(new CancelAppointmentCommand(Guid.NewGuid())));
        }
    }
}
