using BearingManagementApp.Shared;
using MediatR;

namespace BearingManagementApp.Application.Features.Bearings.Commands;

public record UpdateBearingCommand(
    Guid Id,
    string Name,
    BearingType Type,
    string Manufacturer,
    double? Size) : IRequest<Bearing?>;
