using NArchitecture.Core.Application.Responses;

namespace Application.Features.RealPersons.Commands.Update;

public class UpdatedRealPersonResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid CardId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string IdentityNumber { get; set; }
    public string PhoneNumber { get; set; }
    public string Adress { get; set; }
    public string Email { get; set; }
    public string BirthDate { get; set; }
    public string BankName { get; set; }
    public string BranchName { get; set; }
    public DateTime AccountOpenDate { get; set; }
    public string AccountPassword { get; set; }
    public string BranchNumber { get; set; }
    public string BankNumber { get; set; }
    public string AccountNumber { get; set; }
    public string İBAN { get; set; }
    public string Currency { get; set; }
}