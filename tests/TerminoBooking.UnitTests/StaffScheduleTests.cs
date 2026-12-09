using TerminoBooking.Domain;

namespace TerminoBooking.UnitTests
{
    public class StaffScheduleTests
    {
        // 2. prosinca 2030. je ponedjeljak. "Sad" je dan ranije.
        private static readonly DateTime Monday = new DateTime(2030, 12, 2);
        private static readonly DateTime Now = Monday.AddDays(-1);

        [Fact]
        public void CheckAvailability_FreeTimeWithinWorkingHours_ReturnsAvailable()
        {
            // Arrange
            var staffMember = CreateStaffMemberWorkingMonday8To16();
            var schedule = new StaffSchedule(staffMember, [], []);

            // Act
            var result = schedule.CheckAvailability(Monday.AddHours(10), Monday.AddHours(10).AddMinutes(30));

            // Assert
            Assert.Equal(Availability.Available, result);
        }

        [Fact]
        public void CheckAvailability_OutsideWorkingHours_ReturnsOutsideWorkingHours()
        {
            var staffMember = CreateStaffMemberWorkingMonday8To16();
            var schedule = new StaffSchedule(staffMember, [], []);

            var result = schedule.CheckAvailability(Monday.AddHours(17), Monday.AddHours(17).AddMinutes(30));

            Assert.Equal(Availability.OutsideWorkingHours, result);
        }

        [Fact]
        public void CheckAvailability_OverlappingAppointment_ReturnsOverlapsAppointment()
        {
            // Arrange
            var staffMember = CreateStaffMemberWorkingMonday8To16();
            var existing = CreateAppointment(staffMember.Id, Monday.AddHours(10), minutes: 30);
            var schedule = new StaffSchedule(staffMember, [existing], []);

            // Act
            var result = schedule.CheckAvailability(Monday.AddHours(10).AddMinutes(15), Monday.AddHours(10).AddMinutes(45));

            // Assert
            Assert.Equal(Availability.OverlapsAppointment, result);
        }

        [Fact]
        public void CheckAvailability_RightAfterAppointment_ReturnsAvailable()
        {
            var staffMember = CreateStaffMemberWorkingMonday8To16();
            var existing = CreateAppointment(staffMember.Id, Monday.AddHours(10), minutes: 30);
            var schedule = new StaffSchedule(staffMember, [existing], []);

            var result = schedule.CheckAvailability(Monday.AddHours(10).AddMinutes(30), Monday.AddHours(11));

            Assert.Equal(Availability.Available, result);
        }

        [Fact]
        public void CheckAvailability_CancelledAppointment_DoesNotBlockTime()
        {
            // Arrange
            var staffMember = CreateStaffMemberWorkingMonday8To16();
            var cancelled = CreateAppointment(staffMember.Id, Monday.AddHours(10), minutes: 30);
            cancelled.Cancel(Now);
            var schedule = new StaffSchedule(staffMember, [cancelled], []);

            // Act
            var result = schedule.CheckAvailability(Monday.AddHours(10), Monday.AddHours(10).AddMinutes(30));

            // Assert
            Assert.Equal(Availability.Available, result);
        }

        [Fact]
        public void CheckAvailability_AppointmentOfAnotherStaffMember_DoesNotBlockTime()
        {
            // Arrange
            var staffMember = CreateStaffMemberWorkingMonday8To16();
            var colleaguesAppointment = CreateAppointment(Guid.NewGuid(), Monday.AddHours(10), minutes: 30);
            var schedule = new StaffSchedule(staffMember, [colleaguesAppointment], []);

            // Act
            var result = schedule.CheckAvailability(Monday.AddHours(10), Monday.AddHours(10).AddMinutes(30));

            // Assert
            Assert.Equal(Availability.Available, result);
        }

        [Fact]
        public void CheckAvailability_OverlappingTimeBlock_ReturnsOverlapsTimeBlock()
        {
            // Arrange
            var staffMember = CreateStaffMemberWorkingMonday8To16();
            var lunchBreak = new TimeBlock(staffMember.Id, Monday.AddHours(12), Monday.AddHours(13), "Pauza");
            var schedule = new StaffSchedule(staffMember, [], [lunchBreak]);

            // Act
            var result = schedule.CheckAvailability(Monday.AddHours(12).AddMinutes(30), Monday.AddHours(13));

            // Assert
            Assert.Equal(Availability.OverlapsTimeBlock, result);
        }

        [Fact]
        public void CheckAvailability_WithEndNotAfterStart_Throws()
        {
            var staffMember = CreateStaffMemberWorkingMonday8To16();
            var schedule = new StaffSchedule(staffMember, [], []);

            Assert.Throws<ArgumentException>(() => schedule.CheckAvailability(Monday.AddHours(10), Monday.AddHours(10)));
        }

        private static StaffMember CreateStaffMemberWorkingMonday8To16()
        {
            var staffMember = new StaffMember("Ivan Horvat");
            staffMember.AddWorkingHours(new WorkingHours(DayOfWeek.Monday, new TimeOnly(8, 0), new TimeOnly(16, 0)));
            return staffMember;
        }

        private static Appointment CreateAppointment(Guid staffMemberId, DateTime start, int minutes)
        {
            var service = new Service("Usluga", TimeSpan.FromMinutes(minutes), 10m);
            return new Appointment(Guid.NewGuid(), staffMemberId, service, start, Now);
        }
    }
}
