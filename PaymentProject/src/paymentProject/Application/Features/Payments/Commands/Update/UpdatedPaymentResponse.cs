using NArchitecture.Core.Application.Responses;

namespace Application.Features.Payments.Commands.Update;

public class UpdatedPaymentResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid SenderId { get; set; }
    public Guid RecipientId { get; set; }
    public string SenderAccount { get; set; }
    public string RecipientAccount { get; set; }
    public DateTime PaymentTime { get; set; }
    public decimal PaymentTotal { get; set; }
    public string Currency { get; set; }
    public string PaymentStatus { get; set; }
    public string Explanation { get; set; }
    public string FromWhotoWho { get; set; }
    public string PaymentType { get; set; }
}