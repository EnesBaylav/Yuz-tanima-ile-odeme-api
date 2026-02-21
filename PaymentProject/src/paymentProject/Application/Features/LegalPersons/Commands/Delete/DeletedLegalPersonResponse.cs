using NArchitecture.Core.Application.Responses;

namespace Application.Features.LegalPersons.Commands.Delete;

public class DeletedLegalPersonResponse : IResponse
{
    public Guid Id { get; set; }
}