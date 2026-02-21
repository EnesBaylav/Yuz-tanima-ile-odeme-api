using FluentValidation;

namespace Application.Features.Cards.Commands.Update;

public class UpdateCardCommandValidator : AbstractValidator<UpdateCardCommand>
{
    public UpdateCardCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.BankName).NotEmpty();
        RuleFor(c => c.CardType).NotEmpty();
        RuleFor(c => c.CardNumber).NotEmpty();
        RuleFor(c => c.CardCVV).NotEmpty();
        RuleFor(c => c.ExpirationDate).NotEmpty();
        RuleFor(c => c.CardPassword).NotEmpty();
    }
}