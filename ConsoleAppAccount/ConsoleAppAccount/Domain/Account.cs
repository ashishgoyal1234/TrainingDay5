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
            _balance = _balance + amount;
        }

        public void Withdraw(double amount)
        {
            _balance = _balance - amount;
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
        { get { return _balance; } 
        }

    }
}
