using NArchitecture.Core.Application.Responses;

namespace Application.Features.Debts.Commands.Create;

public class CreatedDebtResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid CardId { get; set; }
    public decimal CreditDebt { get; set; }
    public decimal InterestRate { get; set; }
    public DateTime StatementDate { get; set; }
    public DateTime LastPaymentTime { get; set; }
    public decimal DelayInterest { get; set; }
    public decimal MinimumAmount { get; set; }
    public Boolean IsLastPayment { get; set; }
}