using Application.Features.Cards.Constants;
using Application.Features.Cards.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using MediatR;
using static Application.Features.Cards.Constants.CardsOperationClaims;

namespace Application.Features.Cards.Queries.GetById;

public class GetByIdCardQuery : IRequest<GetByIdCardResponse>
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Read];

    public class GetByIdCardQueryHandler : IRequestHandler<GetByIdCardQuery, GetByIdCardResponse>
    {
        private readonly IMapper _mapper;
        private readonly ICardRepository _cardRepository;
        private readonly CardBusinessRules _cardBusinessRules;

        public GetByIdCardQueryHandler(IMapper mapper, ICardRepository cardRepository, CardBusinessRules cardBusinessRules)
        {
            _mapper = mapper;
            _cardRepository = cardRepository;
            _cardBusinessRules = cardBusinessRules;
        }

        public async Task<GetByIdCardResponse> Handle(GetByIdCardQuery request, CancellationToken cancellationToken)
        {
            Card? card = await _cardRepository.GetAsync(predicate: c => c.Id == request.Id, cancellationToken: cancellationToken);
            await _cardBusinessRules.CardShouldExistWhenSelected(card);

            GetByIdCardResponse response = _mapper.Map<GetByIdCardResponse>(card);
            return response;
        }
    }
}