using BankingKata.Models;

namespace BankingKata.Interfaces
{
    public interface IPrinterBankStatement
    {
        public void Print(IList<BankTransaction> transactions);
    }
}