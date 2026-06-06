using System;

namespace ConnectHub.DataStructures
{
    public class FriendList
    {
        public class Node
        {
            public string Username { get; set; }
            public Node Next { get; set; }

            public Node(string username)
            {
                Username = username;
                Next = null;
            }
        }

        public Node Head { get; private set; }
        public int Count { get; private set; }

        // Add friend to end - O(n)
        public void AddFriend(string username)
        {
            if (Contains(username))
            {
                Console.WriteLine($"{username} is already in your friend list.");
                return;
            }

            Node newNode = new Node(username);

            if (Head == null)
            {
                Head = newNode;
            }
            else
            {
                Node current = Head;
                while (current.Next != null)
                {
                    current = current.Next;
                }
                current.Next = newNode;
            }
            Count++;
            Console.WriteLine($"Added {username} to friends list.");
        }

        // Remove friend - O(n)
        public bool RemoveFriend(string username)
        {
            if (Head == null)
            {
                Console.WriteLine("Friend list is empty.");
                return false;
            }

            if (Head.Username == username)
            {
                Head = Head.Next;
                Count--;
                Console.WriteLine($"Removed {username} from friends list.");
                return true;
            }

            Node current = Head;
            while (current.Next != null)
            {
                if (current.Next.Username == username)
                {
                    current.Next = current.Next.Next;
                    Count--;
                    Console.WriteLine($"Removed {username} from friends list.");
                    return true;
                }
                current = current.Next;
            }

            Console.WriteLine($"{username} not found in friend list.");
            return false;
        }

        // Check if friend exists - O(n)
        public bool Contains(string username)
        {
            Node current = Head;
            while (current != null)
            {
                if (current.Username == username)
                    return true;
                current = current.Next;
            }
            return false;
        }

        public string[] ToArray()
        {
            string[] array = new string[Count];
            Node current = Head;
            int index = 0;

            while (current != null)
            {
                array[index++] = current.Username;
                current = current.Next;
            }

            return array;
        }

        public void Clear()
        {
            Head = null;
            Count = 0;
        }

        public void DisplayFriends()
        {
            if (Head == null)
            {
                Console.WriteLine("No friends yet.");
                return;
            }

            Console.WriteLine("Your friends:");
            Node current = Head;
            int number = 1;
            while (current != null)
            {
                Console.WriteLine($"{number}. {current.Username}");
                current = current.Next;
                number++;
            }
        }
    }
}
