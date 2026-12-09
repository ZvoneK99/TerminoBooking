using TerminoBooking.Domain;

namespace TerminoBooking.UnitTests
{
    public class WorkingHoursTests
    {
        // 2. prosinca 2030. je ponedjeljak.
        private static readonly DateTime Monday = new DateTime(2030, 12, 2);

        [Fact]
        public void Constructor_WithValidHours_CreatesWorkingHours()
        {
            //Arrange
            var start = new TimeOnly(8, 0);
            var end = new TimeOnly(16, 0);

            //Act
            var workingHours = new WorkingHours(DayOfWeek.Monday, start, end);

            //Assert
            Assert.Equal(DayOfWeek.Monday, workingHours.Day);
            Assert.Equal(start, workingHours.Start);
            Assert.Equal(end, workingHours.End);
        }

        [Theory]
        [InlineData(16, 8)]   // kraj prije početka
        [InlineData(8, 8)]    // početak jednak kraju
        public void Constructor_WithStartNotBeforeEnd_Throws(int startHour, int endHour)
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new WorkingHours(DayOfWeek.Monday, new TimeOnly(startHour, 0), new TimeOnly(endHour, 0)));
        }

        [Theory]
        [InlineData(10, 0, 10, 30, true)]    // cijeli je unutra
        [InlineData(8, 0, 8, 30, true)]      // počinje točno kad počinje radno vrijeme
        [InlineData(15, 30, 16, 0, true)]    // završava točno kad završava radno vrijeme
        [InlineData(7, 30, 8, 0, false)]     // prije radnog vremena
        [InlineData(7, 45, 8, 15, false)]    // počinje prije radnog vremena
        [InlineData(15, 45, 16, 15, false)]  // prelazi kraj radnog vremena
        [InlineData(16, 0, 16, 30, false)]   // nakon radnog vremena
        public void Covers_OnSameDay_ReturnsExpectedResult(int startHour, int startMinute, int endHour, int endMinute, bool expected)
        {
            // Arrange
            var workingHours = new WorkingHours(DayOfWeek.Monday, new TimeOnly(8, 0), new TimeOnly(16, 0));
            var start = Monday.AddHours(startHour).AddMinutes(startMinute);
            var end = Monday.AddHours(endHour).AddMinutes(endMinute);

            // Act
            var result = workingHours.Covers(start, end);

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void Covers_OnDifferentDay_ReturnsFalse()
        {
            // Arrange
            var workingHours = new WorkingHours(DayOfWeek.Monday, new TimeOnly(8, 0), new TimeOnly(16, 0));
            var tuesday = Monday.AddDays(1);

            // Act
            var result = workingHours.Covers(tuesday.AddHours(10), tuesday.AddHours(10).AddMinutes(30));

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void Covers_WhenAppointmentCrossesMidnight_ReturnsFalse()
        {
            // Arrange
            var workingHours = new WorkingHours(DayOfWeek.Monday, new TimeOnly(8, 0), new TimeOnly(23, 59));

            // Act
            var result = workingHours.Covers(Monday.AddHours(23).AddMinutes(30), Monday.AddDays(1).AddMinutes(30));

            // Assert
            Assert.False(result);
        }
    }
}
