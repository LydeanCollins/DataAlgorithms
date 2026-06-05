using System;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;

namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numArray = { 10, 5, 7, 2, 8, 1, 9, 6, 3, 4 };
            int[] mergesort = MergeSort.Sort(numArray);
            int[] quicksort = QuickSort.Sort(numArray);

            Console.WriteLine("Merge and Quick Sort: ");

            Console.WriteLine(string.Join(" ", mergesort));
            Console.WriteLine(string.Join(" ", quicksort));


            int[] ExecutionSizes = { 1000, 10000, 100000, 1000000 };

            foreach (int s in ExecutionSizes)
            {
                Console.WriteLine();

                int[] empAnalysis = new int[s];

                for (int i = 0; i < s; i++)
                {
                    empAnalysis[i] = i;
                }

                int[] mergeArray = (int[])empAnalysis.Clone();
                int[] quickArray = (int[])empAnalysis.Clone();

                Stopwatch mergeWatch = new Stopwatch();

                mergeWatch.Start();
                MergeSort.Sort(mergeArray);
                mergeWatch.Stop();

                Stopwatch quickWatch = new Stopwatch();

                quickWatch.Start();
                QuickSort.Sort(quickArray);
                quickWatch.Stop();

                Console.WriteLine($"Size: {s}");
                Console.WriteLine($"Merge Sort: {mergeWatch.Elapsed.TotalMilliseconds} ms");
                Console.WriteLine($"Quick Sort: {quickWatch.Elapsed.TotalMilliseconds} ms");
            }


            Random random = new Random();
            int[][] randomArray = new int[1000][];

            for (int i = 0; i < randomArray.Length; i++)
            {
                randomArray[i] = new int[2000];

                for (int j = 0; j < randomArray[i].Length; j++)
                {
                    randomArray[i][j] = random.Next(0, 1000);
                }
            }

            Stopwatch mergeWatch2 = new Stopwatch();
            Stopwatch quickWatch2 = new Stopwatch();
            Stopwatch arrayWatch = new Stopwatch();

            mergeWatch2.Start();
            for (int i = 0; i < randomArray.Length; i++)
            {
                int[] mergeArray = (int[])randomArray[i].Clone();
                MergeSort.Sort(mergeArray);
            }
            mergeWatch2.Stop();


            quickWatch2.Start();
            for (int i = 0; i < randomArray.Length; i++)
            {
                int[] quickArray = (int[])randomArray[i].Clone();
                QuickSort.Sort(quickArray);
            }
            quickWatch2.Stop();


            arrayWatch.Start();
            for (int i = 0; i < randomArray.Length; i++)
            {
                int[] arrayToSort = (int[])randomArray[i].Clone();
                Array.Sort(arrayToSort);
            }
            arrayWatch.Stop(); 

            Console.WriteLine();
            Console.WriteLine("Merge Sort, Quick Sort and Native Sort");
            Console.WriteLine($"Merge Sort: {mergeWatch2.Elapsed.TotalMilliseconds} ms");
            Console.WriteLine($"Quick Sort: {quickWatch2.Elapsed.TotalMilliseconds} ms");
            Console.WriteLine($"Native Sort: {arrayWatch.Elapsed.TotalMilliseconds} ms");
        }
    }
}
