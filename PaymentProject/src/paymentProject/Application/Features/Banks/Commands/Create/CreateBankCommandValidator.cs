using FluentValidation;

namespace Application.Features.Banks.Commands.Create;

public class CreateBankCommandValidator : AbstractValidator<CreateBankCommand>
{
    public CreateBankCommandValidator()
    {
        RuleFor(c => c.BankName).NotEmpty();
        RuleFor(c => c.BankAdress).NotEmpty();
        RuleFor(c => c.BankNumber).NotEmpty();
    }
}