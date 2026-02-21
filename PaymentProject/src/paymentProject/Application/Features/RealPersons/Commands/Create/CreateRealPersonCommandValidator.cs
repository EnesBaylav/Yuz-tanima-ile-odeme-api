using FluentValidation;

namespace Application.Features.RealPersons.Commands.Create;

public class CreateRealPersonCommandValidator : AbstractValidator<CreateRealPersonCommand>
{
    public CreateRealPersonCommandValidator()
    {
        
        RuleFor(c => c.FirstName).NotEmpty();
        RuleFor(c => c.LastName).NotEmpty();
        RuleFor(c => c.IdentityNumber).NotEmpty();
        RuleFor(c => c.IdentityNumber).Length(11);
        RuleFor(c => c.PhoneNumber).NotEmpty();
        RuleFor(c => c.Adress).NotEmpty();
        RuleFor(c => c.Email).NotEmpty();
        RuleFor(c => c.BirthDate).NotEmpty();
    }
}