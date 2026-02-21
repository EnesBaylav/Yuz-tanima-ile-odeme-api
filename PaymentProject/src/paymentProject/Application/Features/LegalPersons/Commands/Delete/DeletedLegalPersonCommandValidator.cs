using FluentValidation;

namespace Application.Features.LegalPersons.Commands.Delete;

public class DeleteLegalPersonCommandValidator : AbstractValidator<DeleteLegalPersonCommand>
{
    public DeleteLegalPersonCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
    }
}