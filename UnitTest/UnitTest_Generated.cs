using Xunit;
using System;

namespace TestProject1
{
    public class BankAccountTests
    {
        private readonly BankAccount _account;

        public BankAccountTests()
        {
            _account = new BankAccount(50);
        }

        [Fact]
        public void DepositTest()
        {
            _account.Deposit(10);
            Assert.Equal(60, _account.GetBalance());
        }

        [Fact]
        public void WithdrawTest()
        {
            _account.Withdraw(20);
            Assert.Equal(30, _account.GetBalance()); // 50 - 20 = 30
        }

        [Fact]
        public void GetBalanceTest()
        {
            Assert.Equal(50, _account.GetBalance());
        }

        [Fact]
        public void TransferTest()
        {
            var target = new BankAccount();
            _account.Transfer(target, 10);
            Assert.Equal(40, _account.GetBalance());
            Assert.Equal(10, target.GetBalance());
        }

        [Fact]
        public void NegativeInitialBalanceTest()
        {
            Assert.Throws<ArgumentException>(() => new BankAccount(-5));
        }

        [Fact]
        public void WithdrawNegativeTest()
        {
            Assert.Throws<ArgumentException>(() => _account.Withdraw(-10));
        }

        [Fact]
        public void WithdrawInsufficientFundsTest()
        {
            Assert.Throws<InvalidOperationException>(() => _account.Withdraw(100)); // 100 > 50
        }
    }
}
