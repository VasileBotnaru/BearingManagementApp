using BearingManagementApp.Domain.Repositories;
using BearingManagementApp.Domain.UnitOfWork;
using Moq;

namespace BearingManagementApp.UnitTests
{
    public abstract class BearingTestsBase
    {
        protected readonly Mock<IUnitOfWork> UowMock;
        protected readonly Mock<IBearingRepository> RepositoryMock;

        protected BearingTestsBase()
        {
            UowMock = new Mock<IUnitOfWork>();
            RepositoryMock = new Mock<IBearingRepository>();

            UowMock.Setup(uow => uow.BearingRepository)
                   .Returns(RepositoryMock.Object);
        }
    }
}
