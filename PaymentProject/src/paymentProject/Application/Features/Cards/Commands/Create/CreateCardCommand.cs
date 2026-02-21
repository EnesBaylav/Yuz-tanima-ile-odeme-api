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

namespace Application.Features.Cards.Commands.Create;

public class CreateCardCommand : IRequest<CreatedCardResponse>,ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public required Guid AccountId { get; set; }
    public required string CardHolderName { get; set; }
    public required string BankName { get; set; }
    public required string CardType { get; set; }
    public required string CardNumber { get; set; }
    public required string CardCVV { get; set; }
    public required string ExpirationDate { get; set; }
    public required string CardPassword { get; set; }
    public required string IBAN { get; set; }
    public required decimal? CreditLimit { get; set; }
    public required decimal DailyTransactionLimit { get; set; }
    public required string PaymentType { get; set; }
    public required string BankBINNumber { get; set; }

    public string[] Roles => [Admin, Write, CardsOperationClaims.Create];

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetCards"];

    public class CreateCardCommandHandler : IRequestHandler<CreateCardCommand, CreatedCardResponse>
    {
        private readonly IMapper _mapper;
        private readonly ICardRepository _cardRepository;
        private readonly CardBusinessRules _cardBusinessRules;

        public CreateCardCommandHandler(IMapper mapper, ICardRepository cardRepository,
                                         CardBusinessRules cardBusinessRules)
        {
            _mapper = mapper;
            _cardRepository = cardRepository;
            _cardBusinessRules = cardBusinessRules;
        }

        public async Task<CreatedCardResponse> Handle(CreateCardCommand request, CancellationToken cancellationToken)
        {
            Card card = _mapper.Map<Card>(request);

            await _cardRepository.AddAsync(card);

            CreatedCardResponse response = _mapper.Map<CreatedCardResponse>(card);
            return response;
        }
    }
}