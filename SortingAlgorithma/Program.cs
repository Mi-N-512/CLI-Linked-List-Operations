using System;
using System.Collections;
using System.Collections.Generic;

namespace SortingAlgorithms
{
    public class Node // Each node in the list
    {
        public int Data;
        public Node Next;
        public Node Prev;

        public Node(int data) // Initializes a new node
        {
            Data = data;
            Next = null;
        }
    }

    public class LinkedList // Linked list class
    {
        public Node head;

        public LinkedList()
        {
            head = null; // Initialise the list as empty
        }

        public void Add(int data)
        {
            Node newNode = new Node(data);

            if (head == null)
            {
                head = newNode;
            }
            else
            {
                Node current = head;
                while (current.Next != null)
                {
                    current = current.Next;
                }
                current.Next = newNode;
            }
        }

        // Add new node to head
        public void AddFirst(int data)
        {
            Node newNode = new Node(data);
            newNode.Next = head;
            head = newNode;
        }

        // Add new node to tail
        public void AddLast(int data)
        {
            Node newNode = new Node(data);
            if (head == null)
            {
                head = newNode;
            }
            else
            {
                Node current = head;
                while (current.Next != null)
                {
                    current = current.Next;
                }
                current.Next = newNode;
            }
        }

        // Remove an element from the list
        public void Remove(int data)
        {
            if (head == null)
                return;

            if (head.Data == data)
            {
                head = head.Next;
                return;
            }

            Node current = head;
            while (current.Next != null && current.Next.Data != data)
            {
                current = current.Next;
            }

            if (current.Next != null)
            {
                current.Next = current.Next.Next;
            }
        }

        // View the list
        public void ViewList()
        {
            Node current = head;
            while (current != null)
            {
                Console.Write(current.Data + " ");
                current = current.Next;
            }
            Console.WriteLine();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            LinkedList list = new LinkedList();
            list.Add(34);
            list.Add(-67);
            list.Add(77);

            Console.WriteLine("Initial list:");
            list.ViewList();

            Console.WriteLine("\nAfter removing 34:");
            list.Remove(34);
            list.ViewList();

            Console.WriteLine("\nAfter adding 100 to head:");
            list.AddFirst(100);
            list.ViewList();

            Console.WriteLine("\nAfter adding 98 to tail:");
            list.AddLast(98);
            list.ViewList();

            // Optional: SortedList and ArrayList code has been left out here
            // Let me know if you'd like it integrated again.
        }
    


        //SortedList<int, string> sortedList = new SortedList<int, string>();

        //// Add element to sorted list
        //sortedList.Add(4, "moses");
        //sortedList.Add(2, "joe");
        //sortedList.Add(3, "tim");
        //sortedList.Add(1, "ann");

        //foreach (KeyValuePair<int, string> kvp in sortedList)
        //{
        //    Console.WriteLine($"Key {kvp.Key}, Value {kvp.Value}");
        //}

        //// Access elements using the key
        //string listValue = sortedList[2];

        //// Access using the index
        //string listValue1 = sortedList.Values[1];

        //// Remove elements in a sorted list
        //sortedList.Remove(3);       // using the key
        //sortedList.RemoveAt(2);     // using the index

        // You can uncomment and test ArrayList functionality below

        /*
        ArrayList arraylist = new ArrayList();
        arraylist.Add(6);
        arraylist.AddRange(new int[] { 6, 3, 8, 9, 1 });
        arraylist.AddRange(new object[] { "Lucas", "Donald" });
        arraylist.Insert(6, "Moses");

        foreach (object element in arraylist)
        {
            Console.WriteLine(element);
        }

        Console.WriteLine("\n");

        // Read or access element
        object value1 = arraylist[0];
        object value2 = arraylist[1];
        Console.WriteLine(value2);
        Console.WriteLine("\n");

        // Check if ArrayList contains element or find index of element
        bool containsVal = arraylist.Contains(value1);
        int valueIndex = arraylist.IndexOf("Lucas");

        Console.WriteLine(containsVal + "\n" + valueIndex);

        // Remove elements
        arraylist.Remove(6);
        arraylist.RemoveAt(3);             // remove an element at index
        arraylist.RemoveRange(2, 2);       // remove a range of elements

        arraylist.Reverse();               // Reverse elements
        // arraylist.Clear();              // Clear elements

        // ArrayList properties
        int eleCount = arraylist.Count;
        int eleCap = arraylist.Capacity;
        */

        // You can also uncomment and use sorting methods below

        /*
        int[] arr = { 5, 3, 1, 4, 2 };
        Bubblesort(arr);
        PrintArray(arr);
        */
    

        // Sorting algorithms (can be uncommented and tested as needed)

        /*
        static void SelectionSort(int[] arr)
        {
            int n = arr.Length;

            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (arr[j] < arr[minIndex])
                    {
                        minIndex = j;
                    }
                }

                int temp = arr[minIndex];
                arr[minIndex] = arr[i];
                arr[i] = temp;
            }
        }

        static void InsertionSort(int[] arr)
        {
            int n = arr.Length;

            for (int i = 1; i < n; i++)
            {
                int temp = arr[i];
                int j = i - 1;

                while (j >= 0 && arr[j] > temp)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = temp;
            }
        }

        static void Bubblesort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
        }

        static void PrintArray(int[] arr)
        {
            foreach (var element in arr)
            {
                Console.Write(element + " ");
            }
            Console.WriteLine();
        }
        */
    }
}
