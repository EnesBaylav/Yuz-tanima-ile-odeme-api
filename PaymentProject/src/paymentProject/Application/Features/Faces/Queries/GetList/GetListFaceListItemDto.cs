using NArchitecture.Core.Application.Dtos;

namespace Application.Features.Faces.Queries.GetList;

public class GetListFaceListItemDto : IDto
{
    public Guid Id { get; set; }
    public Guid RealPersonId { get; set; }
    public Guid CardId { get; set; }
}