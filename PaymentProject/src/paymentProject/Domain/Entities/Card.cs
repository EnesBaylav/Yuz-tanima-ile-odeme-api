using NArchitecture.Core.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class Card : Entity<Guid>
{
    public Guid AccountId { get; set; }
    public string CardHolderName { get; set; }
    public string BankName { get; set; }
    public string CardType { get; set; }
    public string CardNumber { get; set; }
    public string CardCVV { get; set; }
    public string ExpirationDate { get; set; }
    public string CardPassword { get; set; }
    public string IBAN { get; set; }
    public decimal? CreditLimit { get; set; }
    public decimal? DailyTransactionLimit { get; set; }
    public string PaymentType { get; set; }
    public string BankBINNumber { get; set; }
    public Account Account { get; set; }
    public ICollection<Debt> Debts { get; set; }
    public ICollection<Face> Faces { get; set; }

}
