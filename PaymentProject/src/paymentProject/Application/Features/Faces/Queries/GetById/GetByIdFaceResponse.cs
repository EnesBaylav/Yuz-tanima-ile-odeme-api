using NArchitecture.Core.Application.Responses;

namespace Application.Features.Faces.Queries.GetById;

public class GetByIdFaceResponse : IResponse
{
    public Guid Id { get; set; }
    public Guid RealPersonId { get; set; }
    public Guid CardId { get; set; }
}