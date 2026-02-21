using FluentValidation;

namespace Application.Features.Branches.Commands.Create;

public class CreateBranchCommandValidator : AbstractValidator<CreateBranchCommand>
{
    public CreateBranchCommandValidator()
    {
        RuleFor(c => c.BankId).NotEmpty();
        RuleFor(c => c.BranchName).NotEmpty();
        RuleFor(c => c.BranchAdress).NotEmpty();
        RuleFor(c => c.BranchNumber).NotEmpty();
    }
}