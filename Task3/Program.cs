using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PRNG prng = new PRNG();
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine(Math.Round(prng.Next(1000), 0));
            }
        }

    }
}
