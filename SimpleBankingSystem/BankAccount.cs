using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBankingSystem
{
    internal class BankAccount
    {
        public string accountNumber;
        public string accountHolderName;
        public string accountType;
        public double balance;

    public BankAccount(string accNum, string holderName, string accType, double bal)
        {
            accountNumber = accNum;
            accountHolderName = holderName;
            accountType = accType;
            balance = bal;
        }
        public void displayAccountInfo()
        {
            Console.WriteLine("Account Number: " + accountNumber);
            Console.WriteLine("Account Holder: " + accountHolderName);
            Console.WriteLine("Account Type: " + accountType);
            Console.WriteLine("Balance: RM " + balance);
        }
    }
}
