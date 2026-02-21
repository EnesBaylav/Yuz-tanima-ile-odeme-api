using Application.Features.Cards.Dtos;
using Application.Features.Debts.Dtos;
using Application.Services.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;
using System.Linq.Expressions;

namespace Persistence.Repositories;

public class DebtRepository : EfRepositoryBase<Debt, Guid, BaseDbContext>, IDebtRepository
{
    public DebtRepository(BaseDbContext context) : base(context)
    {
    }

    public DebtDto Get1(Expression<Func<DebtDto, bool>> predicate, Func<IQueryable<DebtDto>, IIncludableQueryable<DebtDto, object>>? include = null, bool withDeleted = false, bool enableTracking = true)
    {
        IQueryable<DebtDto> queryable = from d in Context.Debts
                                        join c in Context.Cards on d.CardId equals c.Id
                                        join a in Context.Accounts on c.AccountId equals a.Id
                                        join r in Context.RealPersons on a.RealPersonId equals r.Id into realPersonGroup
                                        from r in realPersonGroup.DefaultIfEmpty()
                                        join l in Context.LegalPersons on a.LegalPersonId equals l.Id into legalPersonGroup
                                        from l in legalPersonGroup.DefaultIfEmpty()
                                        join b in Context.Branches on a.BranchId equals b.Id
                                        join k in Context.Banks on b.BankId equals k.Id
                                        select new DebtDto
                                        {
                                            CreditDebt=d.CreditDebt,DelayInterest=d.DelayInterest,InterestRate=d.InterestRate,IsLastPayment=d.IsLastPayment,StatementDate=d.StatementDate,LastPaymentTime=d.LastPaymentTime,MinimumAmount=d.MinimumAmount,
                                            CardHolderName = c.CardHolderName,CardType = c.CardType,CardNumber = c.CardNumber,CardCVV = c.CardCVV,CardPassword = c.CardPassword,CreditLimit = c.CreditLimit,ExpirationDate = c.ExpirationDate,PaymentType = c.PaymentType,BankBINNumber = c.BankBINNumber,DailyTransactionLimit = c.DailyTransactionLimit,
                                            RealAccountId = r.Id,LastName = r.LastName,FirstName = r.FirstName,IdentityNumber = r.IdentityNumber,PhoneNumber = r.PhoneNumber,RealPersonAdress = r.Adress,RealPersonEmail = r.Email,BirthDate = r.BirthDate,
                                            LegalAccountId = l.Id,CompanyName = l.CompanyName,TaxNumber = l.TaxNumber,Title = l.Title,Sector = l.Sector,LegalPersonAdress = l.Adress,LegalPersonEmail = l.Email,
                                            BranchName = b.BranchName,BranchAdress = b.BranchAdress,BranchNumber = b.BranchNumber,
                                            AccountNumber = a.AccountNumber,IBAN = a.IBAN,Currency = a.Currency,AccountAmount = a.AccountAmount,Country = a.Country,AccountOpenDate = a.AccountOpenDate,
                                            BankName = k.BankName,BankAdress = k.BankAdress,BankNumber = k.BankNumber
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

    public async Task<DebtDto> Get1Async(Expression<Func<DebtDto, bool>> predicate, Func<IQueryable<DebtDto>, IIncludableQueryable<DebtDto, object>>? include = null, bool withDeleted = false, bool enableTracking = true, CancellationToken cancellationToken = default)
    {
        IQueryable<DebtDto> queryable = from d in Context.Debts
                                        join c in Context.Cards on d.CardId equals c.Id
                                        join a in Context.Accounts on c.AccountId equals a.Id
                                        join r in Context.RealPersons on a.RealPersonId equals r.Id into realPersonGroup
                                        from r in realPersonGroup.DefaultIfEmpty()
                                        join l in Context.LegalPersons on a.LegalPersonId equals l.Id into legalPersonGroup
                                        from l in legalPersonGroup.DefaultIfEmpty()
                                        join b in Context.Branches on a.BranchId equals b.Id
                                        join k in Context.Banks on b.BankId equals k.Id
                                        select new DebtDto
                                        {
                                            CreditDebt = d.CreditDebt,DelayInterest = d.DelayInterest,InterestRate = d.InterestRate,IsLastPayment = d.IsLastPayment,StatementDate = d.StatementDate,LastPaymentTime = d.LastPaymentTime,MinimumAmount = d.MinimumAmount,
                                            CardHolderName = c.CardHolderName,CardType = c.CardType,CardNumber = c.CardNumber,CardCVV = c.CardCVV,CardPassword = c.CardPassword,CreditLimit = c.CreditLimit,ExpirationDate = c.ExpirationDate,PaymentType = c.PaymentType,BankBINNumber = c.BankBINNumber,DailyTransactionLimit = c.DailyTransactionLimit,
                                            RealAccountId = r.Id,LastName = r.LastName,FirstName = r.FirstName,IdentityNumber = r.IdentityNumber,PhoneNumber = r.PhoneNumber,RealPersonAdress = r.Adress,RealPersonEmail = r.Email,BirthDate = r.BirthDate,
                                            LegalAccountId = l.Id,CompanyName = l.CompanyName,TaxNumber = l.TaxNumber,Title = l.Title,Sector = l.Sector,LegalPersonAdress = l.Adress,LegalPersonEmail = l.Email,
                                            BranchName = b.BranchName,BranchAdress = b.BranchAdress,BranchNumber = b.BranchNumber,
                                            AccountNumber = a.AccountNumber,IBAN = a.IBAN,Currency = a.Currency,AccountAmount = a.AccountAmount,Country = a.Country,AccountOpenDate = a.AccountOpenDate,
                                            BankName = k.BankName,BankAdress = k.BankAdress,BankNumber = k.BankNumber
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