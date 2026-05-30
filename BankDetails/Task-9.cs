using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankDetails
{
    abstract class shape
    {
        double length;
        double widtth;
        double radiuss;

        public shape(double length, double width)
        {
            this.length = length;
            this.widtth = width;
        }
        public shape(double radiuss)
        {
            this.radiuss = radiuss;
        }
        public abstract void calarea();

        
    }

    class rectangle : shape 
    {
        double a;
        public rectangle(double length, double widtth):base(length,widtth)
        {
            
            a = length * widtth;
        }
        public override void calarea()
        {
            Console.WriteLine("Area of rectangle:");
        }
        public void disc()
        {
            Console.WriteLine(a);
        }
       
    }
    class circle : shape
    {
        double rad;
        public circle(double radiuss) : base(radiuss)
        {
            rad = Math.PI * radiuss * radiuss;
        }
        public override void calarea()
        {
            Console.WriteLine("Area of Circle");
        }
        public void circledisplay()
        {
            Console.WriteLine(rad);
        }

    }
    internal class program
    {
        static void Main(String[]args)
        {
            rectangle r = new rectangle(45,20);
            r.calarea();
            r.disc();

            Console.WriteLine();

            circle c = new circle(10);
            c.calarea();
            c.circledisplay();
        }
    }
}
