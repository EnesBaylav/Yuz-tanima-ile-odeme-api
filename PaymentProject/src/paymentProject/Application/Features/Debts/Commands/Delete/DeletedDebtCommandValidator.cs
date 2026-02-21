using FluentValidation;

namespace Application.Features.Debts.Commands.Delete;

public class DeleteDebtCommandValidator : AbstractValidator<DeleteDebtCommand>
{
    public DeleteDebtCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
    }
}