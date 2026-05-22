using System;

namespace EncapsulationDemo
{
    class BankAccount
    {

        private string accountNumber;
        private string accountHolder;
        private double balance;

        public string AccountNumber
        {
            get { return accountNumber; }

            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    accountNumber = value;
                }
                else
                {
                    Console.WriteLine("Invalid Account Number");
                }
            }
        }

        public string AccountHolder
        {
            get { return accountHolder; }

            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    accountHolder = value;
                }
                else
                {
                    Console.WriteLine("Invalid Name");
                }
            }
        }


        public double Balance
        {
            get { return balance; }
        }

        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                balance = balance + amount;
                Console.WriteLine("Amount Deposited Successfully");
            }
            else
            {
                Console.WriteLine("Deposit amount must be positive");
            }
        }

        public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Invalid Withdraw Amount");
            }
            else if (amount > balance)
            {
                Console.WriteLine("Insufficient Balance");
            }
            else
            {
                balance = balance - amount;
                Console.WriteLine("Withdrawal Successful");
            }
        }

        public void Display()
        {
            Console.WriteLine("\n----- ACCOUNT DETAILS -----");
            Console.WriteLine("Account Number : " + accountNumber);
            Console.WriteLine("Account Holder : " + accountHolder);
            Console.WriteLine("Balance        : " + balance);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            BankAccount user1 = new BankAccount();

            user1.AccountNumber = "SB12345";
            user1.AccountHolder = "Pranata";

            user1.Deposit(5000);

            user1.Withdraw(2000);

            user1.Withdraw(10000);

            user1.Display();

            Console.ReadKey();
        }
    }
}