using Application.Features.Cards.Constants;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;
using MediatR;
using static Application.Features.Cards.Constants.CardsOperationClaims;

namespace Application.Features.Cards.Queries.GetList;

public class GetListCardQuery : IRequest<GetListResponse<GetListCardListItemDto>>,ICachableRequest
{
    public PageRequest PageRequest { get; set; }

    public string[] Roles => [Admin, Read];

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListCards({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetCards";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListCardQueryHandler : IRequestHandler<GetListCardQuery, GetListResponse<GetListCardListItemDto>>
    {
        private readonly ICardRepository _cardRepository;
        private readonly IMapper _mapper;

        public GetListCardQueryHandler(ICardRepository cardRepository, IMapper mapper)
        {
            _cardRepository = cardRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListCardListItemDto>> Handle(GetListCardQuery request, CancellationToken cancellationToken)
        {
            IPaginate<Card> cards = await _cardRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize, 
                cancellationToken: cancellationToken
            );

            GetListResponse<GetListCardListItemDto> response = _mapper.Map<GetListResponse<GetListCardListItemDto>>(cards);
            return response;
        }
    }
}