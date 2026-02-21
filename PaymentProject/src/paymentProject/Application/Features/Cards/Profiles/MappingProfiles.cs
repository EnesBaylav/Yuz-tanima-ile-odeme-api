using Application.Features.Cards.Commands.Create;
using Application.Features.Cards.Commands.Delete;
using Application.Features.Cards.Commands.Update;
using Application.Features.Cards.Queries.GetById;
using Application.Features.Cards.Queries.GetList;
using AutoMapper;
using NArchitecture.Core.Application.Responses;
using Domain.Entities;
using NArchitecture.Core.Persistence.Paging;

namespace Application.Features.Cards.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<CreateCardCommand, Card>();
        CreateMap<Card, CreatedCardResponse>();

        CreateMap<UpdateCardCommand, Card>();
        CreateMap<Card, UpdatedCardResponse>();

        CreateMap<DeleteCardCommand, Card>();
        CreateMap<Card, DeletedCardResponse>();

        CreateMap<Card, GetByIdCardResponse>();

        CreateMap<Card, GetListCardListItemDto>();
        CreateMap<IPaginate<Card>, GetListResponse<GetListCardListItemDto>>();
    }
}