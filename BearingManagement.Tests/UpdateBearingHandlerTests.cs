using BearingManagementApp.Application.Features.Bearings.Commands;
using BearingManagementApp.Application.Features.Bearings.Handlers;
using BearingManagementApp.Domain.Entities;
using BearingManagementApp.Domain.Enums;
using FluentAssertions;
using Moq;

namespace BearingManagementApp.UnitTests
{
    public class UpdateBearingHandlerTests : BearingTestsBase
    {
        private readonly UpdateBearingHandler _handler;

        public UpdateBearingHandlerTests()
        {
            _handler = new UpdateBearingHandler(UowMock.Object);
        }

        [Fact]
        public async Task Handle_Should_UpdateBearingAndSaveChanges_When_CommandIsValid()
        {
            // Arrange
            var fixedId = new Guid("4a8b7c6d-1e2f-3a4b-5c6d-7e8f9a0b1c2d");
            const string updatedName = "Updated Test Bearing";
            const BearingType updatedType = BearingType.RollerBearing;
            const string updatedManufacturer = "Updated Manufacturer";
            const double updatedSize = 15.5;

            var oldCreatedAt = new DateTime(2026, 6, 28, 10, 0, 0, DateTimeKind.Utc);
            var newUpdatedAt = new DateTime(2026, 6, 30, 11, 30, 0, DateTimeKind.Utc);

            var command = new UpdateBearingCommand(fixedId, updatedName, Shared.BearingType.RollerBearing, updatedManufacturer, updatedSize);

            var existingBearing = Bearing.Create(
                fixedId,
                "Old Bearing Name",
                BearingType.BallBearing,
                "Old Manufacturer",
                10.5,
                oldCreatedAt,
                oldCreatedAt
            );

            var updatedFakeBearing = Bearing.Create(
                fixedId,
                updatedName,
                updatedType,
                updatedManufacturer,
                updatedSize,
                oldCreatedAt,
                newUpdatedAt
            );

            RepositoryMock.Setup(repo => repo.GetByIdAsync(fixedId, It.IsAny<CancellationToken>()))
                           .Returns(Task.FromResult(existingBearing));

            RepositoryMock.Setup(repo => repo.UpdateAsync(It.IsAny<Bearing>(), It.IsAny<CancellationToken>()))
                           .Returns(Task.FromResult(updatedFakeBearing));

            UowMock.Setup(uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()))
                    .Returns(Task.FromResult(1));

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);


            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(fixedId);
            result.Name.Should().Be(command.Name);
            result.Manufacturer.Should().Be(command.Manufacturer);
            result.Size.Should().Be(command.Size);
            result.Type.Should().Be(command.Type);
            result.UpdatedAt.Should().BeBefore(DateTime.UtcNow.AddSeconds(1));

            RepositoryMock.Verify(repo => repo.GetByIdAsync(fixedId, It.IsAny<CancellationToken>()), Times.Once);
            UowMock.Verify(uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
