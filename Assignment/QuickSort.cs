using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
    public class QuickSort
    {

        /// <summary>
        /// Quick Sort is a sorting algorithm that divides an input array into two subarrays. When Quick Sort divides the original 
        /// array, it then creates two new subarrays which both arrays gain elements from the original array. Both arrays will have 
        /// elements which vary from the pivot. The pivot is the element in which the algorithm divides the original array between the
        /// two subarrays. The elements within the first subarray will be less than the pivot while the second array will have elements 
        /// greater than the pivot. Quick Sort recursively applies the algorithm with both arrays and then sorts the arrays to create 
        /// a single sorted array.
        /// 
        /// Time Cases:
        /// QuickSort Best time case is O(n log n).
        /// QuickSort Average time case is O(n log n).
        /// QuickSort Worst time case is O(n^2).
        /// </summary>


        public static int[] Sort(int[] unsortedArray)
        {
            SortRange(0, unsortedArray.Length - 1);

            void SortRange(int l, int r)
            {
                if (r - l < 1)
                {
                    return;
                }

                int pivotIndex = l + (r - l) / 2;

                int finalPivotIndex = Partitioner(unsortedArray, pivotIndex, l, r);

                SortRange(l, finalPivotIndex - 1);
                SortRange(finalPivotIndex + 1, r);
            }

            return unsortedArray;
        }

        private static int Partitioner(int[] arrayToSort, int pivotIndex, int left, int right)
        {
            int temp = arrayToSort[pivotIndex];
            arrayToSort[pivotIndex] = arrayToSort[right];
            arrayToSort[right] = temp;

            int storeIndex = left;

            for (int i = left; i < right; i++)
            {
                if (arrayToSort[i] < arrayToSort[right])
                {
                    temp = arrayToSort[i];
                    arrayToSort[i] = arrayToSort[storeIndex];
                    arrayToSort[storeIndex] = temp;

                    storeIndex++;
                }
            }

            temp = arrayToSort[storeIndex];
            arrayToSort[storeIndex] = arrayToSort[right];
            arrayToSort[right] = temp;

            return storeIndex;
        }


    }
}
