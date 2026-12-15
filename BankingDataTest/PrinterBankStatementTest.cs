using BankingKata.Exceptions;
using BankingKata.Interfaces;
using BankingKata.Models;
using BankingKata.Services;
using Xunit;

namespace BankingDataTest
{
    public class PrinterBankStatementTest
    {
        private readonly IPrinterBankStatement _printer;
        public PrinterBankStatementTest()
        {
            _printer = new PrinterBankStatement();
        }

        [Fact]
        public void PrinterBankStatementTest_Print()
        {
            IList<BankTransaction> transactions = GetTransactions(5).ToList();
            _printer.Print(transactions);
        }

        [Fact]
        public void PrinterBankStatementTest_PrintNullTransaction()
        {
            IList<BankTransaction> transactions = default!;
            Assert.Throws<ArgumentNullException>(() => _printer.Print(transactions));
        }

        [Fact]
        public void PrinterBankStatementTest_PrintEmptyTransaction()
        {
            List<BankTransaction> transactions = new();
            _printer.Print(transactions);
        }

        private IEnumerable<BankTransaction> GetTransactions(int total)
        {
            DateTime date = DateTime.Now;
            for (int i = 1; i < total; i++)
            {
                yield return (new BankTransaction() { DateTransaction = date.AddDays(1), Amount = 100, Balance = 100 * i });
            }
        }

    }
}