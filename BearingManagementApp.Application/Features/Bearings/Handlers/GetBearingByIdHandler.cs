using BearingManagementApp.Application.Features.Bearings.Queries;
using BearingManagementApp.Domain.UnitOfWork;
using BearingManagementApp.Shared;
using MediatR;

namespace BearingManagementApp.Application.Features.Bearings.Handlers;

public class GetBearingByIdHandler : IRequestHandler<GetBearingByIdQuery, Bearing?>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetBearingByIdHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Bearing?> Handle(GetBearingByIdQuery request, CancellationToken cancellationToken)
    {
        var domainBearing = await _unitOfWork.BearingRepository.GetByIdAsync(request.Id, cancellationToken);

        if (domainBearing == null)
            return null;

        var bearing = new Bearing
        {
            Id = domainBearing.Id,
            Name = domainBearing.Name,
            Type = (BearingType)((int)domainBearing.Type),
            Manufacturer = domainBearing.Manufacturer,
            Size = domainBearing.Size,
            CreatedAt = domainBearing.CreatedAt,
            UpdatedAt = domainBearing.UpdatedAt
        };

        return bearing;
    }
}
