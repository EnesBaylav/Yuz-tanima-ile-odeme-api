using FluentValidation;

namespace Application.Features.Accounts.Commands.Create;

public class CreateAccountCommandValidator : AbstractValidator<CreateAccountCommand>
{
    public CreateAccountCommandValidator()
    {
        RuleFor(c => c.BranchId).NotEmpty();
        
        
        RuleFor(c => c.Currency).NotEmpty();
        //RuleFor(c => c.AccountAmount).NotEmpty();
        RuleFor(c => c.Country).NotEmpty();
        RuleFor(c => c.AccountOpenDate).NotEmpty();
    }
}