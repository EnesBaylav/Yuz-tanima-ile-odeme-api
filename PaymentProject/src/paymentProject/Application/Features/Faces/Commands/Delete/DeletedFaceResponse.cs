using NArchitecture.Core.Application.Responses;

namespace Application.Features.Faces.Commands.Delete;

public class DeletedFaceResponse : IResponse
{
    public Guid Id { get; set; }
}