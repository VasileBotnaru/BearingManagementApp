using MediatR;

namespace BearingManagementApp.Application.Features.Bearings.Commands;

public record DeleteBearingCommand(Guid Id) : IRequest<bool>;
