using EduHub.Domain.Entities;
using FluentAssertions;

namespace EduHub.Tests.Events;

public class CheckInTests
{
    [Fact]
    public void Verify_FirstTime_SetsIsVerifiedTrue()
    {
        var checkIn = CheckIn.CreateForRegistration(Guid.NewGuid());
        var utcNow = new DateTime(2026, 12, 20, 10, 0, 0, DateTimeKind.Utc);

        checkIn.Verify(utcNow);

        checkIn.IsVerified.Should().BeTrue();
        checkIn.CheckedInAt.Should().Be(utcNow);
    }

    [Fact]
    public void Verify_SecondTime_ThrowsInvalidOperation()
    {
        var checkIn = CheckIn.CreateForRegistration(Guid.NewGuid());
        var utcNow = DateTime.UtcNow;
        checkIn.Verify(utcNow);

        var act = () => checkIn.Verify(utcNow.AddMinutes(1));

        act.Should().Throw<InvalidOperationException>();
    }
}
