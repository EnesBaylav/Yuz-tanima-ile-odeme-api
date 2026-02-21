using NArchitecture.Core.Application.Responses;

namespace Application.Features.Cards.Commands.Update;

public class UpdatedCardResponse : IResponse
{
    public Guid Id { get; set; }
    public string BankName { get; set; }
    public string CardType { get; set; }
    public string CardNumber { get; set; }
    public string CardCVV { get; set; }
    public string ExpirationDate { get; set; }
    public string CardPassword { get; set; }
}