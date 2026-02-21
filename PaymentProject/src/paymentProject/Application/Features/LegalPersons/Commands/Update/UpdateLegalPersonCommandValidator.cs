using FluentValidation;

namespace Application.Features.LegalPersons.Commands.Update;

public class UpdateLegalPersonCommandValidator : AbstractValidator<UpdateLegalPersonCommand>
{
    public UpdateLegalPersonCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.CardId).NotEmpty();
        RuleFor(c => c.CompanyName).NotEmpty();
        RuleFor(c => c.TaxNumber).NotEmpty();
        RuleFor(c => c.Adress).NotEmpty();
        RuleFor(c => c.Email).NotEmpty();
        RuleFor(c => c.BankName).NotEmpty();
        RuleFor(c => c.BranchName).NotEmpty();
        RuleFor(c => c.AccountOpenDate).NotEmpty();
        RuleFor(c => c.AccountPassword).NotEmpty();
        RuleFor(c => c.AccountAmount).NotEmpty();
        RuleFor(c => c.Currency).NotEmpty();
        RuleFor(c => c.BranchNumber).NotEmpty();
        RuleFor(c => c.BankNumber).NotEmpty();
        RuleFor(c => c.AccountNumber).NotEmpty();
        RuleFor(c => c.İBAN).NotEmpty();
        RuleFor(c => c.Title).NotEmpty();
    }
}