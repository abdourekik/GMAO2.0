using FluentValidation;
using Inventory.API.DTOs;

namespace Inventory.API.Validators;

public class AdjustStockRequestValidator : AbstractValidator<AdjustStockRequest>
{
    public AdjustStockRequestValidator()
    {
        RuleFor(x => x.AdjustmentQuantity)
            .NotEqual(0).WithMessage("Adjustment quantity cannot be zero");

        RuleFor(x => x.Notes)
            .MaximumLength(1000).WithMessage("Notes must not exceed 1000 characters")
            .When(x => !string.IsNullOrEmpty(x.Notes));
    }
}
