using NArchitecture.Core.Application.Responses;

namespace Application.Features.Faces.Commands.Update;

public class UpdatedFaceResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid RealPersonId { get; set; }
    public Guid CardId { get; set; }
}