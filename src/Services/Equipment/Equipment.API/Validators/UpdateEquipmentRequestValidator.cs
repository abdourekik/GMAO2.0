using Equipment.API.DTOs;
using FluentValidation;

namespace Equipment.API.Validators;

public class UpdateEquipmentRequestValidator : AbstractValidator<UpdateEquipmentRequest>
{
    public UpdateEquipmentRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Equipment name is required")
            .MaximumLength(200).WithMessage("Equipment name must not exceed 200 characters");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.SerialNumber)
            .MaximumLength(100).WithMessage("Serial number must not exceed 100 characters")
            .When(x => !string.IsNullOrEmpty(x.SerialNumber));

        RuleFor(x => x.Model)
            .MaximumLength(100).WithMessage("Model must not exceed 100 characters")
            .When(x => !string.IsNullOrEmpty(x.Model));

        RuleFor(x => x.Manufacturer)
            .MaximumLength(100).WithMessage("Manufacturer must not exceed 100 characters")
            .When(x => !string.IsNullOrEmpty(x.Manufacturer));

        RuleFor(x => x.PurchaseDate)
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Purchase date cannot be in the future")
            .When(x => x.PurchaseDate.HasValue);

        RuleFor(x => x.PurchasePrice)
            .GreaterThanOrEqualTo(0).WithMessage("Purchase price must be greater than or equal to 0")
            .When(x => x.PurchasePrice.HasValue);

        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Status is required")
            .Must(status => new[] { "Active", "Inactive", "Maintenance", "Retired" }.Contains(status))
            .WithMessage("Status must be one of: Active, Inactive, Maintenance, Retired");

        RuleFor(x => x.Location)
            .MaximumLength(200).WithMessage("Location must not exceed 200 characters")
            .When(x => !string.IsNullOrEmpty(x.Location));

        RuleFor(x => x.Category)
            .MaximumLength(100).WithMessage("Category must not exceed 100 characters")
            .When(x => !string.IsNullOrEmpty(x.Category));

        RuleFor(x => x.LastMaintenanceDate)
            .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Last maintenance date cannot be in the future")
            .When(x => x.LastMaintenanceDate.HasValue);

        RuleFor(x => x.NextMaintenanceDate)
            .GreaterThan(x => x.LastMaintenanceDate).WithMessage("Next maintenance date must be after last maintenance date")
            .When(x => x.NextMaintenanceDate.HasValue && x.LastMaintenanceDate.HasValue);

        RuleFor(x => x.Notes)
            .MaximumLength(2000).WithMessage("Notes must not exceed 2000 characters")
            .When(x => !string.IsNullOrEmpty(x.Notes));
    }
}
