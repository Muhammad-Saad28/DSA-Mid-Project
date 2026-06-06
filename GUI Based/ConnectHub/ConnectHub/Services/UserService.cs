using System;
using System.Collections.Generic;
using System.Linq;
using ConnectHub.Models;
using ConnectHub.DataStructures;

namespace ConnectHub.Services
{
    public class UserService
    {
        private FileDatabase database;
        private static LinkedList<User> userCache = new LinkedList<User>(); 

        public UserService()
        {
            database = new FileDatabase();
            Console.WriteLine("UserService initialized");
        }

        public bool RegisterUser(string username, string password, string email)
        {
            try
            {
                string usernameError = ValidationHelper.GetUsernameValidationMessage(username);
                if (usernameError != null)
                {
                    throw new ArgumentException(usernameError);
                }

                string passwordError = ValidationHelper.GetPasswordValidationMessage(password);
                if (passwordError != null)
                {
                    throw new ArgumentException(passwordError);
                }

                if (!ValidationHelper.IsValidEmail(email))
                {
                    throw new ArgumentException("Please enter a valid email address.");
                }

                if (database.GetUser(username) != null)
                {
                    throw new ArgumentException($"Username '{username}' is already taken. Please choose a different username.");
                }

                User newUser = new User(username, password, email);
                database.SaveUser(newUser);

                userCache.AddLast(newUser);

                Console.WriteLine($"Registered new user: {username}");
                return true;
            }
            catch (ArgumentException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error registering user: {ex.Message}");
                throw new Exception("Registration failed due to a system error. Please try again.");
            }
        }

        public User GetUser(string username)
        {
            try
            {
                var cachedUser = userCache.FirstOrDefault(u => u.Username == username);
                if (cachedUser != null)
                {
                    Console.WriteLine($"User {username} found in cache");
                    return cachedUser;
                }

                User user = database.GetUser(username);
                if (user != null)
                {
                    userCache.AddLast(user);
                    database.LoadUserFriends(user);
                    Console.WriteLine($"User {username} loaded and cached");
                }
                else
                {
                    Console.WriteLine($"User {username} not found");
                }

                return user;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting user: {ex.Message}");
                return null;
            }
        }

        public User Login(string username, string password)
        {
            try
            {
                User user = GetUser(username); 
                if (user != null && user.Password == password)
                {
                    database.LoadUserFriends(user);
                    Console.WriteLine($"User logged in: {username}");
                    return user;
                }
                Console.WriteLine($"Login failed for user: {username}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during login: {ex.Message}");
                return null;
            }
        }

        public bool UpdateProfile(User user)
        {
            try
            {
                if (!ValidationHelper.IsValidEmail(user.Email))
                {
                    throw new ArgumentException("Please enter a valid email address.");
                }

                database.SaveUser(user);

                var existingCache = userCache.FirstOrDefault(u => u.Username == user.Username);
                if (existingCache != null)
                {
                    userCache.Remove(existingCache);
                }
                userCache.AddLast(user);

                Console.WriteLine($"Profile updated for: {user.Username}");
                return true;
            }
            catch (ArgumentException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating profile: {ex.Message}");
                throw new Exception("Failed to update profile due to a system error.");
            }
        }

        public LinkedList<User> SearchUsers(string keyword)
        {
            try
            {
                var allUsers = database.GetAllUsers();
                var results = allUsers
                    .Where(u => u.Username.ToLower().Contains(keyword.ToLower()))
                    .ToList();

                Console.WriteLine($"Found {results.Count} users matching '{keyword}'");
                return new LinkedList<User>(results);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error searching users: {ex.Message}");
                return new LinkedList<User>();
            }
        }

        public bool SendFriendRequest(string fromUsername, string toUsername)
        {
            try
            {
                User toUser = GetUser(toUsername);
                if (toUser == null)
                {
                    throw new ArgumentException($"User '{toUsername}' not found.");
                }

                if (fromUsername == toUsername)
                {
                    throw new ArgumentException("Cannot send friend request to yourself.");
                }

                // Check if already friends
                User fromUser = GetUser(fromUsername);
                if (fromUser.Friends.Contains(toUsername))
                {
                    throw new ArgumentException($"You are already friends with {toUsername}.");
                }

                // Check if request already exists
                if (database.FriendRequestExists(fromUsername, toUsername))
                {
                    throw new ArgumentException($"Friend request already sent to {toUsername}.");
                }

                database.SaveFriendRequest(fromUsername, toUsername);
                Console.WriteLine($"Friend request sent from {fromUsername} to {toUsername}");
                return true;
            }
            catch (ArgumentException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending friend request: {ex.Message}");
                throw new Exception("Failed to send friend request due to a system error.");
            }
        }

