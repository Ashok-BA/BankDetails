////using System;
////using System.Collections.Generic;
////using System.Linq;
////using System.Text;
////using System.Threading.Tasks;

////namespace BankDetails
////{
////    class BankAccount  //Class
////    {
////        protected double AccountNo;//Instance variable
////        protected double Balance;//Instance variable

////        static string BankName = "State Bank of India";//Static Variable

////        public BankAccount(double AccountNo, double Balance)  //Constructor or Non-Void Method (or) With Parameters and with Return type
////        {
////            this.AccountNo = AccountNo;
////            this.Balance = Balance;


////        }

////        public void Deposit(double amount)// Depsoit Method 
////        {
////            Balance += amount;
////            Console.WriteLine("BankName is:" + " " + BankName);
////            Console.WriteLine("Account Number is:" + " " + AccountNo);
////            Console.WriteLine("Total Balance is:" + " " + Balance);
////            Console.WriteLine("Deposit Method is called");
////        }

////        public void withdraw(double amount)//Withdraw Method
////        {
////            amount = Balance - amount;
////            Console.WriteLine("Reamaining Balance in the Account is" + " " + amount);
////            Console.WriteLine("Withdraw method is called");
////        }
////    }
////    internal class Program
////    {
////        static void Main(string[] args)
////        {
////            BankAccount b = new BankAccount(12345, 1000);
////            b.Deposit(2000);
////            Console.WriteLine();
////            b.withdraw(500);

////        }
////    }
////}
