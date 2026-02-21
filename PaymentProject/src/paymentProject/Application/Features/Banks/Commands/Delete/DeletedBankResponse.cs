using NArchitecture.Core.Application.Responses;

namespace Application.Features.Banks.Commands.Delete;

public class DeletedBankResponse : IResponse
{
    public Guid Id { get; set; }
}