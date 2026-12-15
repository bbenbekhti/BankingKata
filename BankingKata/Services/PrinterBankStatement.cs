using BankingKata.Interfaces;
using BankingKata.Models;
using System.Text;

namespace BankingKata.Services
{
    internal sealed class PrinterBankStatement : IPrinterBankStatement
    {
        public void Print(IList<BankTransaction> transactions)
        {
            ArgumentNullException.ThrowIfNull(transactions);

            // Formatage du relevé bancaire         
            StringBuilder statement = new();
            statement.AppendLine("DATE | MONTANT | SOLDE");

            foreach (var transaction in transactions.OrderByDescending(r => r.DateTransaction))
            {
                statement.AppendLine($"{transaction.DateTransaction.ToShortDateString()} | {transaction.Amount} | {transaction.Balance}");
            }

            Console.WriteLine(statement.ToString());
        }
    }
}
