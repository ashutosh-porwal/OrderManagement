using FluentValidation;
using OrderService.Domain.Entities;

namespace OrderService.Application.Features.Orders.UpdateOrderStatus;

public class UpdateOrderStatusCommandValidator : AbstractValidator<UpdateOrderStatusCommand>
{
    public UpdateOrderStatusCommandValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty();
        RuleFor(x => x.Status)
            .NotEmpty()
            .Must(OrderStatuses.IsValid)
            .WithMessage(x => $"'{x.Status}' is not a valid order status. Valid values: Pending, Confirmed, Shipped, Delivered, Cancelled.");
    }
}
