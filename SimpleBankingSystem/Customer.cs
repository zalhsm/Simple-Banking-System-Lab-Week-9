using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBankingSystem
{
    internal class Customer
    {
      private string customerID;
      private string customerName;
      private string phoneNumber;

      // Getter and Setter
     public string CustomerID
      {
       get { return customerID; }
       set { customerID = value; }
       }

     public string CustomerName
      {
       get { return customerName; }
        set { customerName = value; }
     }

     public string PhoneNumber
      {
       get { return phoneNumber; }
       set { phoneNumber = value; }
      }

            // Display Customer Info
     public void displayCustomerInfo()
     {
       Console.WriteLine("Customer ID: " + customerID);
       Console.WriteLine("Customer Name: " + customerName);
       Console.WriteLine("Phone Number: " + phoneNumber);
      }
    }
   
}
