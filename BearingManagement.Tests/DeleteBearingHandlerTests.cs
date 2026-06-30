using BearingManagementApp.Application.Features.Bearings.Commands;
using BearingManagementApp.Application.Features.Bearings.Handlers;
using BearingManagementApp.Domain.Entities;
using BearingManagementApp.Domain.Enums;
using FluentAssertions;
using Moq;

namespace BearingManagementApp.UnitTests
{
    public class DeleteBearingHandlerTests : BearingTestsBase
    {
        private readonly DeleteBearingHandler _handler;

        public DeleteBearingHandlerTests()
        {
            _handler = new DeleteBearingHandler(UowMock.Object);
        }

        [Fact]
        public async Task Handle_Should_DeleteBearingAndSaveChanges_When_BearingExists()
        {
            // Arrange
            var fixedId = new Guid("9f8e7d6c-5b4a-3f2e-1d0c-9b8a7f6e5d4c");
            var command = new DeleteBearingCommand(fixedId);

            var createdAt = new DateTime(2026, 6, 29, 14, 0, 0, DateTimeKind.Utc);

            var existingBearing = Bearing.Create(
                fixedId,
                "Bearing to Delete",
                BearingType.BallBearing,
                "Manufacturer",
                12.0,
                createdAt,
                createdAt
            );

            RepositoryMock.Setup(repo => repo.GetByIdAsync(fixedId, It.IsAny<CancellationToken>()))
                           .Returns(Task.FromResult(existingBearing));

            RepositoryMock.Setup(repo => repo.DeleteAsync(It.IsAny<Bearing>(), It.IsAny<CancellationToken>()))
                           .Returns(Task.CompletedTask);

            UowMock.Setup(uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()))
                    .Returns(Task.FromResult(1));

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            result.Should().BeTrue();

            RepositoryMock.Verify(repo => repo.GetByIdAsync(fixedId, It.IsAny<CancellationToken>()), Times.Once);
            RepositoryMock.Verify(repo => repo.DeleteAsync(existingBearing, It.IsAny<CancellationToken>()), Times.Once);
            UowMock.Verify(uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
