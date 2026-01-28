using FluentValidation;
using OrderProcessing.API.DTOs;
using OrderProcessing.Domain.Enums;

namespace OrderProcessing.API.Validators;

public class UpdateOrderStatusRequestValidator : AbstractValidator<UpdateOrderStatusRequest>
{
    public UpdateOrderStatusRequestValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid order status.");
    }
}
