using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ConnectHub.Models;
using ConnectHub.DataStructures;

namespace ConnectHub.Services
{
    public class FileDatabase
    {
        private readonly string basePath;

        public FileDatabase()
        {
            basePath = Path.Combine(Directory.GetCurrentDirectory(), "Database");
            if (!Directory.Exists(basePath))
            {
                Directory.CreateDirectory(basePath);
                Console.WriteLine($"Created database directory: {basePath}");
            }
        }

        public void SaveFriendRequest(string fromUsername, string toUsername)
        {
            try
            {
                string filePath = Path.Combine(basePath, "friend_requests.txt");
                string requestData = $"{fromUsername}|{toUsername}|{DateTime.Now:yyyy-MM-dd HH:mm:ss}|Pending";

                LinkedList<string> lines = new LinkedList<string>();
                if (File.Exists(filePath))
                {
                    lines = new LinkedList<string>(File.ReadAllLines(filePath));
                }

                // Check if request already exists
                bool requestExists = lines.Any(line =>
                    line.StartsWith($"{fromUsername}|{toUsername}|") ||
                    line.StartsWith($"{toUsername}|{fromUsername}|"));

                if (!requestExists)
                {
                    lines.AddLast(requestData);
                    File.WriteAllLines(filePath, lines);
                    Console.WriteLine($"Saved friend request: {fromUsername} -> {toUsername}");
                }
                else
                {
                    Console.WriteLine($"Friend request already exists: {fromUsername} -> {toUsername}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving friend request: {ex.Message}");
                throw;
            }
        }

        public bool FriendRequestExists(string fromUsername, string toUsername)
        {
            try
            {
                string filePath = Path.Combine(basePath, "friend_requests.txt");
                if (!File.Exists(filePath)) return false;

                var lines = File.ReadAllLines(filePath);
                return lines.Any(line =>
                    (line.StartsWith($"{fromUsername}|{toUsername}|") ||
                     line.StartsWith($"{toUsername}|{fromUsername}|")) &&
                    line.EndsWith("Pending"));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking friend request: {ex.Message}");
                return false;
            }
        }

        public void RemoveFriendRequest(string fromUsername, string toUsername)
        {
            try
            {
                string filePath = Path.Combine(basePath, "friend_requests.txt");
                if (!File.Exists(filePath)) return;

                var lines = new LinkedList<string>(File.ReadAllLines(filePath));
                int removed = 0;
                var node = lines.First;
                while (node != null)
                {
                    var next = node.Next;
                    if (node.Value.StartsWith($"{fromUsername}|{toUsername}|") ||
                        node.Value.StartsWith($"{toUsername}|{fromUsername}|"))
                    {
                        lines.Remove(node);
                        removed++;
                    }
                    node = next;
                }

                if (removed > 0)
                {
                    File.WriteAllLines(filePath, lines);
                    Console.WriteLine($"Removed friend request: {fromUsername} <-> {toUsername}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error removing friend request: {ex.Message}");
                throw;
            }
        }

        public LinkedList<FriendRequest> GetPendingFriendRequests(string username)
        {
            LinkedList<FriendRequest> requests = new LinkedList<FriendRequest>();
            try
            {
                string filePath = Path.Combine(basePath, "friend_requests.txt");
                if (!File.Exists(filePath)) return requests;

                var lines = File.ReadAllLines(filePath);
                foreach (var line in lines)
                {
                    string[] parts = line.Split('|');
                    if (parts.Length >= 4 && parts[3] == "Pending")
                    {
                        if (parts[1] == username) // parts[0] = fromUser, parts[1] = toUser
                        {
                            requests.AddLast(new FriendRequest
                            {
                                FromUser = parts[0],
                                ToUser = parts[1],
                                SentAt = DateTime.Parse(parts[2]),
                                Status = RequestStatus.Pending
                            });
                        }
                    }
                }
                Console.WriteLine($"Found {requests.Count} pending friend requests for {username}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting friend requests: {ex.Message}");
            }

            return requests;
        }

        public void SaveUser(User user)
        {
            try
            {
                string filePath = Path.Combine(basePath, "users.txt");
                // Include additional profile fields
                string userData = $"{user.Username}|{user.Password}|{user.Email}|{user.ProfilePicture}|{user.JoinDate:yyyy-MM-dd HH:mm:ss}|{user.Bio}|{user.Location}|{user.BirthDate:yyyy-MM-dd}|{user.Website}";

                LinkedList<string> lines = new LinkedList<string>();
                if (File.Exists(filePath))
                {
                    lines = new LinkedList<string>(File.ReadAllLines(filePath));

                    bool found = false;
                    var node = lines.First;
                    while (node != null)
                    {
                        string[] parts = node.Value.Split('|');
                        if (parts[0] == user.Username)
                        {
                            node.Value = userData;
                            found = true;
                            break;
                        }
                        node = node.Next;
                    }

                    if (!found)
                    {
                        lines.AddLast(userData);
                    }
                }
                else
                {
                    lines.AddLast(userData);
                }

                File.WriteAllLines(filePath, lines);
                SaveUserFriends(user);
                Console.WriteLine($"Saved user: {user.Username}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving user: {ex.Message}");
                throw;
            }
        }

        public User GetUser(string username)
        {
            try
            {
                string filePath = Path.Combine(basePath, "users.txt");
                if (!File.Exists(filePath)) return null;

                var lines = File.ReadAllLines(filePath);
                foreach (var line in lines)
                {
                    string[] parts = line.Split('|');
                    if (parts[0] == username)
                    {
                        var user = new User
                        {
                            Username = parts[0],
                            Password = parts[1],
                            Email = parts[2],
                            ProfilePicture = parts[3],
                            JoinDate = DateTime.Parse(parts[4])
                        };

                        // Load additional fields if they exist
                        if (parts.Length > 5) user.Bio = parts[5] ?? "";
                        if (parts.Length > 6) user.Location = parts[6] ?? "";
                        if (parts.Length > 7 && DateTime.TryParse(parts[7], out DateTime birthDate))
                            user.BirthDate = birthDate;
                        if (parts.Length > 8) user.Website = parts[8] ?? "";

                        return user;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting user: {ex.Message}");
            }

            return null;
        }

        public LinkedList<User> GetAllUsers()
        {
            LinkedList<User> users = new LinkedList<User>();
            try
            {
                string filePath = Path.Combine(basePath, "users.txt");

                if (File.Exists(filePath))
                {
                    var lines = File.ReadAllLines(filePath);
                    foreach (var line in lines)
                    {
                        string[] parts = line.Split('|');
                        if (parts.Length >= 5)
                        {
                            var user = new User
                            {
                                Username = parts[0],
                                Password = parts[1],
                                Email = parts[2],
                                ProfilePicture = parts[3],
                                JoinDate = DateTime.Parse(parts[4])
                            };

                            if (parts.Length > 5) user.Bio = parts[5] ?? "";
                            if (parts.Length > 6) user.Location = parts[6] ?? "";
                            if (parts.Length > 7 && DateTime.TryParse(parts[7], out DateTime birthDate))
                                user.BirthDate = birthDate;
                            if (parts.Length > 8) user.Website = parts[8] ?? "";

                            users.AddLast(user);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting all users: {ex.Message}");
            }

            return users;
        }

        private void SaveUserFriends(User user)
        {
            try
            {
                string filePath = Path.Combine(basePath, "friends.txt");
                LinkedList<string> lines = new LinkedList<string>();

                if (File.Exists(filePath))
                {
                    lines = new LinkedList<string>(File.ReadAllLines(filePath));
                    
                    var node = lines.First;
                    while (node != null)
                    {
                        var next = node.Next;
                        if (node.Value.StartsWith(user.Username + "|"))
                        {
                            lines.Remove(node);
                        }
                        node = next;
                    }
                }

                string[] friends = user.Friends.ToArray();
                foreach (string friend in friends)
                {
                    lines.AddLast($"{user.Username}|{friend}");
                }

                File.WriteAllLines(filePath, lines);
                Console.WriteLine($"Saved {friends.Length} friends for {user.Username}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving friends: {ex.Message}");
            }
        }

        public void LoadUserFriends(User user)
        {
            try
            {
                string filePath = Path.Combine(basePath, "friends.txt");
                if (!File.Exists(filePath)) return;

                var lines = File.ReadAllLines(filePath);
                foreach (var line in lines)
                {
                    string[] parts = line.Split('|');
                    if (parts[0] == user.Username)
                    {
                        user.Friends.AddFriend(parts[1]);
                    }
                }
                Console.WriteLine($"Loaded {user.Friends.Count} friends for {user.Username}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading friends: {ex.Message}");
            }
        }

        // Post Management 
        public void SavePost(Post post)
        {
            try
            {
                DebugPostSave(post);

                string filePath = Path.Combine(basePath, "posts.txt");
                string postData = $"{post.PostId}|{post.Username}|{post.Content}|{post.Timestamp:yyyy-MM-dd HH:mm:ss}|{post.Likes}|{post.IsLiked}";

                LinkedList<string> lines = new LinkedList<string>();
                if (File.Exists(filePath))
                {
                    lines = new LinkedList<string>(File.ReadAllLines(filePath));

                    bool found = false;
                    var node = lines.First;
                    while (node != null)
                    {
                        string[] parts = node.Value.Split('|');
                        if (parts[0] == post.PostId)
                        {
                            node.Value = postData;
                            found = true;
                            break;
                        }
                        node = node.Next;
                    }

                    if (!found)
                    {
                        lines.AddLast(postData);
                    }
                }
                else
                {
                    lines.AddLast(postData);
                }

                File.WriteAllLines(filePath, lines);
                SavePostComments(post);
                Console.WriteLine($"Saved post by {post.Username}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving post: {ex.Message}");
            }
        }

        public LinkedList<Post> GetAllPosts()
        {
            LinkedList<Post> posts = new LinkedList<Post>();
            try
            {
                string filePath = Path.Combine(basePath, "posts.txt");

                if (File.Exists(filePath))
                {
                    var lines = File.ReadAllLines(filePath);
                    foreach (var line in lines)
                    {
                        string[] parts = line.Split('|');
                        if (parts.Length >= 6)
                        {
                            Post post = new Post
                            {
                                PostId = parts[0],
                                Username = parts[1],
                                Content = parts[2],
                                Timestamp = DateTime.Parse(parts[3]),
                                Likes = int.Parse(parts[4]),
                                IsLiked = bool.Parse(parts[5])
                            };
                            LoadPostComments(post);
                            posts.AddLast(post);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting all posts: {ex.Message}");
            }

            return posts;
        }

        public void UpdatePost(Post updatedPost)
        {
            try
            {
                string filePath = Path.Combine(basePath, "posts.txt");
                if (!File.Exists(filePath)) return;

                var lines = new LinkedList<string>(File.ReadAllLines(filePath));
                var node = lines.First;
                while (node != null)
                {
                    string[] parts = node.Value.Split('|');
                    if (parts[0] == updatedPost.PostId)
                    {
                        node.Value = $"{updatedPost.PostId}|{updatedPost.Username}|{updatedPost.Content}|{updatedPost.Timestamp:yyyy-MM-dd HH:mm:ss}|{updatedPost.Likes}|{updatedPost.IsLiked}";
                        break;
                    }
                    node = node.Next;
                }

                File.WriteAllLines(filePath, lines);
                SavePostComments(updatedPost);
                Console.WriteLine($"Updated post: {updatedPost.PostId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating post: {ex.Message}");
            }
        }

        public void DeletePost(string postId)
        {
            try
            {
                string filePath = Path.Combine(basePath, "posts.txt");
                if (!File.Exists(filePath)) return;

                var lines = new LinkedList<string>(File.ReadAllLines(filePath));
                var node = lines.First;
                while (node != null)
                {
                    var next = node.Next;
                    if (node.Value.StartsWith(postId + "|"))
                    {
                        lines.Remove(node);
                    }
                    node = next;
                }
                File.WriteAllLines(filePath, lines);

                DeletePostComments(postId);
                Console.WriteLine($"Deleted post: {postId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting post: {ex.Message}");
            }
        }

        private void SavePostComments(Post post)
        {
            try
            {
                string filePath = Path.Combine(basePath, "comments.txt");
                LinkedList<string> lines = new LinkedList<string>();

                if (File.Exists(filePath))
                {
                    lines = new LinkedList<string>(File.ReadAllLines(filePath));
                    var node = lines.First;
                    while (node != null)
                    {
                        var next = node.Next;
                        if (node.Value.StartsWith(post.PostId + "|"))
                        {
                            lines.Remove(node);
                        }
                        node = next;
                    }
                }

                foreach (var comment in post.Comments)
                {
                    string commentData = $"{post.PostId}|{comment.CommentId}|{comment.Username}|{comment.Content}|{comment.Timestamp:yyyy-MM-dd HH:mm:ss}";
                    lines.AddLast(commentData);
                }

                File.WriteAllLines(filePath, lines);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving comments: {ex.Message}");
            }
        }

        private void LoadPostComments(Post post)
        {
            try
            {
                string filePath = Path.Combine(basePath, "comments.txt");
                if (!File.Exists(filePath)) return;

                var lines = File.ReadAllLines(filePath);
                foreach (var line in lines)
                {
                    string[] parts = line.Split('|');
                    if (parts.Length >= 5 && parts[0] == post.PostId)
                    {
                        Comment comment = new Comment(parts[2], parts[3])
                        {
                            CommentId = parts[1],
                            Timestamp = DateTime.Parse(parts[4])
                        };
                        post.Comments.AddLast(comment);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading comments: {ex.Message}");
            }
        }

        private void DeletePostComments(string postId)
        {
            try
            {
                string filePath = Path.Combine(basePath, "comments.txt");
                if (!File.Exists(filePath)) return;

                var lines = new LinkedList<string>(File.ReadAllLines(filePath));
                var node = lines.First;
                while (node != null)
                {
                    var next = node.Next;
                    if (node.Value.StartsWith(postId + "|"))
                    {
                        lines.Remove(node);
                    }
                    node = next;
                }
                File.WriteAllLines(filePath, lines);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting comments: {ex.Message}");
            }
        }

        public void AddCommentToPost(string postId, Comment comment)
        {
            try
            {
                var allPosts = GetAllPosts();
                var post = allPosts.FirstOrDefault(p => p.PostId == postId);
                if (post != null)
                {
                    post.Comments.AddLast(comment);
                    SavePostComments(post);
                    Console.WriteLine($"Added comment to post: {postId}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding comment: {ex.Message}");
            }
        }

        public void RemoveCommentFromPost(string postId, string commentId)
        {
            try
            {
                var allPosts = GetAllPosts();
                var post = allPosts.FirstOrDefault(p => p.PostId == postId);
                if (post != null)
                {
                    var comment = post.Comments.FirstOrDefault(c => c.CommentId == commentId);
                    if (comment != null)
                    {
                        post.Comments.Remove(comment);
                        SavePostComments(post);
                        Console.WriteLine($"Removed comment: {commentId}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error removing comment: {ex.Message}");
            }
        }

        public void DebugPostSave(Post post)
        {
            try
            {
                Console.WriteLine($"DEBUG - Saving Post:");
                Console.WriteLine($"  ID: {post.PostId}");
                Console.WriteLine($"  User: {post.Username}");
                Console.WriteLine($"  Content: {post.Content}");
                Console.WriteLine($"  Likes: {post.Likes}");
                Console.WriteLine($"  Comments: {post.Comments.Count}");
                Console.WriteLine($"  Timestamp: {post.Timestamp}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Debug error: {ex.Message}");
            }
        }
    }
}
