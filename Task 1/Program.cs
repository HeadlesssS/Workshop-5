namespace Task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create a BankAccount object
            BankAccount myAcc = new BankAccount("1234567898", 1000);

            // Display account number
            Console.WriteLine("Account Number: " + myAcc.AccountNumber);

            // Deposit money
            myAcc.Deposit(100);

            // Withdraw money
            myAcc.Withdraw(200);

            // Print remaining balance
            Console.WriteLine("Remaining Balance: " + myAcc.Balance);
        }
    }
}
