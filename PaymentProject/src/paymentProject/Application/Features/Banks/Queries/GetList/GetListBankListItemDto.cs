using NArchitecture.Core.Application.Dtos;

namespace Application.Features.Banks.Queries.GetList;

public class GetListBankListItemDto : IDto
{
    public Guid Id { get; set; }
    public string BankName { get; set; }
    public string BankAdress { get; set; }
    public string BankNumber { get; set; }
}