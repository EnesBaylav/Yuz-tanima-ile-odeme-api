using NArchitecture.Core.Application.Responses;

namespace Application.Features.Faces.Commands.Create;

public class CreatedFaceResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid RealPersonId { get; set; }
    public Guid CardId { get; set; }
    public byte[] FaceEncoding { get; set; }
    public byte[] FaceImage { get; set; }
}