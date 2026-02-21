using Application.Features.Accounts.Commands.Create;
using Application.Features.Accounts.Commands.Delete;
using Application.Features.Accounts.Commands.Update;
using Application.Features.Accounts.Queries.GetById;
using Application.Features.Accounts.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.Accounts.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateAccountCommand, Account>();
        CreateMap<Account, CreatedAccountResponse>();

        CreateMap<UpdateAccountCommand, Account>();
        CreateMap<Account, UpdatedAccountResponse>();

        CreateMap<DeleteAccountCommand, Account>();
        CreateMap<Account, DeletedAccountResponse>();

        CreateMap<Account, GetByIdAccountResponse>();

        CreateMap<Account, GetListAccountListItemDto>();
        CreateMap<IPaginate<Account>, GetListResponse<GetListAccountListItemDto>>();
    }
}