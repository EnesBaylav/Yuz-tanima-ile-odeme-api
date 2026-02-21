using NArchitecture.Core.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class Branch:Entity<Guid>
{
    public Guid BankId { get; set; }
    public string BranchName { get; set; }
    public string BranchAdress { get; set; }
    public string BranchNumber { get; set; }
    //public Account Account { get; set; }
    public ICollection<Account> Accounts { get; set; }
    //public ICollection<Bank> Banks { get; set; }
    public Bank Bank { get; set; }


}
