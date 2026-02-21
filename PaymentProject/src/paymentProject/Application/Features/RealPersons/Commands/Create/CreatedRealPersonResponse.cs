using NArchitecture.Core.Application.Responses;

namespace Application.Features.RealPersons.Commands.Create;

public class CreatedRealPersonResponse : IResponse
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