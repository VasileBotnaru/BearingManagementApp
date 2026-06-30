using BearingManagementApp.Application.Features.Bearings.Queries;
using BearingManagementApp.Domain.UnitOfWork;
using BearingManagementApp.Shared;
using MediatR;

namespace BearingManagementApp.Application.Features.Bearings.Handlers;

public class GetAllBearingsHandler : IRequestHandler<GetAllBearingsQuery, List<Bearing>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllBearingsHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<Bearing>> Handle(GetAllBearingsQuery request, CancellationToken cancellationToken)
    {
        var domainBearings = await _unitOfWork.BearingRepository.GetAllAsync(cancellationToken);

        var bearings = domainBearings.Select(b => new Bearing
        {
            Id = b.Id,
            Name = b.Name,
            Type = (BearingType)((int)b.Type),
            Manufacturer = b.Manufacturer,
            Size = b.Size,
            CreatedAt = b.CreatedAt,
            UpdatedAt = b.UpdatedAt
        }).ToList();

        return [.. bearings.OrderByDescending(x => x.CreatedAt)];
    }
}
