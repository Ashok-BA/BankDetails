////using System;
////using System.Collections.Generic;
////using System.Linq;
////using System.Text;
////using System.Threading.Tasks;

////namespace BankDetails
////{
////    class Static //Static Variable shared across objects
////    {
////        int id;
////        string name;
////        static string schoolname = "LFPS";

////        public Static(int id,string name)
////        {
////            this.id = id;
////            this.name = name;
            
////        }
////        public void Display()
////        {
////            Console.WriteLine($" Student id:{id}\n Name is:{name}\n School Name is:{schoolname}");
////        }
////    }
////    internal class program
////    {
////        static void Main(string[] args)
////        {
////            Console.WriteLine("Enter Student ID:");
////            int sid = Convert.ToInt32(Console.ReadLine());
////            Console.WriteLine("Enter student Name is:");
////            string sname = Console.ReadLine();

////            Static stud = new Static(sid, sname);
////            stud.Display();

////            Console.WriteLine();
////            Static stud1 = new Static(1,"Ab");
////            stud1.Display();
////        }
////    }
////}
