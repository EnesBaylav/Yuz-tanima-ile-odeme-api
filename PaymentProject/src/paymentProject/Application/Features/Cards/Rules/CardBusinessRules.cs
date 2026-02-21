using Application.Features.Cards.Constants;
using Application.Services.Repositories;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Domain.Entities;

namespace Application.Features.Cards.Rules;

public class CardBusinessRules : BaseBusinessRules
{
    private readonly ICardRepository _cardRepository;
    private readonly ILocalizationService _localizationService;

    public CardBusinessRules(ICardRepository cardRepository, ILocalizationService localizationService)
    {
        _cardRepository = cardRepository;
        _localizationService = localizationService;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, CardsBusinessMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task CardShouldExistWhenSelected(Card? card)
    {
        if (card == null)
            await throwBusinessException(CardsBusinessMessages.CardNotExists);
    }

    public async Task CardIdShouldExistWhenSelected(Guid id, CancellationToken cancellationToken)
    {
        Card? card = await _cardRepository.GetAsync(
            predicate: c => c.Id == id,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
        await CardShouldExistWhenSelected(card);
    }
}