using System.Data;
using static LinkedList.Program;

namespace LinkedList
{
    internal class Program
    {
        public class MyLinkedList
        {
            private class Node
            {
                public int val;
                public Node next;
                public Node(int val, Node next)
                {
                    this.val = val;
                    this.next = next;
                }
            }

            private Node head;
            private int size;

            public MyLinkedList()
            {
                head = null;
                size = 0;
            }

            public bool HasCycle()
            {
                if (head == null) return false;
                Dictionary<Node, bool> dictData = new Dictionary<Node, bool>();
                Node curr = head;
                while(curr != null)
                {
                    if (dictData.ContainsKey (curr))
                    {
                        return true;                        
                    }
                    else
                    {
                        dictData.Add(curr,true);
                    }
                    curr = curr.next;
                }
                return false;
            }

            public bool HasCycleWithTwoPointer()
            {
                if (head == null || head.next == null) return false;
                Node slow = head;
                Node fast = head;
                while(fast != null && fast.next != null)
                {
                    slow = slow.next;
                    fast = fast.next.next;

                    if(slow == fast) return true;
                }
                return false;
            } 
            public int Get(int index)
            {
                if (index < 0 || index >= size) return -1;
                Node curr = head;
                int counter = 0;
                int data = -1;
                while (curr != null)
                {
                    if (index == counter)
                    {
                        data = curr.val;
                        break;
                    }
                    counter++;
                    curr = curr.next;
                }

                return data;
            }

            public void AddAtHead(int val)
            {
                if (head == null)
                {
                    Node newNode = new Node(val, head);
                    head = newNode;
                }
                else
                {
                    Node newNode = new Node(val, head);
                    newNode.next = head;
                    head = newNode;
                }
                size++;
            }

            public void AddAtTail(int val)
            {
                // if list is empty 
                if (head == null)
                {
                    AddAtHead(val);
                    return;
                }

                Node curr = head;
                while (curr.next != null)
                {
                    curr = curr.next;
                }

                Node newNode = new Node(val, null);
                curr.next = newNode;
                size++;
            }

            public void AddAtIndex(int index, int val)
            {
                if (index == 0)
                {
                    AddAtHead(val);
                    return;
                }

                if (index > size) return;

                if (index == size)
                {
                    AddAtTail(val);
                    return;
                }

                Node curr = head;
                Node prev = null;
                int counter = 0;
                while (curr != null)
                {
                    if (counter == index)
                    {
                        Node newNode = new Node(val, curr.next);
                        prev.next = newNode;
                        newNode.next = curr;
                        size++;
                        break;
                    }
                    prev = curr;
                    curr = curr.next;
                    counter++;
                }
            }

            public void DeleteAtIndex(int index)
            {
                if (head == null) return;
                if (index == 0)
                {
                    Node node = head;
                    head = head.next;
                    node = null;
                    return;

                }

                Node curr = head;
                Node prev = null;
                int counter = 0;
                while (curr != null)
                {
                    if (counter == index)
                    {
                        Node node = curr;
                        prev.next = curr.next;
                        node = null;
                        size--;
                        break;
                    }
                    prev = curr;
                    curr = curr.next;
                    counter++;
                }
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            MyLinkedList myLinkedList = new MyLinkedList();
            myLinkedList.AddAtHead(1);
            myLinkedList.AddAtTail(3);
            myLinkedList.AddAtIndex(1, 2);    // linked list becomes 1->2->3
            Console.WriteLine(myLinkedList.Get(1));             // return 2
            myLinkedList.DeleteAtIndex(0);    // now the linked list is 1->3
            Console.WriteLine(myLinkedList.Get(0));

            Console.ReadLine();

        }
    }
}