        public bool AcceptFriendRequest(string fromUsername, string toUsername)
        {
            try
            {
                User toUser = GetUser(toUsername);
                User fromUser = GetUser(fromUsername);

                if (toUser == null || fromUser == null)
                {
                    throw new ArgumentException("User not found.");
                }

                // Add mutual friendship
                toUser.Friends.AddFriend(fromUsername);
                fromUser.Friends.AddFriend(toUsername);

                // Save both users
                database.SaveUser(toUser);
                database.SaveUser(fromUser);

                // Remove the friend request
                database.RemoveFriendRequest(fromUsername, toUsername);

                Console.WriteLine($"Friend request accepted: {fromUsername} and {toUsername} are now friends");
                return true;
            }
            catch (ArgumentException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error accepting friend request: {ex.Message}");
                throw new Exception("Failed to accept friend request due to a system error.");
            }
        }

        public bool DeclineFriendRequest(string fromUsername, string toUsername)
        {
            try
            {
                database.RemoveFriendRequest(fromUsername, toUsername);
                Console.WriteLine($"Friend request from {fromUsername} to {toUsername} declined");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error declining friend request: {ex.Message}");
                return false;
            }
        }

        public LinkedList<FriendRequest> GetPendingFriendRequests(string username)
        {
            try
            {
                return database.GetPendingFriendRequests(username);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting friend requests: {ex.Message}");
                return new LinkedList<FriendRequest>();
            }
        }

        public LinkedList<User> GetSmartFriendSuggestions(User currentUser, int maxSuggestions = 5)
        {
            try
            {
                var allUsers = database.GetAllUsers();
                var friendsOfFriends = new LinkedList<Tuple<string, int>>();

                // Count mutual friends for each potential suggestion
                foreach (string friend in currentUser.Friends.ToArray())
                {
                    User friendUser = GetUser(friend);
                    if (friendUser != null)
                    {
                        foreach (string friendOfFriend in friendUser.Friends.ToArray())
                        {
                            if (friendOfFriend != currentUser.Username &&
                                !currentUser.Friends.Contains(friendOfFriend))
                            {
                                var existing = friendsOfFriends.FirstOrDefault(x => x.Item1 == friendOfFriend);
                                if (existing != null)
                                {
                                    var newVal = new Tuple<string, int>(existing.Item1, existing.Item2 + 1);
                                    friendsOfFriends.Remove(existing);
                                    friendsOfFriends.AddLast(newVal);
                                }
                                else
                                {
                                    friendsOfFriends.AddLast(new Tuple<string, int>(friendOfFriend, 1));
                                }
                            }
                        }
                    }
                }

                // Get users with most mutual friends first
                var suggestions = friendsOfFriends
                    .OrderByDescending(x => x.Item2)
                    .Take(maxSuggestions)
                    .Select(x => GetUser(x.Item1))
                    .Where(u => u != null)
                    .ToList();

                // If not enough suggestions, add random users
                if (suggestions.Count < maxSuggestions)
                {
                    var additional = allUsers
                        .Where(u => u.Username != currentUser.Username &&
                                   !currentUser.Friends.Contains(u.Username) &&
                                   !suggestions.Any(s => s.Username == u.Username))
                        .Take(maxSuggestions - suggestions.Count)
                        .ToList();

                    suggestions.AddRange(additional);
                }

                Console.WriteLine($"Generated {suggestions.Count} smart friend suggestions for {currentUser.Username}");
                return new LinkedList<User>(suggestions);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting friend suggestions: {ex.Message}");
                return new LinkedList<User>();
            }
        }

        public bool AddFriend(User user, string friendUsername)
        {
            try
            {
                User friend = GetUser(friendUsername);
                if (friend == null)
                {
                    Console.WriteLine($"Friend {friendUsername} not found");
                    return false;
                }

                if (user.Username == friendUsername)
                {
                    Console.WriteLine("Cannot add yourself as friend");
                    return false;
                }

                user.Friends.AddFriend(friendUsername);
                database.SaveUser(user);
                Console.WriteLine($"Added friend: {friendUsername} to {user.Username}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding friend: {ex.Message}");
                return false;
            }
        }

        public bool RemoveFriend(User user, string friendUsername)
        {
            try
            {
                bool removed = user.Friends.RemoveFriend(friendUsername);
                if (removed)
                {
                    database.SaveUser(user);
                    Console.WriteLine($"Removed friend: {friendUsername} from {user.Username}");
                }
                return removed;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error removing friend: {ex.Message}");
                return false;
            }
        }

        public void ClearCache()
        {
            userCache.Clear();
            Console.WriteLine("User cache cleared");
        }
    }
}
