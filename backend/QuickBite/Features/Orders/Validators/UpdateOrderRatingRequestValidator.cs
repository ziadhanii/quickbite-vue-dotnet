
namespace QuickBite.Features.Orders.Validators;

public class UpdateOrderRatingRequestValidator : AbstractValidator<UpdateOrderRatingRequest>
{
    public UpdateOrderRatingRequestValidator()
    {
        RuleFor(x => x.Rating)
            .InclusiveBetween(1, 5)
            .WithMessage("Rating must be between 1 and 5.");
    }
}

