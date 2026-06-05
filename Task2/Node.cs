using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    public class Node
    {
        public ServiceTicket Value { get; set; }
        public Node Left { get; set; }
        public Node Right { get; set; }

        public Node(ServiceTicket value)
        {
            Value = value;
            Left = null;
            Right = null;
        }
    }
}