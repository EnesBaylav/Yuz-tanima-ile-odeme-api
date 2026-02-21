using FluentValidation;

namespace Application.Features.Faces.Commands.Update;

public class UpdateFaceCommandValidator : AbstractValidator<UpdateFaceCommand>
{
    public UpdateFaceCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.RealPersonId).NotEmpty();
        RuleFor(c => c.CardId).NotEmpty();
    }
}