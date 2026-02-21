using NArchitecture.Core.Application.Responses;

namespace Application.Features.Banks.Commands.Create;

public class CreatedBankResponse : IResponse
{
    public Guid Id { get; set; }
    public string BankName { get; set; }
    public string BankAdress { get; set; }
    public string BankNumber { get; set; }
}