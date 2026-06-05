using System.Linq;

namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PriorityQueueMinHeap queue = new PriorityQueueMinHeap();
            BinarySearchTree tree = new BinarySearchTree();
            ServiceTicket[] TicketArray = new ServiceTicket[20];

            Console.WriteLine("Array of 20 tickets using PriorityQueue: \n");

            for (int i = 0; i < TicketArray.Length; i++)
            {
                TicketArray[i] = new ServiceTicket($"TIC {i + 1}");
                queue.EnqueTicket(TicketArray[i]);
            }

            for (int i = 0; i < TicketArray.Length; i++)
            {
                Console.WriteLine(queue.DequeNextTicket());
            }

            Console.WriteLine();
            Console.WriteLine("Array of 20 tickets using BinarySearchTree: \n");

            tree.Build(TicketArray);
            for (int i = 0; i < TicketArray.Length; i++)
            {
                Console.WriteLine(tree.Search($"TIC {i + 1}"));
            }

        }
    }
}
