using Application.Features.Cards.Constants;
using Application.Features.Cards.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using MediatR;
using static Application.Features.Cards.Constants.CardsOperationClaims;

namespace Application.Features.Cards.Commands.Update;

public class UpdateCardCommand : IRequest<UpdatedCardResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }
    public required string BankName { get; set; }
    public required string CardType { get; set; }
    public required string CardNumber { get; set; }
    public required string CardCVV { get; set; }
    public required string ExpirationDate { get; set; }
    public required string CardPassword { get; set; }

    public string[] Roles => [Admin, Write, CardsOperationClaims.Update];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetCards"];

    public class UpdateCardCommandHandler : IRequestHandler<UpdateCardCommand, UpdatedCardResponse>
    {
        private readonly IMapper _mapper;
        private readonly ICardRepository _cardRepository;
        private readonly CardBusinessRules _cardBusinessRules;

        public UpdateCardCommandHandler(IMapper mapper, ICardRepository cardRepository,
                                         CardBusinessRules cardBusinessRules)
        {
            _mapper = mapper;
            _cardRepository = cardRepository;
            _cardBusinessRules = cardBusinessRules;
        }

        public async Task<UpdatedCardResponse> Handle(UpdateCardCommand request, CancellationToken cancellationToken)
        {
            Card? card = await _cardRepository.GetAsync(predicate: c => c.Id == request.Id, cancellationToken: cancellationToken);
            await _cardBusinessRules.CardShouldExistWhenSelected(card);
            card = _mapper.Map(request, card);

            await _cardRepository.UpdateAsync(card!);

            UpdatedCardResponse response = _mapper.Map<UpdatedCardResponse>(card);
            return response;
        }
    }
}