using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    public class PriorityQueueMinHeap  
    {

        ServiceTicket[] heap = new ServiceTicket[100];
        int FreePosition = 0;

        public void EnqueTicket(ServiceTicket element)
        {
            if (FreePosition < heap.Length)
            {
                heap[FreePosition] = element;
                FreePosition++;
                HEAPIFYUP(FreePosition - 1);
            }
        }

        public string DequeNextTicket() 
        {
            if (FreePosition == 0)
            {
                return null;
            }

            ServiceTicket minElement = heap[0];

            int lastIndex = FreePosition - 1;
            heap[0] = heap[lastIndex];
            heap[lastIndex] = null;
            FreePosition--;

            HEAPIFYDOWN(0);

            return minElement.ToString();
        }

        private void HEAPIFYUP(int index) 
        {
            if(heap[index].CompareTo(heap[(index - 1) / 2]) < 0) 
            {
                ServiceTicket temp = heap[index];
                heap[index] = heap[(index - 1) / 2];
                heap[(index - 1) / 2] = temp;

                HEAPIFYUP((index - 1) / 2);
            }
            
        }
        private void HEAPIFYDOWN(int index)
        {
            int leftIndex = (2 * index) + 1;
            int rightIndex = (2 * index) + 2;

            if (leftIndex >= FreePosition)
            {
                return;
            }
            else if (leftIndex == FreePosition - 1)
            {
                if (heap[leftIndex].CompareTo(heap[index]) < 0)
                {
                    ServiceTicket temp = heap[index];
                    heap[index] = heap[leftIndex];
                    heap[leftIndex] = temp;
                }

                return;
            }
            else
            {
                int smallestElementIndex = leftIndex;

                if (heap[rightIndex].CompareTo(heap[leftIndex]) < 0)
                {
                    smallestElementIndex = rightIndex;
                }
            }
        }


    }
}
