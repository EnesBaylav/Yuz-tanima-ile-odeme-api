using NArchitecture.Core.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class LegalPerson:Entity<Guid>
{
    public string CompanyName { get; set; }
    public string TaxNumber { get; set; }
    public string Adress { get; set; }
    public string Email { get; set; }
    public string Title { get; set; }
    public string Sector { get; set; }
    //public Account Account { get; set; }
    public ICollection<Account> Accounts { get; set; }

}
