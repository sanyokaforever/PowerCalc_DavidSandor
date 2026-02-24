using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerCalc
{

    public class CalculatePower
    {
        public double Power(double a, double n)
        {
            return Math.Pow(a, n);
        }
        static void Main(string[] args)
        {
            Console.Write("Adj meg egy számot: ");
            double a = Convert.ToDouble(Console.ReadLine());
            Console.Write("Add meg hanyadikra szeretnéd vinni: ");
            double n = Convert.ToDouble(Console.ReadLine());
            var calc = new CalculatePower();
            double vegeredmeny = calc.Power(a, n);
            Console.WriteLine("Végeredmény: " + vegeredmeny);

            Console.ReadKey();
        }
    }
}
