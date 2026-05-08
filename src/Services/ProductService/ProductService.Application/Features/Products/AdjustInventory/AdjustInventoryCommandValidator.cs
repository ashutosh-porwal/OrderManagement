using FluentValidation;

namespace ProductService.Application.Features.Products.AdjustInventory;

public class AdjustInventoryCommandValidator : AbstractValidator<AdjustInventoryCommand>
{
    public AdjustInventoryCommandValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.QuantityChange).NotEqual(0).WithMessage("Quantity change must be non-zero.");
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
    }
}
