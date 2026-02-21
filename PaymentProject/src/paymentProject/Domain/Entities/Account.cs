using NArchitecture.Core.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class Account:Entity<Guid>
{
    public Guid? RealPersonId { get; set; }
    public Guid? LegalPersonId { get; set; }
    public Guid BranchId { get; set; }
    public string AccountNumber { get; set; }
    public string IBAN { get; set; }
    public string Currency { get; set; }
    public decimal AccountAmount { get; set; }
    public string Country { get; set; }
    public DateTime AccountOpenDate { get; set; }
    public ICollection<Card> Cards { get; set; }
    public Branch Branch { get; set; }
    public RealPerson? RealPerson { get; set; }
    public LegalPerson? LegalPerson { get; set; }
    //public ICollection<Branch> Branches { get; set; }

    //public ICollection<RealPerson>? RealPersons { get; set; }
    //public ICollection<LegalPerson>? LegalPersons { get; set; }

}
