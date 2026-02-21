using NArchitecture.Core.Application.Responses;

namespace Application.Features.LegalPersons.Commands.Update;

public class UpdatedLegalPersonResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid CardId { get; set; }
    public string CompanyName { get; set; }
    public string TaxNumber { get; set; }
    public string Adress { get; set; }
    public string Email { get; set; }
    public string BankName { get; set; }
    public string BranchName { get; set; }
    public DateTime AccountOpenDate { get; set; }
    public string AccountPassword { get; set; }
    public decimal AccountAmount { get; set; }
    public string Currency { get; set; }
    public string BranchNumber { get; set; }
    public string BankNumber { get; set; }
    public string AccountNumber { get; set; }
    public string İBAN { get; set; }
    public string Title { get; set; }
}