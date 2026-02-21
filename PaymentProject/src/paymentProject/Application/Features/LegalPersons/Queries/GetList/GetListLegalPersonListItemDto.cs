using NArchitecture.Core.Application.Dtos;

namespace Application.Features.LegalPersons.Queries.GetList;

public class GetListLegalPersonListItemDto : IDto
{
    public Guid Id { get; set; }
    public string CompanyName { get; set; }
    public string TaxNumber { get; set; }
    public string Adress { get; set; }
    public string Email { get; set; }
    public string Title { get; set; }
    public string Sector { get; set; }
}