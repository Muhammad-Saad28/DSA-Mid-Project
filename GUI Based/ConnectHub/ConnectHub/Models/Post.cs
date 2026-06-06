using System;
using System.Collections.Generic;

namespace ConnectHub.Models
{
    public class Post
    {
        public string PostId { get; set; }
        public string Username { get; set; }
        public string Content { get; set; }
        public DateTime Timestamp { get; set; }
        public int Likes { get; set; }
        public LinkedList<Comment> Comments { get; set; }
        public bool IsLiked { get; set; }

        public Post()
        {
            PostId = Guid.NewGuid().ToString();
            Timestamp = DateTime.Now;
            Comments = new LinkedList<Comment>();
            Likes = 0;
            IsLiked = false;
        }

        public Post(string username, string content)
        {
            PostId = Guid.NewGuid().ToString();
            Username = username;
            Content = content;
            Timestamp = DateTime.Now;
            Comments = new LinkedList<Comment>();
            Likes = 0;
            IsLiked = false;
        }

        public void AddComment(Comment comment)
        {
            Comments.AddLast(comment);
        }

        public void RemoveComment(Comment comment)
        {
            Comments.Remove(comment);
        }

        public string GetDisplayTime()
        {
            var timeSpan = DateTime.Now - Timestamp;
            if (timeSpan.TotalMinutes < 1) return "Just now";
            if (timeSpan.TotalHours < 1) return $"{(int)timeSpan.TotalMinutes}m ago";
            if (timeSpan.TotalDays < 1) return $"{(int)timeSpan.TotalHours}h ago";
            return $"{(int)timeSpan.TotalDays}d ago";
        }
    }

    public class Comment
    {
        public string CommentId { get; set; }
        public string Username { get; set; }
        public string Content { get; set; }
        public DateTime Timestamp { get; set; }

        public Comment(string username, string content)
        {
            CommentId = Guid.NewGuid().ToString();
            Username = username;
            Content = content;
            Timestamp = DateTime.Now;
        }
    }
}
