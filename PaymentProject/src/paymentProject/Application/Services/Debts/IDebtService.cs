using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.Debts;

public interface IDebtService
{
    Task<Debt?> GetAsync(
        Expression<Func<Debt, bool>> predicate,
        Func<IQueryable<Debt>, IIncludableQueryable<Debt, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<IPaginate<Debt>?> GetListAsync(
        Expression<Func<Debt, bool>>? predicate = null,
        Func<IQueryable<Debt>, IOrderedQueryable<Debt>>? orderBy = null,
        Func<IQueryable<Debt>, IIncludableQueryable<Debt, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<Debt> AddAsync(Debt debt);
    Task<Debt> UpdateAsync(Debt debt);
    Task<Debt> DeleteAsync(Debt debt, bool permanent = false);
}
