using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3
{
    public class LCG
    {
        const long m = 4294967296;
        const long a = 1664525;
        const long c = 1013904223;

        private long seed = DateTime.Now.Ticks % m;

        public decimal Next()
        {
            seed = (a * seed + c) % m;
            return seed;
        }
    }
}
