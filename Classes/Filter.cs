using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp1.Classes
{
    public class Filter
    {
        public static int[] FilterArray(int[] source, Func<int, bool> check)
        {
            int count = 0;
            for (int i = 0; i < source.Length; i++)
            {
                if (check(source[i]))
                {
                    count++;
                }
            }

            int[] result = new int[count];

            int index = 0;
            for (int i = 0; i < source.Length; i++)
            {
                if (check(source[i]))
                {
                    result[index] = source[i];
                    index++;
                }
            }

            return result;
        }
    }
}
