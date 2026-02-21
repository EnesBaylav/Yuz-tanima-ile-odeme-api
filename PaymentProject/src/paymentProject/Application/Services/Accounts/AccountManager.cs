using Application.Features.Accounts.Rules;
using Application.Services.Repositories;
using NArchitecture.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;
using System.Security.Principal;

namespace Application.Services.Accounts;

public class AccountManager : IAccountService
{
    private readonly IAccountRepository _accountRepository;
    private readonly AccountBusinessRules _accountBusinessRules;
    private readonly IBankRepository _bankRepository;
    private readonly IBranchRepository _branchRepository;

    public AccountManager(IAccountRepository accountRepository, AccountBusinessRules accountBusinessRules, IBankRepository bankRepository, IBranchRepository branchRepository )
    {
        _accountRepository = accountRepository;
        _accountBusinessRules = accountBusinessRules;
        _bankRepository = bankRepository;
        _branchRepository = branchRepository;
    }

    public async Task<Account?> GetAsync(
        Expression<Func<Account, bool>> predicate,
        Func<IQueryable<Account>, IIncludableQueryable<Account, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        Account? account = await _accountRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return account;
    }

    public async Task<IPaginate<Account>?> GetListAsync(
        Expression<Func<Account, bool>>? predicate = null,
        Func<IQueryable<Account>, IOrderedQueryable<Account>>? orderBy = null,
        Func<IQueryable<Account>, IIncludableQueryable<Account, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<Account> accountList = await _accountRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return accountList;
    }

    public async Task<Account> AddAsync(Account account)
    {
        Account addedAccount = await _accountRepository.AddAsync(account);

        return addedAccount;
    }

    public async Task<Account> UpdateAsync(Account account)
    {
        Account updatedAccount = await _accountRepository.UpdateAsync(account);

        return updatedAccount;
    }

    public async Task<Account> DeleteAsync(Account account, bool permanent = false)
    {
        Account deletedAccount = await _accountRepository.DeleteAsync(account);

        return deletedAccount;
    }
    public async Task<Account> CreateIBAN(Account account)
    {
        var branch = await _branchRepository.GetAsync(Br => Br.Id == account.BranchId);
        var bank = await _bankRepository.GetAsync(b => b.Id == branch.BankId);
        //var account1 = await _accountRepository.GetAsync(a=>a.AccountNumber ==account.AccountNumber);
        if (account.IBAN == null)
        {  
            if (account.AccountNumber == null)
            {
                account.AccountNumber = RandomAccountNumber();
                var account1 = await _accountRepository.GetAsync(a => a.AccountNumber == account.AccountNumber);
                while (account1 != null)
                {

                    account.AccountNumber = RandomAccountNumber();
                }

            }

            string IBAN = account.Country.ToUpper() + await Control(account) + EditedBank(bank.BankNumber) + "0" + EditedBranch(branch.BranchNumber) + account.AccountNumber;
            //while (Mod97(Edited(IBAN)) != 1)
            //{
            //    account.AccountNumber = RandomAccountNumber();
            //    IBAN = account.Country.ToUpper() + await Control(account) + EditedBank(bank.BankNumber) + "0" + EditedBranch(branch.BranchNumber) + account.AccountNumber;
            //}
            account.IBAN = IBAN;
        }
        //string IBAN =  realPerson.Country.ToUpper() + Control(realPerson) + realPerson.BankNumber + "0" + realPerson.BranchNumber + realPerson.AccountNumber;
        //realPerson.ÝBAN = IBAN;

        return account;
    }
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
            int numberValue = number - '0';
            remainder = (remainder * 10 + numberValue) % 97;

        }
        return remainder;
    }
    public string Converted(Account account)
    {
        string okey = "";
        foreach (var character in account.Country.ToUpper())
        {
            if (character == 'T')
            {
                string ok1 = "29";
                okey = okey + ok1;

            }
            if (character == 'R')
            {
                string ok2 = "27";
                okey = okey + ok2;
            }
        }

        return okey;
    }
    public async Task<string> Control(Account account)
    {
        var branch = await _branchRepository.GetAsync(Br => Br.Id == account.BranchId);
        var bank = await _bankRepository.GetAsync(b=>b.Id== branch.BankId);
        int result = Mod97((bank.BankNumber + "0" + branch.BranchNumber + account.AccountNumber + Converted(account) + "00").ToString());
        int total = 98 - result;
        if (total < 10)
        {
            string full = "0" + total.ToString();
        }
        string complete = total.ToString();
        return complete;
    }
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
    public string Edited(string iban)
    {

        int i = 0;
        string numbers = "";
        string iban1 = "";
        string country = "";
        string code = "";
        foreach (var number in iban)
        {
            if (i <= 1)
            {

                country = country + Converted1(number);
            }
            if (i > 1 && i < 4)
            {
                numbers = numbers + number;
            }

            if (i >= 4)
            {
                iban1 = iban1 + number;
            }
            i++;
        }
        code = iban1 + country + numbers;
        return code;
    }
    public string Converted1(char number)
    {

        if (number == 'T')
        {
            string country1 = "29";
            return country1;
        }
        if (number == 'R')
        {
            string country2 = "27";
            return country2;
        }
        if (number == 'A')
        {
            string country2 = "10";
            return country2;
        }
        if (number == 'Z')
        {
            string country2 = "35";
            return country2;
        }
        return "";
    }
}
