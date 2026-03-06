using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp1.Classes
{
    public class Series
    {
        public static double CalculateSeries(Func<int, double> term, double epsilon)
        {
            double sum = 0;
            int n = 0;
            double current;

            do
            {
                current = term(n);
                sum += current;
                n++;
            }
            while (Math.Abs(current) >= epsilon);

            return sum;
        }
    }
}
