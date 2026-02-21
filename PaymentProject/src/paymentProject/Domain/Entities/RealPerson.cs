using NArchitecture.Core.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class RealPerson:Entity<Guid>
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string IdentityNumber { get; set; }
    public string PhoneNumber { get; set; }
    public string Adress { get; set; }
    public string Email { get; set; }
    public string BirthDate { get; set; }
    //public Account Account { get; set; }
    public ICollection<Account> Accounts { get; set; }
    public ICollection<Face> Faces { get; set; }
    //public string BankName { get; set; }
    //public string BranchName { get; set; }
    //public DateTime AccountOpenDate { get; set; }
    //public string AccountPassword { get; set; }
    //public string BranchNumber { get; set; }
    //public string BankNumber { get; set; }
    //public string AccountNumber { get; set; }
    //public string? İBAN { get; set; }
    //public string Currency { get; set; }
    //public string Country { get; set; }
    //public decimal AccountAmount { get; set; }
}
