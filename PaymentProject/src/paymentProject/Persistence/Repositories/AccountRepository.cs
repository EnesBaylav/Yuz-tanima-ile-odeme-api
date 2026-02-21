using Application.Features.Accounts.Dtos;
using Application.Services.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;
using System.Linq.Expressions;

namespace Persistence.Repositories;

public class AccountRepository : EfRepositoryBase<Account, Guid, BaseDbContext>, IAccountRepository
{
    public AccountRepository(BaseDbContext context) : base(context)
    {
        

    }

    public AccountDto Get1(Expression<Func<AccountDto, bool>> predicate, Func<IQueryable<AccountDto>, IIncludableQueryable<AccountDto, object>>? include = null, bool withDeleted = false, bool enableTracking = true)
    {
        IQueryable<AccountDto> queryable = from a in Context.Accounts
                                           join r in Context.RealPersons on a.RealPersonId equals r.Id into realPersonGroup
                                           from r in realPersonGroup.DefaultIfEmpty()
                                           join l in Context.LegalPersons on a.LegalPersonId equals l.Id into legalPersonGroup
                                           from l in legalPersonGroup.DefaultIfEmpty()
                                           join b in Context.Branches on a.BranchId equals b.Id
                                           join k in Context.Banks on b.BankId equals k.Id
                                           select new AccountDto
                                           {
                                               RealAccountId = r.Id,
                                               LegalAccountId = l.Id,
                                               FirstName = r.FirstName,
                                               LastName = r.LastName,
                                               IdentityNumber = r.IdentityNumber,
                                               PhoneNumber = r.PhoneNumber,
                                               RealPersonAdress = r.Adress,
                                               RealPersonEmail = r.Email,
                                               BirthDate = r.BirthDate,
                                               CompanyName = l.CompanyName,
                                               TaxNumber = l.TaxNumber,
                                               Title = l.Title,
                                               Sector = l.Sector,
                                               LegalPersonAdress = l.Adress,
                                               LegalPersonEmail = l.Email,
                                               BranchName = b.BranchName,
                                               BranchAdress = b.BranchAdress,
                                               BranchNumber = b.BranchNumber,
                                               AccountNumber = a.AccountNumber,
                                               IBAN = a.IBAN,
                                               Currency = a.Currency,
                                               AccountAmount = a.AccountAmount,
                                               Country = a.Country,
                                               AccountOpenDate = a.AccountOpenDate,
                                               BankName = k.BankName,
                                               BankAdress = k.BankAdress,
                                               BankNumber = k.BankNumber
                                           };
        if (!enableTracking)
        {
            queryable = queryable.AsNoTracking();
        }

        if (include != null)
        {
            queryable = include(queryable);
        }

        if (withDeleted)
        {
            queryable = queryable.IgnoreQueryFilters();
        }

        return queryable.FirstOrDefault(predicate);
    }

    public async Task<AccountDto> Get1Async(Expression<Func<AccountDto, bool>> predicate, Func<IQueryable<AccountDto>, IIncludableQueryable<AccountDto, object>>? include = null, bool withDeleted = false, bool enableTracking = true, CancellationToken cancellationToken = default)
    {
        IQueryable<AccountDto> queryable = from a in Context.Accounts
                                           join r in Context.RealPersons on a.RealPersonId equals r.Id into realPersonGroup
                                           from r in realPersonGroup.DefaultIfEmpty()
                                           join l in Context.LegalPersons on a.LegalPersonId equals l.Id into legalPersonGroup
                                           from l in legalPersonGroup.DefaultIfEmpty()
                                           join b in Context.Branches on a.BranchId equals b.Id
                                           join k in Context.Banks on b.BankId equals k.Id
                                           select new AccountDto
                                           { RealAccountId = r.Id, LegalAccountId = l.Id,
                                               FirstName = r.FirstName, LastName = r.LastName, IdentityNumber = r.IdentityNumber, PhoneNumber = r.PhoneNumber, RealPersonAdress = r.Adress, RealPersonEmail = r.Email, BirthDate = r.BirthDate,
                                               CompanyName = l.CompanyName, TaxNumber = l.TaxNumber, Title = l.Title, Sector = l.Sector, LegalPersonAdress = l.Adress, LegalPersonEmail = l.Email,
                                               BranchName = b.BranchName, BranchAdress = b.BranchAdress, BranchNumber = b.BranchNumber,
                                               AccountNumber = a.AccountNumber, IBAN = a.IBAN, Currency = a.Currency, AccountAmount = a.AccountAmount, Country = a.Country, AccountOpenDate = a.AccountOpenDate,
                                               BankName = k.BankName, BankAdress = k.BankAdress, BankNumber = k.BankNumber
                                           };
        if (!enableTracking)
        {
            queryable = queryable.AsNoTracking();
        }

        if (include != null)
        {
            queryable = include(queryable);
        }

        if (withDeleted)
        {
            queryable = queryable.IgnoreQueryFilters();
        }
        
        return await queryable.FirstOrDefaultAsync(predicate, cancellationToken);
    }
}