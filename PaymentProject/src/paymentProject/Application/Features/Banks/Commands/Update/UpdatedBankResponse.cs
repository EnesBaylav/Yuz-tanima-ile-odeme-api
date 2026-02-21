using NArchitecture.Core.Application.Responses;

namespace Application.Features.Banks.Commands.Update;

public class UpdatedBankResponse : IResponse
{
    public Guid Id { get; set; }
    public string BankName { get; set; }
    public string BankAdress { get; set; }
    public string BankNumber { get; set; }
}