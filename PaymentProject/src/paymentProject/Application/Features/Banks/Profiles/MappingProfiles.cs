using Application.Features.Banks.Commands.Create;
using Application.Features.Banks.Commands.Delete;
using Application.Features.Banks.Commands.Update;
using Application.Features.Banks.Queries.GetById;
using Application.Features.Banks.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.Banks.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateBankCommand, Bank>();
        CreateMap<Bank, CreatedBankResponse>();

        CreateMap<UpdateBankCommand, Bank>();
        CreateMap<Bank, UpdatedBankResponse>();

        CreateMap<DeleteBankCommand, Bank>();
        CreateMap<Bank, DeletedBankResponse>();

        CreateMap<Bank, GetByIdBankResponse>();

        CreateMap<Bank, GetListBankListItemDto>();
        CreateMap<IPaginate<Bank>, GetListResponse<GetListBankListItemDto>>();
    }
}