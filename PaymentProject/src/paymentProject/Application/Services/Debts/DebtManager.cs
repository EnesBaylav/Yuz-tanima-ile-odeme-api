using Application.Features.Debts.Rules;
using Application.Services.Repositories;
using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.Debts;

public class DebtManager : IDebtService
{
    private readonly IDebtRepository _debtRepository;
    private readonly DebtBusinessRules _debtBusinessRules;

    public DebtManager(IDebtRepository debtRepository, DebtBusinessRules debtBusinessRules)
    {
        _debtRepository = debtRepository;
        _debtBusinessRules = debtBusinessRules;
    }

    public async Task<Debt?> GetAsync(
        Expression<Func<Debt, bool>> predicate,
        Func<IQueryable<Debt>, IIncludableQueryable<Debt, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        Debt? debt = await _debtRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return debt;
    }

    public async Task<IPaginate<Debt>?> GetListAsync(
        Expression<Func<Debt, bool>>? predicate = null,
        Func<IQueryable<Debt>, IOrderedQueryable<Debt>>? orderBy = null,
        Func<IQueryable<Debt>, IIncludableQueryable<Debt, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<Debt> debtList = await _debtRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return debtList;
    }

    public async Task<Debt> AddAsync(Debt debt)
    {
        Debt addedDebt = await _debtRepository.AddAsync(debt);

        return addedDebt;
    }

    public async Task<Debt> UpdateAsync(Debt debt)
    {
        Debt updatedDebt = await _debtRepository.UpdateAsync(debt);

        return updatedDebt;
    }

    public async Task<Debt> DeleteAsync(Debt debt, bool permanent = false)
    {
        Debt deletedDebt = await _debtRepository.DeleteAsync(debt);

        return deletedDebt;
    }
}
