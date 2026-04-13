using FluentValidation;
using Inventory.API.DTOs;

namespace Inventory.API.Validators;

public class UpdateSparePartRequestValidator : AbstractValidator<UpdateSparePartRequest>
{
    public UpdateSparePartRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Part name is required")
            .MaximumLength(200).WithMessage("Part name must not exceed 200 characters");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.UnitPrice)
            .GreaterThanOrEqualTo(0).WithMessage("Unit price must be greater than or equal to 0");

        RuleFor(x => x.MinimumStockLevel)
            .GreaterThanOrEqualTo(0).WithMessage("Minimum stock level must be greater than or equal to 0");

        RuleFor(x => x.ReorderLevel)
            .GreaterThanOrEqualTo(0).WithMessage("Reorder level must be greater than or equal to 0")
            .GreaterThanOrEqualTo(x => x.MinimumStockLevel).WithMessage("Reorder level must be >= minimum stock level");
    }
}
