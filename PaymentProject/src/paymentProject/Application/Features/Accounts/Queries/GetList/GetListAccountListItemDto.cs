using NArchitecture.Core.Application.Dtos;

namespace Application.Features.Accounts.Queries.GetList;

public class GetListAccountListItemDto : IDto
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