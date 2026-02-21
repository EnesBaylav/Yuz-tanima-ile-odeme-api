using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.LegalPersons;

public interface ILegalPersonService
{
    Task<LegalPerson?> GetAsync(
        Expression<Func<LegalPerson, bool>> predicate,
        Func<IQueryable<LegalPerson>, IIncludableQueryable<LegalPerson, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<IPaginate<LegalPerson>?> GetListAsync(
        Expression<Func<LegalPerson, bool>>? predicate = null,
        Func<IQueryable<LegalPerson>, IOrderedQueryable<LegalPerson>>? orderBy = null,
        Func<IQueryable<LegalPerson>, IIncludableQueryable<LegalPerson, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<LegalPerson> AddAsync(LegalPerson legalPerson);
    Task<LegalPerson> UpdateAsync(LegalPerson legalPerson);
    Task<LegalPerson> DeleteAsync(LegalPerson legalPerson, bool permanent = false);
}
