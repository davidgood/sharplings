namespace sharplings._08_classes;

public class classes4
{
    class BankAccount
    {
        private decimal balance;

        public decimal Balance => balance;

        public void Deposit(decimal amount) => balance += amount;

        // Return false and leave the balance alone if there isn't enough money.
        public bool Withdraw(decimal amount)
        {
            if (amount > balance) return false;
            balance -= amount;
            return true;
        }
    }

    public static void Main()
    {
        var account = new BankAccount();
        account.Deposit(100m);

        // Keep these checks intact.
        Check.True(!account.Withdraw(150m));
        Check.Equal(100m, account.Balance);
        Check.True(account.Withdraw(100m));
        Check.Equal(0m, account.Balance);
    }
}
