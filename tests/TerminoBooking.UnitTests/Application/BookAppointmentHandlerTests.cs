using TerminoBooking.Application.Appointments;
using TerminoBooking.Application.Exceptions;
using TerminoBooking.Domain;

namespace TerminoBooking.UnitTests.Application
{
    public class BookAppointmentHandlerTests
    {
        private static readonly DateTime Monday = BookingTestContext.Monday;

        [Fact]
        public async Task HandleAsync_WhenTimeIsFree_SavesConfirmedAppointment()
        {
            // Arrange
            var context = new BookingTestContext();
            var handler = context.CreateBookHandler();

            // Act
            var id = await handler.HandleAsync(context.BookCommand(Monday.AddHours(10)));

            // Assert
            var saved = Assert.Single(context.Appointments.Items);
            Assert.Equal(id, saved.Id);
            Assert.Equal(context.Client.Id, saved.ClientId);
            Assert.Equal(context.StaffMember.Id, saved.StaffMemberId);
            Assert.Equal(context.Haircut.Id, saved.ServiceId);
            Assert.Equal(Monday.AddHours(10), saved.Start);
            Assert.Equal(Monday.AddHours(10).AddMinutes(30), saved.End);
            Assert.Equal(AppointmentStatus.Confirmed, saved.Status);
            Assert.Equal(1, context.UnitOfWork.SaveCount);
        }

        [Fact]
        public async Task HandleAsync_WhenTimeIsTaken_ThrowsAndSavesNothing()
        {
            // Arrange
            var context = new BookingTestContext();
            var handler = context.CreateBookHandler();
            await handler.HandleAsync(context.BookCommand(Monday.AddHours(10)));

            // Act & Assert
            var exception = await Assert.ThrowsAsync<BookingConflictException>(() =>
                handler.HandleAsync(context.BookCommand(Monday.AddHours(10).AddMinutes(15))));

            Assert.Equal(Availability.OverlapsAppointment, exception.Reason);
            Assert.Single(context.Appointments.Items);
            Assert.Equal(1, context.UnitOfWork.SaveCount);
        }

        [Fact]
        public async Task HandleAsync_RightAfterAnotherAppointment_Succeeds()
        {
            // Arrange
            var context = new BookingTestContext();
            var handler = context.CreateBookHandler();
            await handler.HandleAsync(context.BookCommand(Monday.AddHours(10)));

            // Act
            await handler.HandleAsync(context.BookCommand(Monday.AddHours(10).AddMinutes(30)));

            // Assert
            Assert.Equal(2, context.Appointments.Items.Count);
        }

        [Fact]
        public async Task HandleAsync_AfterCancellation_SameTimeCanBeBookedAgain()
        {
            // Arrange
            var context = new BookingTestContext();
            var bookHandler = context.CreateBookHandler();
            var firstId = await bookHandler.HandleAsync(context.BookCommand(Monday.AddHours(10)));
            await context.CreateCancelHandler().HandleAsync(new CancelAppointmentCommand(firstId));

            // Act
            await bookHandler.HandleAsync(context.BookCommand(Monday.AddHours(10)));

            // Assert
            Assert.Equal(2, context.Appointments.Items.Count);
        }

        [Fact]
        public async Task HandleAsync_OutsideWorkingHours_Throws()
        {
            var context = new BookingTestContext();
            var handler = context.CreateBookHandler();

            var exception = await Assert.ThrowsAsync<BookingConflictException>(() =>
                handler.HandleAsync(context.BookCommand(Monday.AddHours(15).AddMinutes(45))));   // 15:45–16:15

            Assert.Equal(Availability.OutsideWorkingHours, exception.Reason);
            Assert.Empty(context.Appointments.Items);
        }

        [Fact]
        public async Task HandleAsync_DuringTimeBlock_Throws()
        {
            // Arrange
            var context = new BookingTestContext();
            context.TimeBlocks.Items.Add(new TimeBlock(context.StaffMember.Id, Monday.AddHours(12), Monday.AddHours(13), "Pauza"));
            var handler = context.CreateBookHandler();

            // Act & Assert
            var exception = await Assert.ThrowsAsync<BookingConflictException>(() =>
                handler.HandleAsync(context.BookCommand(Monday.AddHours(12).AddMinutes(30))));

            Assert.Equal(Availability.OverlapsTimeBlock, exception.Reason);
        }

        [Fact]
        public async Task HandleAsync_InThePast_Throws()
        {
            // Arrange: "sad" je ponedjeljak u 11:00, a termin bi bio u 10:00.
            var context = new BookingTestContext();
            context.Clock.Now = Monday.AddHours(11);
            var handler = context.CreateBookHandler();

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                handler.HandleAsync(context.BookCommand(Monday.AddHours(10))));
            Assert.Empty(context.Appointments.Items);
        }

        [Fact]
        public async Task HandleAsync_UnknownClient_ThrowsNotFound()
        {
            var context = new BookingTestContext();
            var command = context.BookCommand(Monday.AddHours(10)) with { ClientId = Guid.NewGuid() };

            await Assert.ThrowsAsync<NotFoundException>(() => context.CreateBookHandler().HandleAsync(command));
        }

        [Fact]
        public async Task HandleAsync_UnknownStaffMember_ThrowsNotFound()
        {
            var context = new BookingTestContext();
            var command = context.BookCommand(Monday.AddHours(10)) with { StaffMemberId = Guid.NewGuid() };

            await Assert.ThrowsAsync<NotFoundException>(() => context.CreateBookHandler().HandleAsync(command));
        }

        [Fact]
        public async Task HandleAsync_UnknownService_ThrowsNotFound()
        {
            var context = new BookingTestContext();
            var command = context.BookCommand(Monday.AddHours(10)) with { ServiceId = Guid.NewGuid() };

            await Assert.ThrowsAsync<NotFoundException>(() => context.CreateBookHandler().HandleAsync(command));
        }
    }
}
