using FluentValidation;

namespace Application.Features.Payments.Commands.Create;

public class CreatePaymentCommandValidator : AbstractValidator<CreatePaymentCommand>
{
    public CreatePaymentCommandValidator()
    {
        //RuleFor(c => c.SenderId).NotEmpty();
        //RuleFor(c => c.RecipientId).NotEmpty();
        //RuleFor(c => c.SenderAccount).NotEmpty();
        RuleFor(c => c.RecipientAccount).NotEmpty();
        //RuleFor(c => c.PaymentTime).NotEmpty();
        RuleFor(c => c.PaymentTotal).NotEmpty();
        //RuleFor(c => c.Currency).NotEmpty();
        RuleFor(c => c.PaymentStatus).NotEmpty();
        RuleFor(c => c.Explanation).NotEmpty();
        RuleFor(c => c.PaymentType).NotEmpty();
        RuleFor(c => c.Password).Length(4);
    }
}