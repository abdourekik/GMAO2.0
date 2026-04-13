using FluentValidation;
using WorkOrder.API.DTOs;

namespace WorkOrder.API.Validators;

public class CreateWorkOrderRequestValidator : AbstractValidator<CreateWorkOrderRequest>
{
    public CreateWorkOrderRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Work order title is required")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("Description must not exceed 2000 characters")
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.EquipmentId)
            .NotEmpty().WithMessage("Equipment ID is required");

        RuleFor(x => x.EquipmentName)
            .NotEmpty().WithMessage("Equipment name is required")
            .MaximumLength(200).WithMessage("Equipment name must not exceed 200 characters");

        RuleFor(x => x.Priority)
            .NotEmpty().WithMessage("Priority is required")
            .Must(priority => new[] { "Low", "Medium", "High", "Critical" }.Contains(priority))
            .WithMessage("Priority must be one of: Low, Medium, High, Critical");

        RuleFor(x => x.Type)
            .NotEmpty().WithMessage("Type is required")
            .Must(type => new[] { "Corrective", "Preventive", "Inspection", "Emergency" }.Contains(type))
            .WithMessage("Type must be one of: Corrective, Preventive, Inspection, Emergency");

        RuleFor(x => x.ScheduledStartDate)
            .GreaterThanOrEqualTo(DateTime.UtcNow.Date).WithMessage("Scheduled start date cannot be in the past")
            .When(x => x.ScheduledStartDate.HasValue);

        RuleFor(x => x.DueDate)
            .GreaterThanOrEqualTo(DateTime.UtcNow.Date).WithMessage("Due date cannot be in the past")
            .When(x => x.DueDate.HasValue);

        RuleFor(x => x.DueDate)
            .GreaterThanOrEqualTo(x => x.ScheduledStartDate).WithMessage("Due date must be after scheduled start date")
            .When(x => x.DueDate.HasValue && x.ScheduledStartDate.HasValue);

        RuleFor(x => x.EstimatedHours)
            .GreaterThan(0).WithMessage("Estimated hours must be greater than 0")
            .LessThanOrEqualTo(1000).WithMessage("Estimated hours must not exceed 1000")
            .When(x => x.EstimatedHours.HasValue);

        RuleFor(x => x.Notes)
            .MaximumLength(2000).WithMessage("Notes must not exceed 2000 characters")
            .When(x => !string.IsNullOrEmpty(x.Notes));
    }
}
