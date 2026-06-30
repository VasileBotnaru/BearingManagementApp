using BearingManagementApp.Shared;
using MediatR;

namespace BearingManagementApp.Application.Features.Bearings.Commands;

public record CreateBearingCommand(
    string Name,
    BearingType Type,
    string Manufacturer,
    double? Size) : IRequest<Bearing>;
