using Application.Features.RealPersons.Commands.Create;
using Application.Features.RealPersons.Commands.Delete;
using Application.Features.RealPersons.Commands.Update;
using Application.Features.RealPersons.Queries.GetById;
using Application.Features.RealPersons.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.RealPersons.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateRealPersonCommand, RealPerson>();
        CreateMap<RealPerson, CreatedRealPersonResponse>();

        CreateMap<UpdateRealPersonCommand, RealPerson>();
        CreateMap<RealPerson, UpdatedRealPersonResponse>();

        CreateMap<DeleteRealPersonCommand, RealPerson>();
        CreateMap<RealPerson, DeletedRealPersonResponse>();

        CreateMap<RealPerson, GetByIdRealPersonResponse>();

        CreateMap<RealPerson, GetListRealPersonListItemDto>();
        
        CreateMap<IPaginate<RealPerson>, GetListResponse<GetListRealPersonListItemDto>>();
    }
}