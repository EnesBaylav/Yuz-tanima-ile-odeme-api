using FluentValidation;

namespace Application.Features.RealPersons.Commands.Update;

public class UpdateRealPersonCommandValidator : AbstractValidator<UpdateRealPersonCommand>
{
    public UpdateRealPersonCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.CardId).NotEmpty();
        RuleFor(c => c.FirstName).NotEmpty();
        RuleFor(c => c.LastName).NotEmpty();
        RuleFor(c => c.IdentityNumber).NotEmpty();
        RuleFor(c => c.PhoneNumber).NotEmpty();
        RuleFor(c => c.Adress).NotEmpty();
        RuleFor(c => c.Email).NotEmpty();
        RuleFor(c => c.BirthDate).NotEmpty();
        RuleFor(c => c.BankName).NotEmpty();
        RuleFor(c => c.BranchName).NotEmpty();
        RuleFor(c => c.AccountOpenDate).NotEmpty();
        RuleFor(c => c.AccountPassword).NotEmpty();
        RuleFor(c => c.BranchNumber).NotEmpty();
        RuleFor(c => c.BankNumber).NotEmpty();
        RuleFor(c => c.AccountNumber).NotEmpty();
        RuleFor(c => c.İBAN).NotEmpty();
        RuleFor(c => c.Currency).NotEmpty();
    }
}