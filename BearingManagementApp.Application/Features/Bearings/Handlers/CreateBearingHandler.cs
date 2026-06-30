using BearingManagementApp.Application.Features.Bearings.Commands;
using BearingManagementApp.Domain.UnitOfWork;
using SharedBearing = BearingManagementApp.Shared.Bearing;
using MediatR;
using BearingManagementApp.Domain.Enums;

namespace BearingManagementApp.Application.Features.Bearings.Handlers;

public class CreateBearingHandler : IRequestHandler<CreateBearingCommand, SharedBearing>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateBearingHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<SharedBearing> Handle(CreateBearingCommand request, CancellationToken cancellationToken)
    {
        var domainBearing = Domain.Entities.Bearing.Create(
            Guid.NewGuid(),
            request.Name,
            (BearingType)((int)request.Type),
            request.Manufacturer,
            request.Size,
            DateTime.UtcNow,
            DateTime.UtcNow
        );

        await _unitOfWork.BearingRepository.AddAsync(domainBearing, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var bearing = new SharedBearing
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