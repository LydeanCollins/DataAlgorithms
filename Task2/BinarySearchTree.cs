using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    public class BinarySearchTree
    {
        public Node root;

        public BinarySearchTree()
        {
            root = null;
        }

        public void Build(ServiceTicket[] elements) 
        {
            if (elements == null)
            {
                return;
            }

            root = new Node(elements[0]);

            for (int i = 1; i < elements.Length; i++)
            {
                Insert(elements[i]);
            }
        }

        public string Search(string requiredTicketID) 
        {
            Node current = root;

            while (current != null)
            {
                int comparison = string.Compare(
                    requiredTicketID,
                    current.Value.TicketID,
                    StringComparison.OrdinalIgnoreCase
                );

                if (comparison == 0)
                {
                    return current.Value.ToString();
                }
                else if (comparison < 0)
                {
                    current = current.Left;
                }
                else
                {
                    current = current.Right;
                }
            }

            return null;
        }

        private void Insert(ServiceTicket ticket)
        {
            Node newNode = new Node(ticket);
            Node current = root;

            while (true)
            {
                int comparison = string.Compare(
                    ticket.TicketID,
                    current.Value.TicketID,
                    StringComparison.OrdinalIgnoreCase
                );

                if (comparison < 0)
                {
                    if (current.Left == null)
                    {
                        current.Left = newNode;
                        return;
                    }

                    current = current.Left;
                }
                else
                {
                    if (current.Right == null)
                    {
                        current.Right = newNode;
                        return;
                    }

                    current = current.Right;
                }
            }
        }


    }
}
