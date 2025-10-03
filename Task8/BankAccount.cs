using System;

namespace Task8;

class BankAccount
{
    public int AccountNumber { get; set; }
    public decimal Balance { get; set; }
    public AccountType Type { get; set; }

    public BankAccount(int accountNumber, decimal balance, AccountType type)
    {
        AccountNumber = accountNumber;
        Balance = balance;
        Type = type;
    }

    public void Withdraw(decimal amount)
    {
        try
        {
            if (amount > Balance)
            {
            System.Console.WriteLine("Недостаточно средств!");
            }

            Balance -= amount;
            Console.WriteLine("Withdrawal successful. New balance: " + Balance);
        }
        catch (InvalidOperationException)
        {
            Console.WriteLine("Insufficient funds");
        }
    }
    public void DisplayInfo()
    {
        Console.WriteLine($"AccountNumber: {AccountNumber}, Balance: {Balance}, Type: {Type}");
    }
}