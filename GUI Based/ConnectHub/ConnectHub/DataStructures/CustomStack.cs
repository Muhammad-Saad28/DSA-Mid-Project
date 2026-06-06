using System;
using System.Collections.Generic;

namespace ConnectHub.DataStructures
{
    public class CustomStack<T>
    {
        private LinkedList<T> items;

        public CustomStack()
        {
            items = new LinkedList<T>();
        }

        // Add item to top - O(1)
        public void Push(T item)
        {
            items.AddFirst(item);
        }

        // Remove item from top - O(1)
        public T Pop()
        {
            if (items.Count == 0)
                throw new InvalidOperationException("Stack is empty");

            T value = items.First.Value;
            items.RemoveFirst();
            return value;
        }

        // Look at top item without removing - O(1)
        public T Peek()
        {
            if (items.Count == 0)
                throw new InvalidOperationException("Stack is empty");

            return items.First.Value;
        }

        public int Count => items.Count;
        public bool IsEmpty => items.Count == 0;

        public void Clear()
        {
            items.Clear();
        }

        public LinkedList<T> ToLinkedList()
        {
            return new LinkedList<T>(items);
        }

        // Helper for debugging
        public void PrintStack()
        {
            Console.WriteLine("Stack contents (top to bottom):");
            foreach (var item in items)
            {
                Console.WriteLine($"- {item}");
            }
        }
    }

    public class ActionHistory
    {
        public string ActionType { get; set; }
        public object Data { get; set; }
        public DateTime Timestamp { get; set; }
        public object AdditionalData { get; set; }

        public ActionHistory(string actionType, object data, object additionalData = null)
        {
            ActionType = actionType;
            Data = data;
            AdditionalData = additionalData;
            Timestamp = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{ActionType} at {Timestamp:HH:mm:ss}";
        }
    }
}
