using NArchitecture.Core.Application.Responses;

namespace Application.Features.RealPersons.Commands.Delete;

public class DeletedRealPersonResponse : IResponse
{
    public Guid Id { get; set; }
}