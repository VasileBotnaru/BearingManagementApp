using BearingManagementApp.Application.Features.Bearings.Commands;
using BearingManagementApp.Application.Features.Bearings.Handlers;
using BearingManagementApp.Domain.Entities;
using BearingManagementApp.Domain.Enums;
using FluentAssertions;
using Moq;

namespace BearingManagementApp.UnitTests
{
    public class CreateBearingHandlerTests : BearingTestsBase
    {
        private readonly CreateBearingHandler _handler;

        public CreateBearingHandlerTests()
        {
            _handler = new CreateBearingHandler(UowMock.Object);
        }

        [Fact]
        public async Task Handle_Should_CreateBearingAndCommitTransaction_When_CommandIsValid()
        {
            // Arrange
            const string name = "Test Bearing";
            const BearingType type = BearingType.BallBearing;
            const string manufacturer = "Test Manufacturer";
            const double size = 10.5;

            var fixedId = new Guid("24ce4f64-9a37-4c47-aa15-aef76bdf3be2");
            var createdAt = new DateTime(2026, 6, 29, 10, 26, 30, DateTimeKind.Utc);
            var updatedAt = new DateTime(2026, 6, 29, 11, 26, 30, DateTimeKind.Utc);

            var command = new CreateBearingCommand(name, Shared.BearingType.BallBearing, manufacturer, size);

            var fakeBearing = Bearing.Create(fixedId, name, type, manufacturer, size, createdAt, updatedAt);

            RepositoryMock.Setup(repo => repo.AddAsync(It.IsAny<Bearing>(), It.IsAny<CancellationToken>()))
                           .Returns(Task.FromResult(fakeBearing));

            UowMock.Setup(uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()))
                    .Returns(Task.FromResult(1));

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().NotBeEmpty();
            result.Name.Should().Be(command.Name);
            result.Manufacturer.Should().Be(command.Manufacturer);
            result.Size.Should().Be(command.Size);
            result.Type.Should().Be(command.Type);
            result.CreatedAt.Should().BeBefore(DateTime.UtcNow.AddSeconds(1));

            RepositoryMock.Verify(repo => repo.AddAsync(It.IsAny<Bearing>(), It.IsAny<CancellationToken>()), Times.Once);
            UowMock.Verify(uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}


