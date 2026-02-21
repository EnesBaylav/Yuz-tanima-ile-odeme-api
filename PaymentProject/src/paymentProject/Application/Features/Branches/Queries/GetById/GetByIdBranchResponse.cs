using NArchitecture.Core.Application.Responses;

namespace Application.Features.Branches.Queries.GetById;

public class GetByIdBranchResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid BankId { get; set; }
    public string BranchName { get; set; }
    public string BranchAdress { get; set; }
    public string BranchNumber { get; set; }
}