using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3
{
    public class FYS
    {
        public decimal[] Shuffle(decimal[] originalArray)
        {
            decimal[] shuffled = (decimal[])originalArray.Clone();

            LCG lcg = new LCG();

            int n = shuffled.Length;

            for (int i = n - 1; i > 0; i--)
            {
                int j = (int)(lcg.Next() % (i + 1));

                decimal temp = originalArray[i];
                originalArray[i] = originalArray[j];
                originalArray[j] = temp;
            }

            return shuffled;
        }
    }
}
