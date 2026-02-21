using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.RealPersons;

public interface IRealPersonService
{
    Task<RealPerson?> GetAsync(
        Expression<Func<RealPerson, bool>> predicate,
        Func<IQueryable<RealPerson>, IIncludableQueryable<RealPerson, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<IPaginate<RealPerson>?> GetListAsync(
        Expression<Func<RealPerson, bool>>? predicate = null,
        Func<IQueryable<RealPerson>, IOrderedQueryable<RealPerson>>? orderBy = null,
        Func<IQueryable<RealPerson>, IIncludableQueryable<RealPerson, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<RealPerson> AddAsync(RealPerson realPerson);
    Task<RealPerson> UpdateAsync(RealPerson realPerson);
    Task<RealPerson> DeleteAsync(RealPerson realPerson, bool permanent = false);
    
}
