using FluentValidation;

namespace Application.Features.Banks.Commands.Delete;

public class DeleteBankCommandValidator : AbstractValidator<DeleteBankCommand>
{
    public DeleteBankCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
    }
}