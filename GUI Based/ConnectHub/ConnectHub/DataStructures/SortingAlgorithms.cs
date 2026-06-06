using System;
using System.Collections.Generic;
using System.Linq;
using ConnectHub.Models;

namespace ConnectHub.DataStructures
{
    public class SortingAlgorithms
    {
        // Bubble Sort - O(n²) 
        public static LinkedList<Post> BubbleSortByLikes(LinkedList<Post> posts)
        {
            Console.WriteLine("Sorting posts by likes using Bubble Sort...");
            Post[] sortedPosts = posts.ToArray();

            for (int i = 0; i < sortedPosts.Length - 1; i++)
            {
                for (int j = 0; j < sortedPosts.Length - i - 1; j++)
                {
                    if (sortedPosts[j].Likes < sortedPosts[j + 1].Likes)
                    {
                        // Swap posts
                        Post temp = sortedPosts[j];
                        sortedPosts[j] = sortedPosts[j + 1];
                        sortedPosts[j + 1] = temp;
                    }
                }
            }

            return new LinkedList<Post>(sortedPosts);
        }

        public static LinkedList<Post> BubbleSortByDate(LinkedList<Post> posts)
        {
            Console.WriteLine("Sorting posts by date using Bubble Sort...");
            Post[] sortedPosts = posts.ToArray();

            for (int i = 0; i < sortedPosts.Length - 1; i++)
            {
                for (int j = 0; j < sortedPosts.Length - i - 1; j++)
                {
                    if (sortedPosts[j].Timestamp < sortedPosts[j + 1].Timestamp)
                    {
                        // Swap posts
                        Post temp = sortedPosts[j];
                        sortedPosts[j] = sortedPosts[j + 1];
                        sortedPosts[j + 1] = temp;
                    }
                }
            }

            return new LinkedList<Post>(sortedPosts);
        }

        public static LinkedList<Post> BubbleSortByComments(LinkedList<Post> posts)
        {
            Console.WriteLine("Sorting posts by comments using Bubble Sort...");
            Post[] sortedPosts = posts.ToArray();

            for (int i = 0; i < sortedPosts.Length - 1; i++)
            {
                for (int j = 0; j < sortedPosts.Length - i - 1; j++)
                {
                    if (sortedPosts[j].Comments.Count < sortedPosts[j + 1].Comments.Count)
                    {
                        // Swap posts
                        Post temp = sortedPosts[j];
                        sortedPosts[j] = sortedPosts[j + 1];
                        sortedPosts[j + 1] = temp;
                    }
                }
            }

            return new LinkedList<Post>(sortedPosts);
        }

        public static string[] BubbleSortFriends(string[] friends)
        {
            Console.WriteLine("Sorting friends A-Z using Bubble Sort...");
            string[] sortedFriends = (string[])friends.Clone();

            for (int i = 0; i < sortedFriends.Length - 1; i++)
            {
                for (int j = 0; j < sortedFriends.Length - i - 1; j++)
                {
                    if (string.Compare(sortedFriends[j], sortedFriends[j + 1], StringComparison.Ordinal) > 0)
                    {
                        // Swap friends
                        string temp = sortedFriends[j];
                        sortedFriends[j] = sortedFriends[j + 1];
                        sortedFriends[j + 1] = temp;
                    }
                }
            }

            return sortedFriends;
        }

        public static string[] BubbleSortFriendsDescending(string[] friends)
        {
            Console.WriteLine("Sorting friends Z-A using Bubble Sort...");
            string[] sortedFriends = (string[])friends.Clone();

            for (int i = 0; i < sortedFriends.Length - 1; i++)
            {
                for (int j = 0; j < sortedFriends.Length - i - 1; j++)
                {
                    if (string.Compare(sortedFriends[j], sortedFriends[j + 1], StringComparison.Ordinal) < 0)
                    {
                        // Swap friends
                        string temp = sortedFriends[j];
                        sortedFriends[j] = sortedFriends[j + 1];
                        sortedFriends[j + 1] = temp;
                    }
                }
            }

            return sortedFriends;
        }

        //QuickSort for large datasets
        public static LinkedList<Post> QuickSortByLikes(LinkedList<Post> posts)
        {
            Console.WriteLine("Sorting posts by likes using QuickSort...");
            if (posts.Count <= 1) return new LinkedList<Post>(posts);

            Post[] sorted = posts.ToArray();
            QuickSortByLikesHelper(sorted, 0, sorted.Length - 1);
            return new LinkedList<Post>(sorted);
        }

        private static void QuickSortByLikesHelper(Post[] posts, int low, int high)
        {
            if (low < high)
            {
                int pi = PartitionByLikes(posts, low, high);
                QuickSortByLikesHelper(posts, low, pi - 1);
                QuickSortByLikesHelper(posts, pi + 1, high);
            }
        }

        private static int PartitionByLikes(Post[] posts, int low, int high)
        {
            Post pivot = posts[high];
            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                if (posts[j].Likes >= pivot.Likes) // Descending order
                {
                    i++;
                    SwapPosts(posts, i, j);
                }
            }
            SwapPosts(posts, i + 1, high);
            return i + 1;
        }

        // MergeSor for stable sorting
        public static LinkedList<Post> MergeSortByDate(LinkedList<Post> posts)
        {
            Console.WriteLine("Sorting posts by date using MergeSort...");
            if (posts.Count <= 1) return new LinkedList<Post>(posts);

            return new LinkedList<Post>(MergeSortByDateHelper(posts.ToArray()));
        }

        private static Post[] MergeSortByDateHelper(Post[] posts)
        {
            if (posts.Length <= 1) return posts;

            int mid = posts.Length / 2;
            Post[] left = posts.Take(mid).ToArray();
            Post[] right = posts.Skip(mid).ToArray();

            left = MergeSortByDateHelper(left);
            right = MergeSortByDateHelper(right);

            return MergeByDate(left, right);
        }

        private static Post[] MergeByDate(Post[] left, Post[] right)
        {
            Post[] result = new Post[left.Length + right.Length];
            int i = 0, j = 0, k = 0;

            while (i < left.Length && j < right.Length)
            {
                // Descending order (newest first)
                if (left[i].Timestamp >= right[j].Timestamp)
                {
                    result[k++] = left[i++];
                }
                else
                {
                    result[k++] = right[j++];
                }
            }

            while (i < left.Length)
            {
                result[k++] = left[i++];
            }

            while (j < right.Length)
            {
                result[k++] = right[j++];
            }

            return result;
        }

        private static void SwapPosts(Post[] posts, int i, int j)
        {
            Post temp = posts[i];
            posts[i] = posts[j];
            posts[j] = temp;
        }
    }
}
