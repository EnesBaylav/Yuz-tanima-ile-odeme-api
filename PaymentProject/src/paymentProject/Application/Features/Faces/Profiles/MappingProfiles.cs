using Application.Features.Faces.Commands.Create;
using Application.Features.Faces.Commands.Delete;
using Application.Features.Faces.Commands.Update;
using Application.Features.Faces.Queries.GetById;
using Application.Features.Faces.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.Faces.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateFaceCommand, Face>();
        CreateMap<Face, CreatedFaceResponse>();

        CreateMap<UpdateFaceCommand, Face>();
        CreateMap<Face, UpdatedFaceResponse>();

        CreateMap<DeleteFaceCommand, Face>();
        CreateMap<Face, DeletedFaceResponse>();

        CreateMap<Face, GetByIdFaceResponse>();

        CreateMap<Face, GetListFaceListItemDto>();
        CreateMap<IPaginate<Face>, GetListResponse<GetListFaceListItemDto>>();
    }
}