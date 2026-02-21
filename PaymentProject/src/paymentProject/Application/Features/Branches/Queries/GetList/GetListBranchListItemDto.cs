using NArchitecture.Core.Application.Dtos;

namespace Application.Features.Branches.Queries.GetList;

public class GetListBranchListItemDto : IDto
{
    public Guid Id { get; set; }
    public Guid BankId { get; set; }
    public string BranchName { get; set; }
    public string BranchAdress { get; set; }
    public string BranchNumber { get; set; }
}