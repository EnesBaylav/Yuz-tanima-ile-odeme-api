using FluentValidation;

namespace Application.Features.Banks.Commands.Update;

public class UpdateBankCommandValidator : AbstractValidator<UpdateBankCommand>
{
    public UpdateBankCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.BankName).NotEmpty();
        RuleFor(c => c.BankAdress).NotEmpty();
        RuleFor(c => c.BankNumber).NotEmpty();
    }
}