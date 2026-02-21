using Application.Features.RealPersons.Rules;
using Application.Services.Repositories;
using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.RealPersons;

public class RealPersonManager : IRealPersonService
{
    private readonly IRealPersonRepository _realPersonRepository;
    private readonly RealPersonBusinessRules _realPersonBusinessRules;

    public RealPersonManager(IRealPersonRepository realPersonRepository, RealPersonBusinessRules realPersonBusinessRules)
    {
        _realPersonRepository = realPersonRepository;
        _realPersonBusinessRules = realPersonBusinessRules;
    }

    public async Task<RealPerson?> GetAsync(
        Expression<Func<RealPerson, bool>> predicate,
        Func<IQueryable<RealPerson>, IIncludableQueryable<RealPerson, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        RealPerson? realPerson = await _realPersonRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return realPerson;
    }

    public async Task<IPaginate<RealPerson>?> GetListAsync(
        Expression<Func<RealPerson, bool>>? predicate = null,
        Func<IQueryable<RealPerson>, IOrderedQueryable<RealPerson>>? orderBy = null,
        Func<IQueryable<RealPerson>, IIncludableQueryable<RealPerson, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<RealPerson> realPersonList = await _realPersonRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return realPersonList;
    }

    public async Task<RealPerson> AddAsync(RealPerson realPerson)
    {
        RealPerson addedRealPerson = await _realPersonRepository.AddAsync(realPerson);

        return addedRealPerson;
    }

    public async Task<RealPerson> UpdateAsync(RealPerson realPerson)
    {
        RealPerson updatedRealPerson = await _realPersonRepository.UpdateAsync(realPerson);

        return updatedRealPerson;
    }

    public async Task<RealPerson> DeleteAsync(RealPerson realPerson, bool permanent = false)
    {
        RealPerson deletedRealPerson = await _realPersonRepository.DeleteAsync(realPerson);

        return deletedRealPerson;
    }

    //public RealPerson CreateIBAN(RealPerson realPerson)
    //{
    //    if (realPerson.ÝBAN == null)
    //    {
    //        if (realPerson.AccountNumber == null)
    //        {
    //            realPerson.AccountNumber = RandomAccountNumber();
    //        }

    //        string IBAN = realPerson.Country.ToUpper() + Control(realPerson) + EditedBank(realPerson.BankNumber) + "0" + EditedBranch(realPerson.BranchNumber) + realPerson.AccountNumber;
    //        realPerson.ÝBAN = IBAN;
    //    }
    //    //string IBAN =  realPerson.Country.ToUpper() + Control(realPerson) + realPerson.BankNumber + "0" + realPerson.BranchNumber + realPerson.AccountNumber;
    //    //realPerson.ÝBAN = IBAN;
        
    //    return realPerson;
    //}
    public string EditedBank(string bankcode)
    {
        string banknumber = "";
        string control = "";
        while (control.Length < (5 - bankcode.Length))
        {
            control = control + "0";

        }
        banknumber = control + bankcode;
        return banknumber;
    }
    public string EditedBranch(string branchcode)
    {
        string branchnumber = "";
        string control = "";
        while (control.Length < (4 - branchcode.Length))
        {
            control = control + "0";

        }
        branchnumber = control + branchcode;
        return branchnumber;
    }

    public int Mod97(string iban)
    {
        int remainder = 0;
        foreach (char number in iban)
        {
            int numberValue= number - '0';
            remainder = (remainder * 10 + numberValue) % 97;

        }
        return remainder;
    }

    //public string Converted(RealPerson realPerson)
    //{
    //    string okey = "";
    //    foreach (var character in realPerson.Country.ToUpper())
    //    {
    //        if (character == 'T')
    //        {
    //            string ok1 = "29";
    //            okey = okey + ok1;

    //        }
    //        if (character == 'R')
    //        {
    //            string ok2 = "27";
    //            okey = okey + ok2;
    //        }
    //    }

    //    return okey;
    //}

    //public string Control(RealPerson realPerson)
    //{
    //    int result = Mod97((realPerson.BankNumber + "0" + realPerson.BranchNumber + realPerson.AccountNumber + Converted(realPerson) + "00").ToString());
    //    int total = 98 - result;
    //    if (total < 10)
    //    {
    //        string full = "0" + total.ToString();
    //    }
    //    string complete = total.ToString();
    //    return complete;
    //}
    public string RandomAccountNumber()
    {
        Random random = new Random();
        string accountNumber = "";

        for (int i = 0; i < 12; i++)
        {
            int digit = random.Next(0, 10);
            accountNumber = accountNumber + digit;
        }
        return accountNumber;
    }

    public RealPerson CreateIBAN(RealPerson realPerson)
    {
        throw new NotImplementedException();
    }
}
