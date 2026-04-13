using FluentValidation;
using Inventory.API.DTOs;

namespace Inventory.API.Validators;

public class CreateSparePartRequestValidator : AbstractValidator<CreateSparePartRequest>
{
    public CreateSparePartRequestValidator()
    {
        RuleFor(x => x.PartNumber)
            .NotEmpty().WithMessage("Part number is required")
            .MaximumLength(100).WithMessage("Part number must not exceed 100 characters");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Part name is required")
            .MaximumLength(200).WithMessage("Part name must not exceed 200 characters");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.UnitPrice)
            .GreaterThanOrEqualTo(0).WithMessage("Unit price must be greater than or equal to 0");

        RuleFor(x => x.QuantityInStock)
            .GreaterThanOrEqualTo(0).WithMessage("Quantity in stock must be greater than or equal to 0");

        RuleFor(x => x.MinimumStockLevel)
            .GreaterThanOrEqualTo(0).WithMessage("Minimum stock level must be greater than or equal to 0");

        RuleFor(x => x.ReorderLevel)
            .GreaterThanOrEqualTo(0).WithMessage("Reorder level must be greater than or equal to 0")
            .GreaterThanOrEqualTo(x => x.MinimumStockLevel).WithMessage("Reorder level must be >= minimum stock level");
    }
}
