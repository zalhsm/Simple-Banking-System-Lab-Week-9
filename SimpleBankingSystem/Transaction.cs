using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBankingSystem
{
    internal class Transaction
    {
        public string accountNumber;
        public string transactionType;
        public double amount;
        public double newBalance;

        // Constructor
        public Transaction(string accNum, string type, double amt)
        {
            accountNumber = accNum;
            transactionType = type;
            amount = amt;
        }

        // Deposit
        public void deposit(BankAccount acc)
        {
            acc.balance += amount;
            newBalance = acc.balance;
        }

        // Withdraw
        public void withdraw(BankAccount acc)
        {
            if (amount <= acc.balance)
            {
                acc.balance -= amount;
                newBalance = acc.balance;
            }
            else
            {
                Console.WriteLine("Insufficient balance.");
            }
        }

        // Display Transaction Info
        public void displayTransactionInfo()
        {
            Console.WriteLine("Transaction Type: " + transactionType);
            Console.WriteLine("Amount: RM " + amount);
            Console.WriteLine("New Balance: RM " + newBalance);
        }
    }
}
