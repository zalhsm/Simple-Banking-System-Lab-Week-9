using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBankingSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            
          // Create Customer
          Customer cust = new Customer();
          cust.CustomerID = "C001";
          cust.CustomerName = "Ali Ahmad";
          cust.PhoneNumber = "0123456789";

           // Create Bank Account
           BankAccount acc = new BankAccount("A1001", "Ali Ahmad", "Savings", 1000);

           // Deposit Transaction
           Transaction depositTrans = new Transaction("A1001", "Deposit", 500);
           depositTrans.deposit(acc);

            // Withdraw Transaction
            Transaction withdrawTrans = new Transaction("A1001", "Withdraw", 200);
            withdrawTrans.withdraw(acc);

            // Display Information
            Console.WriteLine("----- Customer Information -----");
            cust.displayCustomerInfo();

            Console.WriteLine("\n----- Account Information -----");
            acc.displayAccountInfo();

            Console.WriteLine("\n----- Deposit Transaction -----");
            depositTrans.displayTransactionInfo();

            Console.WriteLine("\n----- Withdraw Transaction -----");
            withdrawTrans.displayTransactionInfo();
            

        }
    }
}
