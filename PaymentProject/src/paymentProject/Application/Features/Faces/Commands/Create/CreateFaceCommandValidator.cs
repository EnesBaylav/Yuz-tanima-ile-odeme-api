using FluentValidation;

namespace Application.Features.Faces.Commands.Create;

public class CreateFaceCommandValidator : AbstractValidator<CreateFaceCommand>
{
    public CreateFaceCommandValidator()
    {
        RuleFor(c => c.RealPersonId).NotEmpty();
        RuleFor(c => c.CardId).NotEmpty();
    }
}