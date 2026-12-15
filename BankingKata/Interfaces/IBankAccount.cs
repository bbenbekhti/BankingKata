namespace BankingKata.Interfaces
{
    public interface IBankAccount
    {
        public void Credit(decimal amount);
        public void Debit(decimal amount);
        public void PrintBankStatement();
    }
}
