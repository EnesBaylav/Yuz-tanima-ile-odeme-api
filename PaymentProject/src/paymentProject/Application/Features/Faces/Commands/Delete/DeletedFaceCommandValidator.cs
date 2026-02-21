using FluentValidation;

namespace Application.Features.Faces.Commands.Delete;

public class DeleteFaceCommandValidator : AbstractValidator<DeleteFaceCommand>
{
    public DeleteFaceCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
    }
}