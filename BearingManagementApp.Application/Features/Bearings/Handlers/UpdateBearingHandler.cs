using BearingManagementApp.Application.Features.Bearings.Commands;
using BearingManagementApp.Domain.Enums;
using BearingManagementApp.Domain.UnitOfWork;
using BearingManagementApp.Shared;
using MediatR;

namespace BearingManagementApp.Application.Features.Bearings.Handlers;

public class UpdateBearingHandler : IRequestHandler<UpdateBearingCommand, Bearing?>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateBearingHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Bearing?> Handle(UpdateBearingCommand request, CancellationToken cancellationToken)
    {
        var domainBearing = await _unitOfWork.BearingRepository.GetByIdAsync(request.Id, cancellationToken);

        if (domainBearing == null)
            return null;

        domainBearing.Update(
            request.Name,
            (Domain.Enums.BearingType)((int)request.Type),
            request.Manufacturer,
            request.Size
        );

        await _unitOfWork.BearingRepository.UpdateAsync(domainBearing, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var bearing = new Bearing
        {
            Id = domainBearing.Id,
            Name = domainBearing.Name,
            Type = (Shared.BearingType)((int)domainBearing.Type),
            Manufacturer = domainBearing.Manufacturer,
            Size = domainBearing.Size,
            CreatedAt = domainBearing.CreatedAt,
            UpdatedAt = domainBearing.UpdatedAt
        };

        return bearing;
    }
}
