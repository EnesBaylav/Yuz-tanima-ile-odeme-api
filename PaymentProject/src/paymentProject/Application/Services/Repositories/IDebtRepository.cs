using Application.Features.Cards.Dtos;
using Application.Features.Debts.Dtos;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using NArchitecture.Core.Persistence.Repositories;
using System.Linq.Expressions;

namespace Application.Services.Repositories;

public interface IDebtRepository : IAsyncRepository<Debt, Guid>, IRepository<Debt, Guid>
{
    Task<DebtDto> Get1Async(Expression<Func<DebtDto, bool>> predicate, Func<IQueryable<DebtDto>, IIncludableQueryable<DebtDto, object>>? include = null, bool withDeleted = false, bool enableTracking = true, CancellationToken cancellationToken = default(CancellationToken));
    DebtDto Get1(Expression<Func<DebtDto, bool>> predicate, Func<IQueryable<DebtDto>, IIncludableQueryable<DebtDto, object>>? include = null, bool withDeleted = false, bool enableTracking = true);
}
