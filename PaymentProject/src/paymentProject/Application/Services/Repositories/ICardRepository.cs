using Application.Features.Accounts.Dtos;
using Application.Features.Cards.Dtos;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using NArchitecture.Core.Persistence.Repositories;
using System.Linq.Expressions;

namespace Application.Services.Repositories;

public interface ICardRepository : IAsyncRepository<Card, Guid>, IRepository<Card, Guid>
{
    Task<CardDto> Get1Async(Expression<Func<CardDto, bool>> predicate, Func<IQueryable<CardDto>, IIncludableQueryable<CardDto, object>>? include = null, bool withDeleted = false, bool enableTracking = true, CancellationToken cancellationToken = default(CancellationToken));
    CardDto Get1(Expression<Func<CardDto, bool>> predicate, Func<IQueryable<CardDto>, IIncludableQueryable<CardDto, object>>? include = null, bool withDeleted = false, bool enableTracking = true);

    List<Card> GetCard();
}