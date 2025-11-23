using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinkedQueues
{
    internal class Node
    {
        public int data;
        public Node next;
        public Node(int data)
        {
            next = null;
            this.data = data;
        }
    }
}
