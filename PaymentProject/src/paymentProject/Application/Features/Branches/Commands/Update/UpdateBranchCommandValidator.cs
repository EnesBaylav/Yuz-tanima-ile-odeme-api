using FluentValidation;

namespace Application.Features.Branches.Commands.Update;

public class UpdateBranchCommandValidator : AbstractValidator<UpdateBranchCommand>
{
    public UpdateBranchCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.BankId).NotEmpty();
        RuleFor(c => c.BranchName).NotEmpty();
        RuleFor(c => c.BranchAdress).NotEmpty();
        RuleFor(c => c.BranchNumber).NotEmpty();
    }
}