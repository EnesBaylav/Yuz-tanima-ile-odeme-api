using Application.Features.Cards.Rules;
using Application.Services.Repositories;
using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;
using Nest;
using Microsoft.EntityFrameworkCore.Query.Internal;

namespace Application.Services.Cards;

public class CardManager : ICardService
{
    private readonly ICardRepository _cardRepository;
    private readonly CardBusinessRules _cardBusinessRules;

    public CardManager(ICardRepository cardRepository, CardBusinessRules cardBusinessRules)
    {
        _cardRepository = cardRepository;
        _cardBusinessRules = cardBusinessRules;
    }

    public async Task<Card?> GetAsync(
        Expression<Func<Card, bool>> predicate,
        Func<IQueryable<Card>, IIncludableQueryable<Card, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        Card? card = await _cardRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return card;
    }

    public async Task<IPaginate<Card>?> GetListAsync(
        Expression<Func<Card, bool>>? predicate = null,
        Func<IQueryable<Card>, IOrderedQueryable<Card>>? orderBy = null,
        Func<IQueryable<Card>, IIncludableQueryable<Card, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<Card> cardList = await _cardRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return cardList;
    }

    public async Task<Card> AddAsync(Card card)
    {
        Card addedCard = await _cardRepository.AddAsync(card);

        return addedCard;
    }

    public async Task<Card> UpdateAsync(Card card)
    {
        Card updatedCard = await _cardRepository.UpdateAsync(card);

        return updatedCard;
    }

    public async Task<Card> DeleteAsync(Card card, bool permanent = false)
    {
        Card deletedCard = await _cardRepository.DeleteAsync(card);

        return deletedCard;
    }
    public async Task<Card> CreateCardNumber(Card card)
    {
        var cardDTO = await _cardRepository.Get1Async(c=>c.CardNumber==card.CardNumber);
        if (card.CardCVV == null)
        {
            card.CardCVV = RandomCVV();
        }
        if (card.CardNumber == null)
        {
            string CardNumbered = card.PaymentType + cardDTO.CardNumber; 
            card.CardNumber = CardNumbered;
        }
        return card;

    }

    public string RandomCVV()
    {
        Random random = new Random();
        string cvv = "";
        for (int i = 0; i < 3; i++)
        {
            int number1 = random.Next(0, 10);
            cvv = cvv + number1;

        }
        
        return cvv;
    }
}
