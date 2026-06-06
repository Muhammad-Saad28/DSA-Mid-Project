using System;
using System.Collections.Generic;
using System.Linq;
using ConnectHub.Models;
using ConnectHub.DataStructures;

namespace ConnectHub.Services
{
    public class FeedService
    {
        private CustomQueue<Post> feedQueue;
        private CustomStack<Post> navigationHistory;
        private CustomStack<ActionHistory> undoStack;
        private LinkedList<Post> allPosts;
        private PostService postService;

        public FeedService()
        {
            feedQueue = new CustomQueue<Post>();
            navigationHistory = new CustomStack<Post>();
            undoStack = new CustomStack<ActionHistory>();
            allPosts = new LinkedList<Post>();
            postService = new PostService();
            Console.WriteLine("FeedService initialized");
        }

        public void LoadFeed(string username)
        {
            try
            {
                feedQueue.Clear();
                navigationHistory.Clear();
                allPosts.Clear();

                // Load ALL posts from the database, not just user's posts
                var posts = postService.GetFeedPosts(username);

                foreach (var post in posts)
                {
                    feedQueue.Enqueue(post);
                    allPosts.AddLast(post);
                }

                Console.WriteLine($"Loaded {posts.Count} posts into feed queue");
                Console.WriteLine($"Feed queue count: {feedQueue.Count}");
                Console.WriteLine($"All posts count: {allPosts.Count}");
                Console.WriteLine($"Navigation history count: {navigationHistory.Count}");
                Console.WriteLine($"Undo stack preserved with {undoStack.Count} actions");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading feed: {ex.Message}");
            }
        }

        public Post GetNextPost()
        {
            try
            {
                if (!feedQueue.IsEmpty)
                {
                    Post post = feedQueue.Dequeue();
                    navigationHistory.Push(post);

                    undoStack.Push(new ActionHistory("VIEW", post));
                    Console.WriteLine($"Navigated to next post: {post.PostId}");
                    return post;
                }
                Console.WriteLine("No more posts in feed queue");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting next post: {ex.Message}");
                return null;
            }
        }

        public bool HasMorePosts()
        {
            bool hasMore = !feedQueue.IsEmpty;
            Console.WriteLine($"Has more posts: {hasMore}");
            return hasMore;
        }

