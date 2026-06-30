using BearingManagementApp.Shared;
using MediatR;

namespace BearingManagementApp.Application.Features.Bearings.Queries;

public record GetBearingByIdQuery(Guid Id) : IRequest<Bearing?>;
