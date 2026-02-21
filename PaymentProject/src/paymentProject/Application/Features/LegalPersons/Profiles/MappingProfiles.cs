using Application.Features.LegalPersons.Commands.Create;
using Application.Features.LegalPersons.Commands.Delete;
using Application.Features.LegalPersons.Commands.Update;
using Application.Features.LegalPersons.Queries.GetById;
using Application.Features.LegalPersons.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.LegalPersons.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateLegalPersonCommand, LegalPerson>();
        CreateMap<LegalPerson, CreatedLegalPersonResponse>();

        CreateMap<UpdateLegalPersonCommand, LegalPerson>();
        CreateMap<LegalPerson, UpdatedLegalPersonResponse>();

        CreateMap<DeleteLegalPersonCommand, LegalPerson>();
        CreateMap<LegalPerson, DeletedLegalPersonResponse>();

        CreateMap<LegalPerson, GetByIdLegalPersonResponse>();

        CreateMap<LegalPerson, GetListLegalPersonListItemDto>();
        CreateMap<IPaginate<LegalPerson>, GetListResponse<GetListLegalPersonListItemDto>>();
    }
}