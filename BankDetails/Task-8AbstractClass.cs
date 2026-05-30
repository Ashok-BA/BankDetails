////using System;
////using System.Collections.Generic;
////using System.Linq;
////using System.Text;
////using System.Threading.Tasks;

////namespace BankDetails
////{
////    abstract class Employee
////    {
////        int eid;
////        string ename;

////        public Employee(int eid, string ename)
////        {
////            this.eid = eid;
////            this.ename = ename;
////        }

////        public void employeedetails()
////        {
////            Console.WriteLine($"Employee id is:{eid}\nEmployee Name is:{ename}");
////        }
////        public abstract void edesgn();
////    }

////    class derivedclass:Employee
////    {
////        double esal;

////        public derivedclass(int eid,string ename, double esal):base(eid,ename)
////        {
////            this.esal = esal;
////        }

////        public void Display()
////        {
////            base.employeedetails();
////            Console.WriteLine("Employee Salary is:" + esal);
////        }
////        public override void edesgn()
////        {

////            Console.WriteLine("Employee Designation is:Software Developer");
////        }
////    }
////    internal class program
////    {
////        static void Main(string[] args)
////        {
////            derivedclass e = new derivedclass(1, "Ashok", 76000);
////            e.Display();
////            e.edesgn();
////        }
////    }
////}
