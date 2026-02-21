using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Debts.Dtos;
public class DebtDto
{
    public decimal CreditDebt { get; set; }
    public decimal InterestRate { get; set; }
    public DateTime StatementDate { get; set; }
    public DateTime LastPaymentTime { get; set; }
    public decimal DelayInterest { get; set; }
    public decimal MinimumAmount { get; set; }
    public Boolean IsLastPayment { get; set; }

    public Guid? RealAccountId { get; set; }
    public Guid? LegalAccountId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? IdentityNumber { get; set; }
    public string? PhoneNumber { get; set; }
    public string? RealPersonAdress { get; set; }
    public string? LegalPersonAdress { get; set; }
    public string? RealPersonEmail { get; set; }
    public string? LegalPersonEmail { get; set; }
    public string? BirthDate { get; set; }
    public string? CompanyName { get; set; }
    public string? TaxNumber { get; set; }
    public string? Title { get; set; }
    public string? Sector { get; set; }
    public string BankName { get; set; }
    public string BankAdress { get; set; }
    public string BankNumber { get; set; }
    public string BranchName { get; set; }
    public string BranchAdress { get; set; }
    public string BranchNumber { get; set; }
    public string AccountNumber { get; set; }
    public string IBAN { get; set; }
    public string Currency { get; set; }
    public decimal AccountAmount { get; set; }
    public string Country { get; set; }
    public DateTime AccountOpenDate { get; set; }
    public string CardHolderName { get; set; }
    public string CardType { get; set; }
    public string CardNumber { get; set; }
    public string CardCVV { get; set; }
    public string ExpirationDate { get; set; }
    public string CardPassword { get; set; }
    public decimal? CreditLimit { get; set; }
    public decimal? DailyTransactionLimit { get; set; }
    public string PaymentType { get; set; }
    public string BankBINNumber { get; set; }
}
