using FluentValidation;

namespace Application.Features.Accounts.Commands.Update;

public class UpdateAccountCommandValidator : AbstractValidator<UpdateAccountCommand>
{
    public UpdateAccountCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.BranchId).NotEmpty();
        RuleFor(c => c.AccountNumber).NotEmpty();
        RuleFor(c => c.IBAN).NotEmpty();
        RuleFor(c => c.Currency).NotEmpty();
        RuleFor(c => c.AccountAmount).NotEmpty();
        RuleFor(c => c.Country).NotEmpty();
        RuleFor(c => c.AccountOpenDate).NotEmpty();
    }
}