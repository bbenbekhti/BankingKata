using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingKata.Models
{
    public class BankTransaction
    {
        public DateTime DateTransaction { get; set; }
        public decimal Amount { get; set; }
        public decimal Balance { get; set; }
    }
}
