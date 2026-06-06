using System;
using System.Collections.Generic;

namespace ConnectHub.DataStructures
{
    public class CustomQueue<T>
    {
        private LinkedList<T> items;

        public CustomQueue()
        {
            items = new LinkedList<T>();
        }

        public void Enqueue(T item)
        {
            items.AddLast(item);
        }

        public T Dequeue()
        {
            if (items.Count == 0)
                throw new InvalidOperationException("Queue is empty");

            T value = items.First.Value;
            items.RemoveFirst();
            return value;
        }

        public T Peek()
        {
            if (items.Count == 0)
                throw new InvalidOperationException("Queue is empty");

            return items.First.Value;
        }

        public int Count => items.Count;
        public bool IsEmpty => items.Count == 0;

        public LinkedList<T> ToLinkedList()
        {
            return new LinkedList<T>(items);
        }

        public void Clear()
        {
            items.Clear();
        }

        // Helper for debugging
        public void PrintQueue()
        {
            Console.WriteLine("Queue contents:");
            foreach (var item in items)
            {
                Console.WriteLine($"- {item}");
            }
        }
    }
}
