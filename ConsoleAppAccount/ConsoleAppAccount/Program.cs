using ConsoleAppAccount.Domain;
using System;

namespace ConsoleAppAccount
{
    class Program
    {
        static void Main(string[] args)
        {
            Account acc1 = new Account(101, "Ashish");
            PrintInfo(acc1);
            acc1.Deposit(2000);
            PrintInfo(acc1);

            acc1.Withdraw(3000);
            PrintInfo(acc1);
        }

        static void PrintInfo(Account account)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Account number is {account.AccountNo}");
            Console.WriteLine($"Accoutn balance is {account.Balance}");
            Console.ResetColor();
        }
    }
}
