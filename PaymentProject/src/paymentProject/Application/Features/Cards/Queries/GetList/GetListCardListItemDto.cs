using NArchitecture.Core.Application.Dtos;

namespace Application.Features.Cards.Queries.GetList;

public class GetListCardListItemDto : IDto
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public string BankName { get; set; }
    public string CardType { get; set; }
    public string CardNumber { get; set; }
    public string CardCVV { get; set; }
    public string ExpirationDate { get; set; }
    public string CardPassword { get; set; }

    public string IBAN { get; set; }
    public decimal? CreditLimit { get; set; }
    public decimal? DailyTransactionLimit { get; set; }
    public string PaymentType { get; set; }
    
}