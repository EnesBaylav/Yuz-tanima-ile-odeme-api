using NArchitecture.Core.Application.Dtos;

namespace Application.Features.RealPersons.Queries.GetList;

public class GetListRealPersonListItemDto : IDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string IdentityNumber { get; set; }
    public string PhoneNumber { get; set; }
    public string Adress { get; set; }
    public string Email { get; set; }
    public string BirthDate { get; set; }
}