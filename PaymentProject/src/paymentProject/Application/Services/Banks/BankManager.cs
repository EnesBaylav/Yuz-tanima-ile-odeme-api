using Application.Features.Banks.Rules;
using Application.Services.Repositories;
using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.Banks;

public class BankManager : IBankService
{
    private readonly IBankRepository _bankRepository;
    private readonly BankBusinessRules _bankBusinessRules;

    public BankManager(IBankRepository bankRepository, BankBusinessRules bankBusinessRules)
    {
        _bankRepository = bankRepository;
        _bankBusinessRules = bankBusinessRules;
    }

    public async Task<Bank?> GetAsync(
        Expression<Func<Bank, bool>> predicate,
        Func<IQueryable<Bank>, IIncludableQueryable<Bank, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        Bank? bank = await _bankRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return bank;
    }

    public async Task<IPaginate<Bank>?> GetListAsync(
        Expression<Func<Bank, bool>>? predicate = null,
        Func<IQueryable<Bank>, IOrderedQueryable<Bank>>? orderBy = null,
        Func<IQueryable<Bank>, IIncludableQueryable<Bank, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<Bank> bankList = await _bankRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return bankList;
    }

    public async Task<Bank> AddAsync(Bank bank)
    {
        Bank addedBank = await _bankRepository.AddAsync(bank);

        return addedBank;
    }

    public async Task<Bank> UpdateAsync(Bank bank)
    {
        Bank updatedBank = await _bankRepository.UpdateAsync(bank);

        return updatedBank;
    }

    public async Task<Bank> DeleteAsync(Bank bank, bool permanent = false)
    {
        Bank deletedBank = await _bankRepository.DeleteAsync(bank);

        return deletedBank;
    }
}
