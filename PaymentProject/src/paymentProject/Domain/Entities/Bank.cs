using NArchitecture.Core.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class Bank : Entity<Guid>
{
    public string BankName { get; set; }
    public string BankAdress { get; set; }
    public string BankNumber { get; set; }
    //public Branch Branch { get; set; }
    public ICollection<Branch> Branches { get; set; }

}
