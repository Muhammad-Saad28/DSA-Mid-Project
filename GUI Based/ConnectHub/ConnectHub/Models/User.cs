using System;
using ConnectHub.DataStructures;

namespace ConnectHub.Models
{
    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string ProfilePicture { get; set; }
        public DateTime JoinDate { get; set; }
        public FriendList Friends { get; set; }
        public string Bio { get; set; }
        public string Location { get; set; }
        public DateTime? BirthDate { get; set; }
        public string Website { get; set; }

        public User()
        {
            Friends = new FriendList();
            JoinDate = DateTime.Now;
            ProfilePicture = "default";
            Bio = string.Empty;
            Location = string.Empty;
            Website = string.Empty;
        }

        public User(string username, string password, string email)
        {
            Username = username;
            Password = password;
            Email = email;
            Friends = new FriendList();
            JoinDate = DateTime.Now;
            ProfilePicture = "default";
            Bio = string.Empty;
            Location = string.Empty;
            Website = string.Empty;
        }

        public int ProfileCompletion => CalculateCompletion();

        private int CalculateCompletion()
        {
            int completed = 1; 
            if (!string.IsNullOrEmpty(Email)) completed++;
            if (!string.IsNullOrEmpty(Bio)) completed++;
            if (!string.IsNullOrEmpty(Location)) completed++;
            return (completed * 100) / 4;
        }

        public string GetProfileSummary()
        {
            return $"{Username} - {Friends.Count} friends - Joined {JoinDate:MMMM yyyy} - {ProfileCompletion}% complete";
        }

        public bool IsValid()
        {
            return !string.IsNullOrEmpty(Username) &&
                   !string.IsNullOrEmpty(Password) &&
                   !string.IsNullOrEmpty(Email);
        }
    }
}
