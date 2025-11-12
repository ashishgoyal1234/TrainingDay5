using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAccount.Domain
{
    class Account
    {
        private readonly int _accountno;
        private readonly string _name;
        private double _balance;

        private const int MIN_BALANCE = 500;

        public Account(int accno, string name, double balance)
        {
            Console.WriteLine("account created(#1)");
            _accountno = accno;
            _name = name;
            _balance = balance;
        }

        public Account(int accno, string name)
        {
            Console.WriteLine("account created(#2)");
            _accountno = accno;
            _name = name;
            _balance = MIN_BALANCE;
        }

        public void Deposit(double amount)
        {
            Console.WriteLine();
            Console.WriteLine("Deposit");
            _balance = _balance + amount;
        }

        public void Withdraw(double amount)
        {
            Console.WriteLine();
            Console.WriteLine("Withdraw");

            if (SufficientFundsAvailable(amount))
            {
                _balance = _balance - amount;
                return;
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Sufficient funds not available to withdraw this amount");
            Console.ResetColor();
        }

        public int AccountNo
        {
            get { return _accountno; }
        }
        public string Name
        {
            get { return _name; }
        }
        public double Balance
        {
            get { return _balance; }
        }

        private bool SufficientFundsAvailable(double amount)
        {
            //Commented code is the basic code which can be converted to single line code below
            //if (_balance - amount >= MIN_BALANCE)
            //    return true;

            //return false;

            return _balance - amount >= MIN_BALANCE;
        }

    }
}
