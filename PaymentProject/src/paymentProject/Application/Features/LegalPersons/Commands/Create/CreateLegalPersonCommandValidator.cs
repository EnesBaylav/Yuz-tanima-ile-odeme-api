using FluentValidation;

namespace Application.Features.LegalPersons.Commands.Create;

public class CreateLegalPersonCommandValidator : AbstractValidator<CreateLegalPersonCommand>
{
    public CreateLegalPersonCommandValidator()
    {
        
        RuleFor(c => c.CompanyName).NotEmpty();
        RuleFor(c => c.TaxNumber).NotEmpty();
        RuleFor(c => c.Adress).NotEmpty();
        RuleFor(c => c.Email).NotEmpty();
        RuleFor(c => c.Title).NotEmpty();
        RuleFor(c=>c.TaxNumber).Length(10);
    }
}