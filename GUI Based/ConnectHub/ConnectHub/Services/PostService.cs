using System;
using System.Collections.Generic;
using System.Linq;
using ConnectHub.Models;
using ConnectHub.DataStructures;

namespace ConnectHub.Services
{
    public class PostService
    {
        private FileDatabase database;

        public PostService()
        {
            database = new FileDatabase();
            Console.WriteLine("PostService initialized");
        }

        public bool CreatePost(string username, string content)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(content))
                {
                    Console.WriteLine("Post content is empty");
                    return false;
                }

                if (content.Length > 500)
                {
                    Console.WriteLine("Post content too long");
                    return false;
                }

                Post newPost = new Post(username, content);
                database.SavePost(newPost);
                Console.WriteLine($"Created new post by {username}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating post: {ex.Message}");
                return false;
            }
        }

        public LinkedList<Post> GetUserPosts(string username)
        {
            try
            {
                var allPosts = database.GetAllPosts();
                var userPosts = allPosts
                    .Where(p => p.Username == username)
                    .OrderByDescending(p => p.Timestamp)
                    .ToList();

                Console.WriteLine($"Found {userPosts.Count} posts by {username}");
                return new LinkedList<Post>(userPosts);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting user posts: {ex.Message}");
                return new LinkedList<Post>();
            }
        }

        public LinkedList<Post> GetFeedPosts(string username)
        {
            try
            {
                var allPosts = database.GetAllPosts();
                var feedPosts = allPosts
                    .OrderByDescending(p => p.Timestamp)
                    .ToList();

                Console.WriteLine($"Loaded {feedPosts.Count} posts for feed");
                return new LinkedList<Post>(feedPosts);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting feed posts: {ex.Message}");
                return new LinkedList<Post>();
            }
        }

        public Post GetPostById(string postId)
        {
            try
            {
                var allPosts = database.GetAllPosts();
                var post = allPosts.FirstOrDefault(p => p.PostId == postId);

                if (post != null)
                    Console.WriteLine($"Found post: {postId}");
                else
                    Console.WriteLine($"Post not found: {postId}");

                return post;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting post by ID: {ex.Message}");
                return null;
            }
        }

        public bool LikePost(string postId, string username)
        {
            try
            {
                var allPosts = database.GetAllPosts();
                var post = allPosts.FirstOrDefault(p => p.PostId == postId);

                if (post != null)
                {
                    post.Likes++;
                    post.IsLiked = true;
                    database.UpdatePost(post);
                    Console.WriteLine($"Liked post: {postId} by {username}");
                    return true;
                }

                Console.WriteLine($"Post not found for like: {postId}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error liking post: {ex.Message}");
                return false;
            }
        }

        public bool UnlikePost(string postId, string username)
        {
            try
            {
                var allPosts = database.GetAllPosts();
                var post = allPosts.FirstOrDefault(p => p.PostId == postId);

                if (post != null && post.Likes > 0)
                {
                    post.Likes--;
                    post.IsLiked = false;
                    database.UpdatePost(post);
                    Console.WriteLine($"Unliked post: {postId} by {username}");
                    return true;
                }

                Console.WriteLine($"Post not found for unlike: {postId}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error unliking post: {ex.Message}");
                return false;
            }
        }

        public bool DeletePost(string postId, string username)
        {
            try
            {
                var post = database.GetAllPosts().FirstOrDefault(p => p.PostId == postId && p.Username == username);
                if (post != null)
                {
                    database.DeletePost(postId);
                    Console.WriteLine($"Deleted post: {postId} by {username}");
                    return true;
                }
                Console.WriteLine($"Post not found or not owned by user: {postId}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting post: {ex.Message}");
                return false;
            }
        }

        public bool UpdatePost(string postId, string username, string newContent)
        {
            try
            {
                var allPosts = database.GetAllPosts();
                var post = allPosts.FirstOrDefault(p => p.PostId == postId && p.Username == username);

                if (post != null)
                {
                    if (string.IsNullOrWhiteSpace(newContent) || newContent.Length > 500)
                    {
                        Console.WriteLine("Invalid post content for update");
                        return false;
                    }

                    post.Content = newContent;
                    database.UpdatePost(post);
                    Console.WriteLine($"Updated post: {postId} by {username}");
                    return true;
                }

                Console.WriteLine($"Post not found for update: {postId}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating post: {ex.Message}");
                return false;
            }
        }

        // Comment Management
        public bool AddComment(string postId, string username, string content)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(content))
                {
                    Console.WriteLine("Comment content is empty");
                    return false;
                }

                Comment newComment = new Comment(username, content);
                database.AddCommentToPost(postId, newComment);
                Console.WriteLine($"Added comment to post: {postId} by {username}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding comment: {ex.Message}");
                return false;
            }
        }

        public bool DeleteComment(string postId, string commentId, string username)
        {
            try
            {
                database.RemoveCommentFromPost(postId, commentId);
                Console.WriteLine($"Deleted comment: {commentId} from post: {postId}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting comment: {ex.Message}");
                return false;
            }
        }

        public LinkedList<Comment> GetPostComments(string postId)
        {
            try
            {
                var allPosts = database.GetAllPosts();
                var post = allPosts.FirstOrDefault(p => p.PostId == postId);
                var comments = post?.Comments ?? new LinkedList<Comment>();

                Console.WriteLine($"Found {comments.Count} comments for post: {postId}");
                return comments;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting post comments: {ex.Message}");
                return new LinkedList<Comment>();
            }
        }
    }
}
