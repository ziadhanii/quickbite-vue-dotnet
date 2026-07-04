namespace QuickBite.Features.Orders.Validators;

public class UpdatePickupRequestValidator : AbstractValidator<UpdatePickupRequest>
{
    public UpdatePickupRequestValidator()
    {
        RuleFor(x => x.PickupName)
            .MaximumLength(100)
            .When(x => !string.IsNullOrEmpty(x.PickupName));

        RuleFor(x => x.PickupPhoneNumber)
            .MaximumLength(20)
            .When(x => !string.IsNullOrEmpty(x.PickupPhoneNumber));

        RuleFor(x => x.PickupEmail)
            .EmailAddress()
            .When(x => !string.IsNullOrEmpty(x.PickupEmail));
    }
}

public class UpdateOrderStatusRequestValidator : AbstractValidator<UpdateOrderStatusRequest>
{
    public UpdateOrderStatusRequestValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum()
            .WithMessage("Invalid order status.");
    }
}

