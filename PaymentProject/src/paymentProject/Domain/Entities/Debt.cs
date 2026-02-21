using NArchitecture.Core.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class Debt : Entity<Guid>
{
    public Guid CardId { get; set; }
    public decimal CreditDebt { get; set; }
    public decimal InterestRate { get; set; }
    public DateTime StatementDate { get; set; }
    public DateTime LastPaymentTime { get; set; }
    public decimal DelayInterest { get; set; }
    public decimal MinimumAmount { get; set; }
    public Boolean IsLastPayment { get; set; }
    public Card Card { get; set; }
}
