using FluentValidation;

namespace Application.Features.RealPersons.Commands.Delete;

public class DeleteRealPersonCommandValidator : AbstractValidator<DeleteRealPersonCommand>
{
    public DeleteRealPersonCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
    }
}