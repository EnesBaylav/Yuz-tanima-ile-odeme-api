using NArchitecture.Core.Application.Responses;

namespace Application.Features.LegalPersons.Commands.Create;

public class CreatedLegalPersonResponse : IResponse
{
    public Guid Id { get; set; }
    public string CompanyName { get; set; }
    public string TaxNumber { get; set; }
    public string Adress { get; set; }
    public string Email { get; set; }
    public string Title { get; set; }
    public string Sector { get; set; }
}