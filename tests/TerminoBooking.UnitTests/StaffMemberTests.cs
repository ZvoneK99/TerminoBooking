using TerminoBooking.Domain;

namespace TerminoBooking.UnitTests
{
    public class StaffMemberTests
    {
        [Fact]
        public void Constructor_WithValidName_CreatesStaffMember()
        {
            // Arrange
            var name = "Ivan Horvat";

            // Act
            var staffMember = new StaffMember(name);

            // Assert
            Assert.Equal(name, staffMember.Name);
            Assert.NotEqual(Guid.Empty, staffMember.Id);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void Constructor_WithInvalidName_Throws(string? name)
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() => new StaffMember(name!));
        }

        [Fact]
        public void AddWorkingHours_NewDay_AddsToList()
        {
            // Arrange
            var staffMember = new StaffMember("Ivan Horvat");
            var monday = new WorkingHours(DayOfWeek.Monday, new TimeOnly(8, 0), new TimeOnly(16, 0));

            // Act
            staffMember.AddWorkingHours(monday);

            // Assert
            Assert.Single(staffMember.WorkingHours);
            Assert.Contains(monday, staffMember.WorkingHours);
        }

        [Fact]
        public void AddWorkingHours_SameDayTwice_Throws()
        {
            // Arrange
            var staffMember = new StaffMember("Ivan Horvat");
            var mondayMorning = new WorkingHours(DayOfWeek.Monday, new TimeOnly(8, 0), new TimeOnly(16, 0));
            var mondayAfternoon = new WorkingHours(DayOfWeek.Monday, new TimeOnly(12, 0), new TimeOnly(20, 0));
            staffMember.AddWorkingHours(mondayMorning);   // prvi ponedjeljak uspije

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => staffMember.AddWorkingHours(mondayAfternoon));
        }

        [Fact]
        public void IsWorkingAt_WithinWorkingHours_ReturnsTrue()
        {
            // Arrange
            var staffMember = CreateStaffMemberWorkingMondayAndWednesday();
            var wednesday = new DateTime(2030, 12, 4, 13, 0, 0);

            // Act
            var result = staffMember.IsWorkingAt(wednesday, wednesday.AddMinutes(30));

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void IsWorkingAt_OnDayOff_ReturnsFalse()
        {
            // Arrange
            var staffMember = CreateStaffMemberWorkingMondayAndWednesday();
            var tuesday = new DateTime(2030, 12, 3, 10, 0, 0);

            // Act
            var result = staffMember.IsWorkingAt(tuesday, tuesday.AddMinutes(30));

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void IsWorkingAt_OutsideHoursOfThatDay_ReturnsFalse()
        {
            // Arrange
            var staffMember = CreateStaffMemberWorkingMondayAndWednesday();
            var wednesdayMorning = new DateTime(2030, 12, 4, 9, 0, 0);   // srijedom radi tek od 12:00

            // Act
            var result = staffMember.IsWorkingAt(wednesdayMorning, wednesdayMorning.AddMinutes(30));

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void IsWorkingAt_WithoutAnyWorkingHours_ReturnsFalse()
        {
            // Arrange
            var staffMember = new StaffMember("Ivan Horvat");
            var monday = new DateTime(2030, 12, 2, 10, 0, 0);

            // Act
            var result = staffMember.IsWorkingAt(monday, monday.AddMinutes(30));

            // Assert
            Assert.False(result);
        }

        // Ponedjeljak 8–16, srijeda 12–20. 2. prosinca 2030. je ponedjeljak.
        private static StaffMember CreateStaffMemberWorkingMondayAndWednesday()
        {
            var staffMember = new StaffMember("Ivan Horvat");
            staffMember.AddWorkingHours(new WorkingHours(DayOfWeek.Monday, new TimeOnly(8, 0), new TimeOnly(16, 0)));
            staffMember.AddWorkingHours(new WorkingHours(DayOfWeek.Wednesday, new TimeOnly(12, 0), new TimeOnly(20, 0)));
            return staffMember;
        }
    }
}
