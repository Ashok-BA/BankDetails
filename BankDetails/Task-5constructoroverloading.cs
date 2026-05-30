////using System;
////using System.Collections.Generic;
////using System.Linq;
////using System.Text;
////using System.Threading.Tasks;

////namespace BankDetails
////{
////    class student
////    {
////        int sid;
////        string sname;
////        string sschool;

////        public student(int sid, string sname, string sschool)
////        {
////            this.sid = sid;
////            this.sname = sname;
////            this.sschool = sschool;
////        }

////        public student(int sid,string sname)
////        {
////            this.sid = sid;
////            this.sname = sname;
////        }

////        public student(string sname, string sschool)
////        {
////            this.sname=sname;
////            this.sschool=sschool;
////        }

////        public void StudentDisplay()
////        {
////            Console.WriteLine($"Student id is:{sid}\nStudent Name is:{sname}\nSchool is:{sschool}");
////        }
////     }   
////    internal class program
////    {
////        static void Main(string[] args)
////        {
////            student stud = new student(1, "AShok", "LFPS");
////            stud.StudentDisplay();

////            Console.WriteLine();

////            student stud1 = new student(1, "Ashok");
////            stud1.StudentDisplay();

////            Console.WriteLine() ;

////            student stud2 = new student("Ashok", "LFPS");
////            stud2.StudentDisplay();
////        }
////    }
////}
