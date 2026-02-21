using Application.Features.Cards.Constants;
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

namespace Application.Features.Cards.Commands.Delete;

public class DeleteCardCommand : IRequest<DeletedCardResponse>, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }

    public string[] Roles => [Admin, Write, CardsOperationClaims.Delete];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetCards"];

    public class DeleteCardCommandHandler : IRequestHandler<DeleteCardCommand, DeletedCardResponse>
    {
        private readonly IMapper _mapper;
        private readonly ICardRepository _cardRepository;
        private readonly CardBusinessRules _cardBusinessRules;

        public DeleteCardCommandHandler(IMapper mapper, ICardRepository cardRepository,
                                         CardBusinessRules cardBusinessRules)
        {
            _mapper = mapper;
            _cardRepository = cardRepository;
            _cardBusinessRules = cardBusinessRules;
        }

        public async Task<DeletedCardResponse> Handle(DeleteCardCommand request, CancellationToken cancellationToken)
        {
            Card? card = await _cardRepository.GetAsync(predicate: c => c.Id == request.Id, cancellationToken: cancellationToken);
            await _cardBusinessRules.CardShouldExistWhenSelected(card);

            await _cardRepository.DeleteAsync(card!);

            DeletedCardResponse response = _mapper.Map<DeletedCardResponse>(card);
            return response;
        }
    }
}