using FluentValidation;

namespace Application.Features.Payments.Commands.Update;

public class UpdatePaymentCommandValidator : AbstractValidator<UpdatePaymentCommand>
{
    public UpdatePaymentCommandValidator()
    {
        RuleFor(c => c.Id).NotEmpty();
        RuleFor(c => c.SenderId).NotEmpty();
        RuleFor(c => c.RecipientId).NotEmpty();
        RuleFor(c => c.SenderAccount).NotEmpty();
        RuleFor(c => c.RecipientAccount).NotEmpty();
        RuleFor(c => c.PaymentTime).NotEmpty();
        RuleFor(c => c.PaymentTotal).NotEmpty();
        RuleFor(c => c.Currency).NotEmpty();
        RuleFor(c => c.PaymentStatus).NotEmpty();
        RuleFor(c => c.Explanation).NotEmpty();
        RuleFor(c => c.FromWhotoWho).NotEmpty();
        RuleFor(c => c.PaymentType).NotEmpty();
    }
}