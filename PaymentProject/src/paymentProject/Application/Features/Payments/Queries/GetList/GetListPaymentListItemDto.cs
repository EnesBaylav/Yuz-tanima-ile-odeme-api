using NArchitecture.Core.Application.Dtos;

namespace Application.Features.Payments.Queries.GetList;

public class GetListPaymentListItemDto : IDto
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

    public string PaymentType { get; set; }

    public string Password { get; set; }
    public string CardNumber { get; set; }
}