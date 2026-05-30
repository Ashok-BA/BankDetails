////using System;
////using System.Collections.Generic;
////using System.Linq;
////using System.Text;
////using System.Threading.Tasks;

////namespace BankDetails
////{
////    class IV // instance variable
////    {
////        int a;
////        int b;
////        int c;
////        public IV(int a, int b)
////        {
////            c = a + b;
////            Console.WriteLine("IV Constructor is called");
////        }
////        public void Display()
////        {
////            Console.WriteLine("Addition of two numbers is:" + c);
////        }
////    }
////    internal class program
////    {
////        static void Main(string[] args)
////        {
////            //IV A = new IV(10,20);
////            //A.Display();

////            Console.WriteLine("Enter  First Number:");
////            int fnum = Convert.ToInt32(Console.ReadLine());
////            Console.WriteLine("Enter Second Number");
////            int snum = Convert.ToInt32(Console.ReadLine());
////            IV a = new IV(fnum, snum);
////            a.Display();
////        }
////    }
////}
