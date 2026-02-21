using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.Cards;

public interface ICardService
{
    Task<Card?> GetAsync(
        Expression<Func<Card, bool>> predicate,
        Func<IQueryable<Card>, IIncludableQueryable<Card, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<IPaginate<Card>?> GetListAsync(
        Expression<Func<Card, bool>>? predicate = null,
        Func<IQueryable<Card>, IOrderedQueryable<Card>>? orderBy = null,
        Func<IQueryable<Card>, IIncludableQueryable<Card, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<Card> AddAsync(Card card);
    Task<Card> UpdateAsync(Card card);
    Task<Card> DeleteAsync(Card card, bool permanent = false);
}
