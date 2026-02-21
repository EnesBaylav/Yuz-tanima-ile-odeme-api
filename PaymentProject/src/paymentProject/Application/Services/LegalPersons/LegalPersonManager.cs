using Application.Features.LegalPersons.Rules;
using Application.Services.Repositories;
using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.LegalPersons;

public class LegalPersonManager : ILegalPersonService
{
    private readonly ILegalPersonRepository _legalPersonRepository;
    private readonly LegalPersonBusinessRules _legalPersonBusinessRules;

    public LegalPersonManager(ILegalPersonRepository legalPersonRepository, LegalPersonBusinessRules legalPersonBusinessRules)
    {
        _legalPersonRepository = legalPersonRepository;
        _legalPersonBusinessRules = legalPersonBusinessRules;
    }

    public async Task<LegalPerson?> GetAsync(
        Expression<Func<LegalPerson, bool>> predicate,
        Func<IQueryable<LegalPerson>, IIncludableQueryable<LegalPerson, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        LegalPerson? legalPerson = await _legalPersonRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return legalPerson;
    }

    public async Task<IPaginate<LegalPerson>?> GetListAsync(
        Expression<Func<LegalPerson, bool>>? predicate = null,
        Func<IQueryable<LegalPerson>, IOrderedQueryable<LegalPerson>>? orderBy = null,
        Func<IQueryable<LegalPerson>, IIncludableQueryable<LegalPerson, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<LegalPerson> legalPersonList = await _legalPersonRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return legalPersonList;
    }

    public async Task<LegalPerson> AddAsync(LegalPerson legalPerson)
    {
        LegalPerson addedLegalPerson = await _legalPersonRepository.AddAsync(legalPerson);

        return addedLegalPerson;
    }

    public async Task<LegalPerson> UpdateAsync(LegalPerson legalPerson)
    {
        LegalPerson updatedLegalPerson = await _legalPersonRepository.UpdateAsync(legalPerson);

        return updatedLegalPerson;
    }

    public async Task<LegalPerson> DeleteAsync(LegalPerson legalPerson, bool permanent = false)
    {
        LegalPerson deletedLegalPerson = await _legalPersonRepository.DeleteAsync(legalPerson);

        return deletedLegalPerson;
    }
}
