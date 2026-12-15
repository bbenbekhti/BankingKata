using BankingKata.Exceptions;
using BankingKata.Interfaces;
using BankingKata.Models;
using BankingKata.Services;
using Moq;
using Xunit;

namespace BankingDataTest
{
    public class BankAccountTest
    {
        private readonly Mock<IPrinterBankStatement> _printerMock;
        private readonly BankAccount _bankAccount;

        public BankAccountTest()
        {
            _printerMock = new Mock<IPrinterBankStatement>();
            _bankAccount = new BankAccount(_printerMock.Object);
        }

        [Fact]
        public void BankAccountTest_InitialiseBankAccount()
        {
            Assert.Equal(0, _bankAccount.Balance);
        }

        [Fact]
        public void BankAccountTest_Credit()
        {
            decimal amount = 100;
            _bankAccount.Credit(amount);
            Assert.Equal(100, _bankAccount.Balance);
        }

        [Fact]
        public void BankAccountTest_Debit()
        {
            _bankAccount.Credit(200);
            _bankAccount.Debit(50);
            Assert.Equal(150, _bankAccount.Balance);
        }

        [Fact]
        public void BankAccountTest_DebitNegativeBalance()
        {
            _bankAccount.Credit(100);
            Assert.Throws<BankTransactionException>(() => _bankAccount.Debit(150));
            Assert.Equal(100, _bankAccount.Balance);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        public void BankAccountTest_CreditAmountEqualZero(decimal amount)
        {
            Assert.Throws<BankTransactionException>(() => _bankAccount.Credit(amount));
            Assert.Equal(0, _bankAccount.Balance);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-10)]
        public void BankAccountTest_DebitWithAmountNotPositive(decimal amount)
        {
            _bankAccount.Credit(100);

            Assert.Throws<BankTransactionException>(() => _bankAccount.Debit(amount));
            Assert.Equal(100, _bankAccount.Balance);
        }

        [Fact]
        public void BankAccountTest_PrintBankStatement()
        {
            _bankAccount.Credit(200);
            _bankAccount.Credit(150);
            _bankAccount.Debit(200);

            _printerMock.Verify(p => p.Print(It.IsAny<IList<BankTransaction>>()), Times.Exactly(3));
        }       

        [Fact]
        public void BankAccountTest_PrintBankStatementNever()
        {
            Assert.Throws<BankTransactionException>(() => _bankAccount.Debit(0));
            _printerMock.Verify(p => p.Print(It.IsAny<IList<BankTransaction>>()), Times.Never);
        }
    }
}