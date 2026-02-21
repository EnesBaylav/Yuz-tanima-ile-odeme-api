using NArchitecture.Core.Application.Responses;

namespace Application.Features.Debts.Commands.Delete;

public class DeletedDebtResponse : IResponse
{
    public Guid Id { get; set; }
}