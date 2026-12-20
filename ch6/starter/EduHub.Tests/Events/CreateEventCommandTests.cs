using EduHub.Application.Events;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace EduHub.Tests.Events;

public class CreateEventCommandTests
{
    [Fact]
    public async Task CreateEvent_WithValidData_ReturnsEvent()
    {
        var club = Club.Create("CLB IT", "Mô tả");
        var mockEvents = new Mock<IEventRepository>();
        var mockClubs = new Mock<IClubRepository>();
        mockClubs.Setup(c => c.GetByIdAsync(club.Id, It.IsAny<CancellationToken>())).ReturnsAsync(club);

        var handler = new CreateEventCommandHandler(mockEvents.Object, mockClubs.Object);
        var startTime = DateTime.UtcNow.AddDays(7);

        var result = await handler.HandleAsync(new CreateEventCommand(club.Id, "Workshop .NET", 50, startTime));

        result.Name.Should().Be("Workshop .NET");
        result.ClubId.Should().Be(club.Id);
        result.Capacity.Should().Be(50);
        result.StartTime.Should().Be(startTime);
        mockEvents.Verify(e => e.AddAsync(It.IsAny<Event>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateEvent_WithNegativeCapacity_ThrowsException()
    {
        var club = Club.Create("CLB IT");
        var mockEvents = new Mock<IEventRepository>();
        var mockClubs = new Mock<IClubRepository>();
        mockClubs.Setup(c => c.GetByIdAsync(club.Id, It.IsAny<CancellationToken>())).ReturnsAsync(club);

        var handler = new CreateEventCommandHandler(mockEvents.Object, mockClubs.Object);

        var act = () => handler.HandleAsync(new CreateEventCommand(club.Id, "Workshop", -10, DateTime.UtcNow.AddDays(1)));

        await act.Should().ThrowAsync<ArgumentException>();
        mockEvents.Verify(e => e.AddAsync(It.IsAny<Event>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateEvent_WhenClubNotFound_ThrowsKeyNotFound()
    {
        var mockEvents = new Mock<IEventRepository>();
        var mockClubs = new Mock<IClubRepository>();
        mockClubs.Setup(c => c.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Club?)null);

        var handler = new CreateEventCommandHandler(mockEvents.Object, mockClubs.Object);

        var act = () => handler.HandleAsync(new CreateEventCommand(Guid.NewGuid(), "Workshop", 20, DateTime.UtcNow.AddDays(1)));

        await act.Should().ThrowAsync<KeyNotFoundException>();
        mockEvents.Verify(e => e.AddAsync(It.IsAny<Event>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
