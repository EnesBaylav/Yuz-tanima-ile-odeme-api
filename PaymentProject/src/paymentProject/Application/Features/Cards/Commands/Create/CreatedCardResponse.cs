using NArchitecture.Core.Application.Responses;

namespace Application.Features.Cards.Commands.Create;

public class CreatedCardResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public string CardHolderName { get; set; }
    public string BankName { get; set; }
    public string CardType { get; set; }
    public string CardNumber { get; set; }
    public string CardCVV { get; set; }
    public string ExpirationDate { get; set; }
    public string CardPassword { get; set; }
    public string IBAN { get; set; }
    public decimal Limit { get; set; }
    public string PaymentType { get; set; }
    public string BankBINNumber { get; set; }
}