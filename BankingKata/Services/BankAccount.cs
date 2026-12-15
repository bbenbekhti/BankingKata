using BankingKata.Exceptions;
using BankingKata.Interfaces;
using BankingKata.Models;

namespace BankingKata.Services
{
    internal class BankAccount : IBankAccount
    {
        private readonly IPrinterBankStatement _printerBankStatement;
        private readonly List<BankTransaction> _bankTransactions = new();

        public decimal Balance { get; private set; }
        
        /// <summary>
        /// Initialise une nouvelle instance de la classe BankAccount
        /// </summary>
        /// <param name="printerBankStatement"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public BankAccount(IPrinterBankStatement printerBankStatement)
        {
            _printerBankStatement = printerBankStatement ?? throw new ArgumentNullException(nameof(printerBankStatement));
        }

        /// <summary>
        /// Déposer de l'argent sur un compte
        /// </summary>
        /// <param name="amount"></param>
        public void Credit(decimal amount)
        {
            if (amount <= 0)
                throw new BankTransactionException("Le montant doit être positif.");

            Balance += amount;

            AddTransaction(amount);
        }

        /// <summary>
        /// Retirer de l'argent d'un compte
        /// </summary>
        /// <param name="amount"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void Debit(decimal amount)
        {
            if (amount <= 0)
                throw new BankTransactionException("Le montant doit être positif.");

            if (Balance - amount < 0)
                throw new BankTransactionException("Découvert non autorisé");

            Balance -= amount;

            AddTransaction(amount);
        }


        /// <summary>
        /// Imprimer un relevé bancaire
        /// </summary>
        public void PrintBankStatement()
        {
            _printerBankStatement.Print(_bankTransactions);
        }

        /// <summary>
        /// Gestion des transactions
        /// </summary>
        /// <param name="amount"></param>
        private void AddTransaction(decimal amount)
        {
            BankTransaction transaction = new()
            {
                DateTransaction = DateTime.Now,
                Amount = amount,
                Balance = Balance
            };

            _bankTransactions.Add(transaction);

            PrintBankStatement();
        }
    }
}
