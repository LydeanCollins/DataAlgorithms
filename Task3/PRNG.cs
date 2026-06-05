using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Task3
{
    public class PRNG
    {
        const int j = 273;
        const int k = 607;
        const long m = 4294967296;

        int index = 0;

        long[] state = new long[k];

        public PRNG()
        {
            LCG lcg = new LCG();

            for (int i = 0; i < k; i++)
            {
                state[i] = (long)lcg.Next();
            }
        }

        public decimal Next(decimal max) 
        {
            int jIndex = (index + k - j) % k;
            int kIndex = index;

            long nextValue = (state[jIndex] + state[kIndex]) % m;

            state[index] = nextValue;

            index = (index + 1) % k;

            decimal[] temp = new decimal[k];

            for (int i = 0; i < k; i++)
            {
                temp[i] = state[i];
            }

            FYS fy = new FYS();
            temp = fy.Shuffle(temp);

            for (int i = 0; i < k; i++)
            {
                state[i] = (long)temp[i];
            }

            decimal normalized = (decimal)nextValue / m;

            return normalized * max;
        }

    }
}
