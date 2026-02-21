using NArchitecture.Core.Application.Responses;

namespace Application.Features.Cards.Commands.Delete;

public class DeletedCardResponse : IResponse
{
    public Guid Id { get; set; }
}