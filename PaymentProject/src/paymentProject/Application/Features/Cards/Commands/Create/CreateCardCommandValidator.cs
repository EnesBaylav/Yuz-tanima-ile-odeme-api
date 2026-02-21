using FluentValidation;

namespace Application.Features.Cards.Commands.Create;

public class CreateCardCommandValidator : AbstractValidator<CreateCardCommand>
{
    public CreateCardCommandValidator()
    {
        RuleFor(c => c.AccountId).NotEmpty();
        RuleFor(c => c.CardHolderName).NotEmpty();
        RuleFor(c => c.BankName).NotEmpty();
        RuleFor(c => c.CardType).NotEmpty();
        RuleFor(c => c.CardNumber).Length(16);
        
        RuleFor(c => c.ExpirationDate).NotEmpty();
        RuleFor(c => c.CardPassword).NotEmpty();
        RuleFor(c => c.CardPassword).Length(4);
    }
}