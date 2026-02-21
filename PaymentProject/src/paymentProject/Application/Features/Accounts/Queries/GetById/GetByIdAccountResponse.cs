using NArchitecture.Core.Application.Responses;

namespace Application.Features.Accounts.Queries.GetById;

public class GetByIdAccountResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid? RealPersonId { get; set; }
    public Guid? LegalPersonId { get; set; }
    public Guid BranchId { get; set; }
    public string AccountNumber { get; set; }
    public string IBAN { get; set; }
    public string Currency { get; set; }
    public decimal AccountAmount { get; set; }
    public string Country { get; set; }
    public DateTime AccountOpenDate { get; set; }
}