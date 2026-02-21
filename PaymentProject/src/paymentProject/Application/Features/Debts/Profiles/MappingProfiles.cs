using Application.Features.Debts.Commands.Create;
using Application.Features.Debts.Commands.Delete;
using Application.Features.Debts.Commands.Update;
using Application.Features.Debts.Queries.GetById;
using Application.Features.Debts.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.Debts.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateDebtCommand, Debt>();
        CreateMap<Debt, CreatedDebtResponse>();

        CreateMap<UpdateDebtCommand, Debt>();
        CreateMap<Debt, UpdatedDebtResponse>();

        CreateMap<DeleteDebtCommand, Debt>();
        CreateMap<Debt, DeletedDebtResponse>();

        CreateMap<Debt, GetByIdDebtResponse>();

        CreateMap<Debt, GetListDebtListItemDto>();
        CreateMap<IPaginate<Debt>, GetListResponse<GetListDebtListItemDto>>();
    }
}