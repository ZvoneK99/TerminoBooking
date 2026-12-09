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
    }
}