        public void NavigateBack()
        {
            try
            {
                if (!navigationHistory.IsEmpty)
                {
                    Post currentPost = navigationHistory.Pop();
                    if (!navigationHistory.IsEmpty)
                    {
                        Post previousPost = navigationHistory.Peek();
                        feedQueue.Enqueue(currentPost);
                        Console.WriteLine($"Navigated back to previous post");
                    }
                    else
                    {
                        feedQueue.Enqueue(currentPost);
                        Console.WriteLine("Back to beginning of feed");
                    }
                }
                else
                {
                    Console.WriteLine("No navigation history available");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error navigating back: {ex.Message}");
            }
        }

        public Post GetCurrentPost()
        {
            Post current = !navigationHistory.IsEmpty ? navigationHistory.Peek() : null;
            Console.WriteLine($"Current post: {(current != null ? current.PostId : "None")}");
            return current;
        }

        public LinkedList<Post> SearchPosts(string keyword)
        {
            try
            {
                LinkedList<Post> results = new LinkedList<Post>();
                foreach (Post post in allPosts)
                {
                    if (post.Content.ToLower().Contains(keyword.ToLower()) ||
                        post.Username.ToLower().Contains(keyword.ToLower()))
                    {
                        results.AddLast(post);
                    }
                }
                Console.WriteLine($"Search found {results.Count} posts matching '{keyword}'");
                return results;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error searching posts: {ex.Message}");
                return new LinkedList<Post>();
            }
        }

        public bool RestorePost(Post post)
        {
            try
            {
                Console.WriteLine($"Attempting to restore post by {post.Username}: {post.Content}");

                // Use FileDatabase directly to save the post
                var database = new FileDatabase();

                // Save the post with all its data
                database.SavePost(post);

                // Also save the comments for this post
                foreach (var comment in post.Comments)
                {
                    database.AddCommentToPost(post.PostId, comment);
                }

                Console.WriteLine($"Successfully restored post: {post.PostId}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error restoring post: {ex.Message}");
                return false;
            }
        }

        public LinkedList<Post> SortPostsByLikes()
        {
            try
            {
                var sorted = SortingAlgorithms.BubbleSortByLikes(allPosts);
                Console.WriteLine($"Sorted {sorted.Count} posts by likes");
                return sorted;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sorting posts by likes: {ex.Message}");
                return new LinkedList<Post>();
            }
        }

        public LinkedList<Post> SortPostsByDate()
        {
            try
            {
                var sorted = SortingAlgorithms.BubbleSortByDate(allPosts);
                Console.WriteLine($"Sorted {sorted.Count} posts by date");
                return sorted;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sorting posts by date: {ex.Message}");
                return new LinkedList<Post>();
            }
        }

        public LinkedList<Post> SortPostsByComments()
        {
            try
            {
                var sorted = SortingAlgorithms.BubbleSortByComments(allPosts);
                Console.WriteLine($"Sorted {sorted.Count} posts by comments");
                return sorted;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sorting posts by comments: {ex.Message}");
                return new LinkedList<Post>();
            }
        }

        public LinkedList<Post> GetWeightedFeed(string username, LinkedList<string> friendUsernames)
        {
            try
            {
                var allPosts = postService.GetFeedPosts(username);

                // Assign weights: friends' posts get higher priority
                var weightedPosts = allPosts.Select(post => new
                {
                    Post = post,
                    Weight = CalculatePostWeight(post, username, friendUsernames)
                }).ToList();

                // Sort by weight (descending) then by timestamp (descending)
                var sortedPosts = weightedPosts
                    .OrderByDescending(wp => wp.Weight)
                    .ThenByDescending(wp => wp.Post.Timestamp)
                    .Select(wp => wp.Post)
                    .ToList();

                Console.WriteLine($"Generated weighted feed with {sortedPosts.Count} posts");
                return new LinkedList<Post>(sortedPosts);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error generating weighted feed: {ex.Message}");
                return new LinkedList<Post>();
            }
        }

        private double CalculatePostWeight(Post post, string username, LinkedList<string> friendUsernames)
        {
            double weight = 1.0;

            // Boost friend posts
            if (friendUsernames.Contains(post.Username))
                weight *= 2.0;

            // Boost own posts slightly
            if (post.Username == username)
                weight *= 1.5;

            // Engagement boosts
            weight += (post.Likes * 0.1);
            weight += (post.Comments.Count * 0.2);

            // Recency boost (posts from last 24 hours get boost)
            if ((DateTime.Now - post.Timestamp).TotalHours < 24)
                weight *= 1.3;

            return weight;
        }

        // Undo 
        public void AddToUndoStack(string actionType, object data, object additionalData = null)
        {
            try
            {
                var history = new ActionHistory(actionType, data, additionalData);
                undoStack.Push(history);
                Console.WriteLine($"✅ ADDED TO UNDO STACK: {actionType}");
                Console.WriteLine($"   Stack count: {undoStack.Count}");
                Console.WriteLine($"   Data type: {data.GetType().Name}");

                if (data is Post post)
                {
                    Console.WriteLine($"   Post ID: {post.PostId}");
                    Console.WriteLine($"   Content: {post.Content}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ERROR adding to undo stack: {ex.Message}");
            }
        }

        public ActionHistory PerformUndo()
        {
            try
            {
                if (!undoStack.IsEmpty)
                {
                    var action = undoStack.Pop();
                    Console.WriteLine($"Performed undo for: {action.ActionType}");
                    return action;
                }
                Console.WriteLine("No actions to undo");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error performing undo: {ex.Message}");
                return null;
            }
        }

        public bool CanUndo()
        {
            bool canUndo = !undoStack.IsEmpty;
            Console.WriteLine($"Can undo: {canUndo}");
            return canUndo;
        }

        public void ClearUndoStack()
        {
            undoStack.Clear();
            Console.WriteLine("Cleared undo stack");
        }

        // Statistics
        public int GetFeedCount() => feedQueue.Count;
        public int GetHistoryCount() => navigationHistory.Count;
        public int GetUndoCount() => undoStack.Count;

        public void PrintStatistics()
        {
            Console.WriteLine("=== Feed Service Statistics ===");
            Console.WriteLine($"Posts in feed queue: {feedQueue.Count}");
            Console.WriteLine($"Posts in navigation history: {navigationHistory.Count}");
            Console.WriteLine($"Actions in undo stack: {undoStack.Count}");
            Console.WriteLine($"Total posts loaded: {allPosts.Count}");
        }
    }
}
