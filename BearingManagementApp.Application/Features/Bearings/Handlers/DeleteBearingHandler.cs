using BearingManagementApp.Application.Features.Bearings.Commands;
using BearingManagementApp.Domain.UnitOfWork;
using MediatR;

namespace BearingManagementApp.Application.Features.Bearings.Handlers;

public class DeleteBearingHandler : IRequestHandler<DeleteBearingCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteBearingHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteBearingCommand request, CancellationToken cancellationToken)
    {
        var domainBearing = await _unitOfWork.BearingRepository.GetByIdAsync(request.Id, cancellationToken);

        if (domainBearing == null)
            return false;

        await _unitOfWork.BearingRepository.DeleteAsync(domainBearing, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
