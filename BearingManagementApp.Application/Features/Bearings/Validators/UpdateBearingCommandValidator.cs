using BearingManagementApp.Application.Features.Bearings.Commands;
using FluentValidation;

namespace BearingManagementApp.Application.Features.Bearings.Validators;

public class UpdateBearingCommandValidator : AbstractValidator<UpdateBearingCommand>
{
    public UpdateBearingCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Bearing ID is required");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Bearing name is required")
            .MinimumLength(2).WithMessage("Bearing name must be at least 2 characters long")
            .MaximumLength(256).WithMessage("Bearing name cannot exceed 256 characters");

        RuleFor(x => x.Manufacturer)
            .NotEmpty().WithMessage("Manufacturer is required")
            .MinimumLength(2).WithMessage("Manufacturer must be at least 2 characters long")
            .MaximumLength(256).WithMessage("Manufacturer cannot exceed 256 characters");

        RuleFor(x => x.Size)
            .GreaterThan(0).WithMessage("Bearing size must be greater than zero")
            .LessThanOrEqualTo(double.MaxValue).WithMessage("Bearing size is invalid");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Invalid bearing type");
    }
}
