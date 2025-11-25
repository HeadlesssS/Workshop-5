public class BankAccount
{
    // Private fields
    private string accountNumber;
    private double balance;

    // Public property with only get
    public string AccountNumber
    {
        get { return accountNumber; }
    }

    // Public property with validation, private set
    public double Balance
    {
        get { return balance; }
        private set
        {
            // Prevent  negative values or 0
            if (value > 0)
            {
                balance = value;
            }
        }
    }

    // Constructor sets accountNumber and starting balance
    public BankAccount(string accountNumber, double openingBalance)
    {
        this.accountNumber = accountNumber;
        // goes through setter validation
        Balance = openingBalance;
    }

    // Deposit method
    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            balance += amount;
        }
        else
        {
            Console.WriteLine("Invalid deposit amount.");
        }
    }

    // Withdraw method
    public void Withdraw(double amount)
    {
        if (amount > 0 && amount <= balance)
        {
            balance -= amount;
        }
        else
        {
            Console.WriteLine("Invalid withdraw amount.");
        }
    }
}