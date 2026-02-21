using FluentValidation;

namespace Application.Features.Debts.Commands.Create;

public class CreateDebtCommandValidator : AbstractValidator<CreateDebtCommand>
{
    public CreateDebtCommandValidator()
    {
        RuleFor(c => c.CardId).NotEmpty();
        //RuleFor(c => c.CreditDebt).NotEmpty();
        RuleFor(c => c.InterestRate).NotEmpty();
        RuleFor(c => c.StatementDate).NotEmpty();
        RuleFor(c => c.LastPaymentTime).NotEmpty();
        RuleFor(c => c.DelayInterest).NotEmpty();
        //RuleFor(c => c.MinimumAmount).NotEmpty();
        RuleFor(c => c.IsLastPayment).NotEmpty();
    }
}