using BearingManagementApp.Shared;
using MediatR;

namespace BearingManagementApp.Application.Features.Bearings.Queries;

public record GetAllBearingsQuery : IRequest<List<Bearing>>;
