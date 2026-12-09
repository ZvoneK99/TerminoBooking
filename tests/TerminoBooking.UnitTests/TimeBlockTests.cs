using TerminoBooking.Domain;

namespace TerminoBooking.UnitTests
{
    public class TimeBlockTests
    {
        private static readonly DateTime Monday = new DateTime(2030, 12, 2);

        [Fact]
        public void Constructor_WithValidData_CreatesTimeBlock()
        {
            // Arrange
            var staffMemberId = Guid.NewGuid();
            var start = Monday.AddHours(12);
            var end = Monday.AddHours(13);

            // Act
            var timeBlock = new TimeBlock(staffMemberId, start, end, "  Pauza za ručak  ");

            // Assert
            Assert.Equal(staffMemberId, timeBlock.StaffMemberId);
            Assert.Equal(start, timeBlock.Start);
            Assert.Equal(end, timeBlock.End);
            Assert.Equal("Pauza za ručak", timeBlock.Reason);
            Assert.NotEqual(Guid.Empty, timeBlock.Id);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Constructor_WithEmptyReason_StoresNull(string? reason)
        {
            // Act
            var timeBlock = new TimeBlock(Guid.NewGuid(), Monday.AddHours(12), Monday.AddHours(13), reason);

            // Assert
            Assert.Null(timeBlock.Reason);
        }

        [Fact]
        public void Constructor_WithEmptyStaffMember_Throws()
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new TimeBlock(Guid.Empty, Monday.AddHours(12), Monday.AddHours(13), null));
        }

        [Theory]
        [InlineData(13, 12)]   // kraj prije početka
        [InlineData(12, 12)]   // početak jednak kraju
        public void Constructor_WithStartNotBeforeEnd_Throws(int startHour, int endHour)
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                new TimeBlock(Guid.NewGuid(), Monday.AddHours(startHour), Monday.AddHours(endHour), null));
        }

        [Fact]
        public void Constructor_CanSpanSeveralDays()
        {
            // Godišnji odmor traje više dana.
            var start = Monday;
            var end = Monday.AddDays(7);

            // Act
            var timeBlock = new TimeBlock(Guid.NewGuid(), start, end, "Godišnji odmor");

            // Assert
            Assert.Equal(end, timeBlock.End);
        }

        [Theory]
        [InlineData(11, 0, 12, 0, false)]   // završi kad pauza počne
        [InlineData(11, 30, 12, 30, true)]  // ulazi u pauzu
        [InlineData(12, 15, 12, 45, true)]  // cijeli unutar pauze
        [InlineData(12, 30, 13, 30, true)]  // izlazi iz pauze
        [InlineData(13, 0, 14, 0, false)]   // počne kad pauza završi
        public void OverlapsWith_ReturnsExpectedResult(int startHour, int startMinute, int endHour, int endMinute, bool expected)
        {
            // Arrange: pauza 12:00–13:00
            var timeBlock = new TimeBlock(Guid.NewGuid(), Monday.AddHours(12), Monday.AddHours(13), "Pauza");
            var start = Monday.AddHours(startHour).AddMinutes(startMinute);
            var end = Monday.AddHours(endHour).AddMinutes(endMinute);

            // Act
            var result = timeBlock.OverlapsWith(start, end);

            // Assert
            Assert.Equal(expected, result);
        }
    }
}
