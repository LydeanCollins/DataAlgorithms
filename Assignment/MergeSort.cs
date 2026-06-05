using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
    public class MergeSort
    {

        /// <summary>
        /// MergeSort is a sorting algorithm that similarly to QuickSort, divides an inputted array into two subarrays. 
        /// However, MergeSort unlike QuickSort it does not create a pivot basing the two subarrays around the pivot. MergeSort Creates
        /// two subarrays splitting the original array in two, then recursively applies sorts the two subarrays using the same algorithm 
        /// previously used to create the subarrays splitting the subarrays in two as well, until single elements remain. After continuously 
        /// splitting arrays into two, the algorithm compares the single elements together and then merging them when the first element 
        /// is smaller than the second element, creating a new array with the corrected order. 
        /// 
        /// Time Cases:
        /// MergeSort best time case is O(n log n).
        /// MergeSort Average time case is O(n log n).
        /// MergeSort Worst time case is O(n log n).
        /// </summary>

        public static int[] Sort(int[] unsortedArray) 
        {
            if (unsortedArray.Length <= 1)
            {
                return unsortedArray;
            }

            int n = unsortedArray.Length;

            int[] a1 = unsortedArray.Take(n / 2).ToArray();
            int[] a2 = unsortedArray.Skip(n / 2).ToArray();

            int[] a1_sorted = Sort(a1);
            int[] a2_sorted = Sort(a2);

            return Merge(a1_sorted, a2_sorted);
        }

        private static int[] Merge(int[] a1_sorted, int[] a2_sorted)
        {
            int n = a1_sorted.Length + a2_sorted.Length;

            int i = 0;
            int j = 0;
            int k = 0;

            int[] output = new int[n];

            while (i < a1_sorted.Length && j < a2_sorted.Length)
            {
                if (a1_sorted[i] <= a2_sorted[j])
                {
                    output[k] = a1_sorted[i];
                    i++;
                }
                else
                {
                    output[k] = a2_sorted[j];
                    j++;
                }

                k++;
            }

            while (i < a1_sorted.Length)
            {
                output[k] = a1_sorted[i];
                i++;
                k++;
            }

            while (j < a2_sorted.Length)
            {
                output[k] = a2_sorted[j];
                j++;
                k++;
            }

            return output;
        }

    }
}
