using NArchitecture.Core.Application.Responses;

namespace Application.Features.Branches.Commands.Update;

public class UpdatedBranchResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid BankId { get; set; }
    public string BranchName { get; set; }
    public string BranchAdress { get; set; }
    public string BranchNumber { get; set; }
}