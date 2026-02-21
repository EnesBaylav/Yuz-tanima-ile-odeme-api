using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.Banks;

public interface IBankService
{
    Task<Bank?> GetAsync(
        Expression<Func<Bank, bool>> predicate,
        Func<IQueryable<Bank>, IIncludableQueryable<Bank, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<IPaginate<Bank>?> GetListAsync(
        Expression<Func<Bank, bool>>? predicate = null,
        Func<IQueryable<Bank>, IOrderedQueryable<Bank>>? orderBy = null,
        Func<IQueryable<Bank>, IIncludableQueryable<Bank, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<Bank> AddAsync(Bank bank);
    Task<Bank> UpdateAsync(Bank bank);
    Task<Bank> DeleteAsync(Bank bank, bool permanent = false);
}
