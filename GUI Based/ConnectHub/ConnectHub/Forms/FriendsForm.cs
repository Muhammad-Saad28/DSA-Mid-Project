using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ConnectHub.Models;
using ConnectHub.Services;
using ConnectHub.DataStructures;

namespace ConnectHub.Forms
{
    public partial class FriendsForm : Form
    {
        private User currentUser;
        private UserService userService;
        private FeedService feedService;

        private ListBox friendsList;
        private TextBox txtSearchFriend;
        private ListBox searchResults;

        // NEW: Friend requests tab
        private ListBox pendingRequestsList;
        private TabControl tabControl;

        public FriendsForm(User user)
        {
            currentUser = user;
            userService = new UserService();
            InitializeComponents();
            LoadFriends();
            LoadPendingRequests(); // NEW: Load friend requests
        }

        // FeedService for undo functionality
        public FriendsForm(User user, FeedService feedService)
        {
            currentUser = user;
            userService = new UserService();
            this.feedService = feedService;
            InitializeComponents();
            LoadFriends();
            LoadPendingRequests(); // NEW: Load friend requests
        }

        private void InitializeComponents()
        {
            // Form setup
            this.Text = $"Friends - {currentUser.Username}";
            this.Size = new Size(600, 700); // Increased height for tabs
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.Black;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Title
            Label titleLabel = new Label();
            titleLabel.Text = "👥 Friends Management";
            titleLabel.Font = new Font("Arial", 16, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(20, 20);
            titleLabel.AutoSize = true;

            // NEW: Tab Control
            tabControl = new TabControl();
            tabControl.Location = new Point(20, 60);
            tabControl.Size = new Size(550, 550);
            tabControl.Font = new Font("Arial", 10);
            tabControl.Appearance = TabAppearance.FlatButtons;

            // Tab 1: My Friends
            TabPage friendsTab = new TabPage("My Friends");
            friendsTab.BackColor = Color.Black;
            friendsTab.ForeColor = Color.White;

            // Friends List Section
            GroupBox friendsGroup = new GroupBox();
            friendsGroup.Text = "Your Friends";
            friendsGroup.Location = new Point(10, 10);
            friendsGroup.Size = new Size(520, 400);
            friendsGroup.Font = new Font("Arial", 10, FontStyle.Bold);
            friendsGroup.ForeColor = Color.White;
            friendsGroup.BackColor = Color.FromArgb(30, 30, 30);

            friendsList = new ListBox();
            friendsList.Location = new Point(10, 25);
            friendsList.Size = new Size(500, 250);
            friendsList.Font = new Font("Arial", 10);
            friendsList.BackColor = Color.FromArgb(50, 50, 50);
            friendsList.ForeColor = Color.White;

            Button btnRemoveFriend = new Button();
            btnRemoveFriend.Text = "🗑️ Remove Selected Friend";
            btnRemoveFriend.Location = new Point(10, 285);
            btnRemoveFriend.Size = new Size(250, 35);
            btnRemoveFriend.BackColor = Color.FromArgb(220, 53, 69);
            btnRemoveFriend.ForeColor = Color.White;
            btnRemoveFriend.Font = new Font("Arial", 10);
            btnRemoveFriend.Click += btnRemoveFriend_Click;

            Button btnSortAZ = new Button();
            btnSortAZ.Text = "🔤 Sort A-Z";
            btnSortAZ.Location = new Point(270, 285);
            btnSortAZ.Size = new Size(115, 35);
            btnSortAZ.Font = new Font("Arial", 10);
            btnSortAZ.BackColor = Color.FromArgb(67, 97, 238);
            btnSortAZ.ForeColor = Color.White;
            btnSortAZ.Click += (s, e) => SortFriendsAZ();

            Button btnSortZA = new Button();
            btnSortZA.Text = "🔤 Sort Z-A";
            btnSortZA.Location = new Point(395, 285);
            btnSortZA.Size = new Size(115, 35);
            btnSortZA.Font = new Font("Arial", 10);
            btnSortZA.BackColor = Color.FromArgb(67, 97, 238);
            btnSortZA.ForeColor = Color.White;
            btnSortZA.Click += (s, e) => SortFriendsZA();

            // Smart Suggestions Button
            Button btnSmartSuggestions = new Button();
            btnSmartSuggestions.Text = "💡 Smart Suggestions";
            btnSmartSuggestions.Location = new Point(10, 330);
            btnSmartSuggestions.Size = new Size(500, 35);
            btnSmartSuggestions.Font = new Font("Arial", 10);
            btnSmartSuggestions.BackColor = Color.FromArgb(75, 181, 67);
            btnSmartSuggestions.ForeColor = Color.White;
            btnSmartSuggestions.Click += (s, e) => ShowSmartSuggestions();

            friendsGroup.Controls.AddRange(new Control[] { friendsList, btnRemoveFriend, btnSortAZ, btnSortZA, btnSmartSuggestions });
            friendsTab.Controls.Add(friendsGroup);

            // Tab 2: Friend Requests
            TabPage requestsTab = new TabPage("Friend Requests");
            requestsTab.BackColor = Color.Black;
            requestsTab.ForeColor = Color.White;

            GroupBox requestsGroup = new GroupBox();
            requestsGroup.Text = "📥 Pending Friend Requests";
            requestsGroup.Location = new Point(10, 10);
            requestsGroup.Size = new Size(520, 400);
            requestsGroup.Font = new Font("Arial", 10, FontStyle.Bold);
            requestsGroup.ForeColor = Color.White;
            requestsGroup.BackColor = Color.FromArgb(30, 30, 30);

            pendingRequestsList = new ListBox();
            pendingRequestsList.Location = new Point(10, 25);
            pendingRequestsList.Size = new Size(500, 250);
            pendingRequestsList.Font = new Font("Arial", 10);
            pendingRequestsList.BackColor = Color.FromArgb(50, 50, 50);
            pendingRequestsList.ForeColor = Color.White;

            Button btnAcceptRequest = new Button();
            btnAcceptRequest.Text = "✅ Accept Request";
            btnAcceptRequest.Location = new Point(10, 285);
            btnAcceptRequest.Size = new Size(160, 35);
            btnAcceptRequest.BackColor = Color.FromArgb(40, 167, 69);
            btnAcceptRequest.ForeColor = Color.White;
            btnAcceptRequest.Font = new Font("Arial", 10);
            btnAcceptRequest.Click += btnAcceptRequest_Click;

            Button btnDeclineRequest = new Button();
            btnDeclineRequest.Text = "❌ Decline Request";
            btnDeclineRequest.Location = new Point(180, 285);
            btnDeclineRequest.Size = new Size(160, 35);
            btnDeclineRequest.BackColor = Color.FromArgb(220, 53, 69);
            btnDeclineRequest.ForeColor = Color.White;
            btnDeclineRequest.Font = new Font("Arial", 10);
            btnDeclineRequest.Click += btnDeclineRequest_Click;

            Button btnRefreshRequests = new Button();
            btnRefreshRequests.Text = "🔄 Refresh";
            btnRefreshRequests.Location = new Point(350, 285);
            btnRefreshRequests.Size = new Size(160, 35);
            btnRefreshRequests.Font = new Font("Arial", 10);
            btnRefreshRequests.BackColor = Color.FromArgb(67, 97, 238);
            btnRefreshRequests.ForeColor = Color.White;
            btnRefreshRequests.Click += (s, e) => LoadPendingRequests();

            requestsGroup.Controls.AddRange(new Control[] {
                pendingRequestsList, btnAcceptRequest, btnDeclineRequest, btnRefreshRequests
            });
            requestsTab.Controls.Add(requestsGroup);

            // Tab 3: Search & Add Friends
            TabPage searchTab = new TabPage("Search & Add");
            searchTab.BackColor = Color.Black;
            searchTab.ForeColor = Color.White;

            GroupBox searchGroup = new GroupBox();
            searchGroup.Text = "🔍 Search & Add Friends";
            searchGroup.Location = new Point(10, 10);
            searchGroup.Size = new Size(520, 400);
            searchGroup.Font = new Font("Arial", 10, FontStyle.Bold);
            searchGroup.ForeColor = Color.White;
            searchGroup.BackColor = Color.FromArgb(30, 30, 30);

            Label searchLabel = new Label();
            searchLabel.Text = "Search Users:";
            searchLabel.Location = new Point(10, 25);
            searchLabel.Size = new Size(100, 20);
            searchLabel.Font = new Font("Arial", 9);
            searchLabel.ForeColor = Color.White;

            txtSearchFriend = new TextBox();
            txtSearchFriend.Location = new Point(120, 22);
            txtSearchFriend.Size = new Size(300, 25);
            txtSearchFriend.Font = new Font("Arial", 10);
            txtSearchFriend.TextChanged += txtSearchFriend_TextChanged;
            txtSearchFriend.BackColor = Color.FromArgb(50, 50, 50);
            txtSearchFriend.ForeColor = Color.White;

            Label resultsLabel = new Label();
            resultsLabel.Text = "Results:";
            resultsLabel.Location = new Point(10, 60);
            resultsLabel.Size = new Size(80, 20);
            resultsLabel.Font = new Font("Arial", 9);
            resultsLabel.ForeColor = Color.White;

            searchResults = new ListBox();
            searchResults.Location = new Point(120, 55);
            searchResults.Size = new Size(300, 200);
            searchResults.Font = new Font("Arial", 10);
            searchResults.BackColor = Color.FromArgb(50, 50, 50);
            searchResults.ForeColor = Color.White;

            Button btnSendRequest = new Button();
            btnSendRequest.Text = "📤 Send Friend Request";
            btnSendRequest.Location = new Point(430, 55);
            btnSendRequest.Size = new Size(80, 200);
            btnSendRequest.BackColor = Color.FromArgb(75, 181, 67);
            btnSendRequest.ForeColor = Color.White;
            btnSendRequest.Font = new Font("Arial", 10);
            btnSendRequest.Click += btnSendRequest_Click;

            // Instructions
            Label instructions = new Label();
            instructions.Text = "💡 How to add friends:\n1. Search for users\n2. Select a user\n3. Send friend request\n4. Wait for them to accept";
            instructions.Location = new Point(120, 265);
            instructions.Size = new Size(390, 80);
            instructions.Font = new Font("Arial", 9);
            instructions.ForeColor = Color.LightGray;
            instructions.BackColor = Color.FromArgb(30, 30, 30);

            searchGroup.Controls.AddRange(new Control[] {
                searchLabel, txtSearchFriend, resultsLabel, searchResults,
                btnSendRequest, instructions
            });
            searchTab.Controls.Add(searchGroup);

            // Add tabs to tab control
            tabControl.TabPages.Add(friendsTab);
            tabControl.TabPages.Add(requestsTab);
            tabControl.TabPages.Add(searchTab);

            // Close button
            Button btnClose = new Button();
            btnClose.Text = "Close";
            btnClose.Location = new Point(250, 620);
            btnClose.Size = new Size(100, 35);
            btnClose.Font = new Font("Arial", 10);
            btnClose.BackColor = Color.FromArgb(108, 117, 125);
            btnClose.ForeColor = Color.White;
            btnClose.Click += btnClose_Click;

            // Add controls to form
            this.Controls.Add(titleLabel);
            this.Controls.Add(tabControl);
            this.Controls.Add(btnClose);
        }

        private void LoadFriends()
        {
            friendsList.Items.Clear();
            string[] friends = currentUser.Friends.ToArray();

            if (friends.Length == 0)
            {
                friendsList.Items.Add("No friends yet. Send friend requests to connect!");
                return;
            }

            string[] sortedFriends = SortingAlgorithms.BubbleSortFriends(friends);

            foreach (string friend in sortedFriends)
            {
                friendsList.Items.Add($"👤 {friend}");
            }
        }

        // NEW: Load pending friend requests
        private void LoadPendingRequests()
        {
            pendingRequestsList.Items.Clear();
            var requests = userService.GetPendingFriendRequests(currentUser.Username);

            if (requests.Count == 0)
            {
                pendingRequestsList.Items.Add("No pending friend requests.");
                return;
            }

            foreach (var request in requests)
            {
                string displayText = $"👤 {request.FromUser} - Sent {request.SentAt:MM/dd HH:mm}";
                pendingRequestsList.Items.Add(new ListItem(displayText, request.FromUser));
            }
        }

        // NEW: Show smart friend suggestions
        private void ShowSmartSuggestions()
        {
            var suggestions = userService.GetSmartFriendSuggestions(currentUser, 10);

            Form suggestionsForm = new Form();
            suggestionsForm.Text = "💡 Smart Friend Suggestions";
            suggestionsForm.Size = new Size(400, 500);
            suggestionsForm.StartPosition = FormStartPosition.CenterParent;
            suggestionsForm.BackColor = Color.Black;
            suggestionsForm.FormBorderStyle = FormBorderStyle.FixedDialog;

            Label titleLabel = new Label();
            titleLabel.Text = "People You May Know";
            titleLabel.Font = new Font("Arial", 14, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(20, 20);
            titleLabel.AutoSize = true;

            ListBox suggestionsList = new ListBox();
            suggestionsList.Location = new Point(20, 60);
            suggestionsList.Size = new Size(340, 300);
            suggestionsList.Font = new Font("Arial", 10);
            suggestionsList.BackColor = Color.FromArgb(50, 50, 50);
            suggestionsList.ForeColor = Color.White;

            if (suggestions.Count == 0)
            {
                suggestionsList.Items.Add("No suggestions available right now.");
                suggestionsList.Items.Add("Add more friends to get better suggestions!");
            }
            else
            {
                foreach (var user in suggestions)
                {
                    string completion = user.ProfileCompletion >= 75 ? "✅" : "📝";
                    suggestionsList.Items.Add(new ListItem(
                        $"{completion} {user.Username} - {user.ProfileCompletion}% complete",
                        user.Username
                    ));
                }
            }

            Button btnSendRequest = new Button();
            btnSendRequest.Text = "📤 Send Friend Request";
            btnSendRequest.Location = new Point(20, 380);
            btnSendRequest.Size = new Size(340, 35);
            btnSendRequest.BackColor = Color.FromArgb(75, 181, 67);
            btnSendRequest.ForeColor = Color.White;
            btnSendRequest.Font = new Font("Arial", 10);
            btnSendRequest.Click += (s, e) =>
            {
                if (suggestionsList.SelectedItem is ListItem selected)
                {
                    SendFriendRequest(selected.Value);
                    suggestionsForm.Close();
                }
                else
                {
                    MessageBox.Show("Please select a user to send a friend request.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            Button btnClose = new Button();
            btnClose.Text = "Close";
            btnClose.Location = new Point(20, 425);
            btnClose.Size = new Size(340, 30);
            btnClose.Font = new Font("Arial", 10);
            btnClose.BackColor = Color.FromArgb(108, 117, 125);
            btnClose.ForeColor = Color.White;
            btnClose.Click += (s, e) => suggestionsForm.Close();

            suggestionsForm.Controls.AddRange(new Control[] {
                titleLabel, suggestionsList, btnSendRequest, btnClose
            });
            suggestionsForm.ShowDialog();
        }

        // NEW: Send friend request
        private void btnSendRequest_Click(object sender, EventArgs e)
        {
            if (searchResults.SelectedItem != null &&
                searchResults.SelectedItem.ToString() != "No users found" &&
                !searchResults.SelectedItem.ToString().StartsWith("Type at least"))
            {
                string friendUsername = searchResults.SelectedItem.ToString().Replace("👤 ", "").Trim();
                SendFriendRequest(friendUsername);
            }
            else
            {
                MessageBox.Show("Please select a user to send a friend request.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void SendFriendRequest(string friendUsername)
        {
            try
            {
                if (userService.SendFriendRequest(currentUser.Username, friendUsername))
                {
                    MessageBox.Show($"Friend request sent to {friendUsername}! ✅\n\nThey will need to accept your request.", "Request Sent",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Remove from search results
                    searchResults.Items.Remove(searchResults.SelectedItem);

                    // Add to undo stack if available
                    if (feedService != null)
                    {
                        feedService.AddToUndoStack("FRIEND_REQUEST", friendUsername);
                    }
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Cannot Send Request",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to send friend request.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // NEW: Accept friend request
        private void btnAcceptRequest_Click(object sender, EventArgs e)
        {
            if (pendingRequestsList.SelectedItem is ListItem selectedItem &&
                !pendingRequestsList.SelectedItem.ToString().Contains("No pending"))
            {
                string fromUsername = selectedItem.Value;
                DialogResult result = MessageBox.Show($"Accept friend request from {fromUsername}?",
                    "Confirm Acceptance", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        if (userService.AcceptFriendRequest(fromUsername, currentUser.Username))
                        {
                            MessageBox.Show($"You are now friends with {fromUsername}! ✅", "Friend Added",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadPendingRequests();
                            LoadFriends(); // Refresh friends list
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Failed to accept friend request.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a friend request to accept.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // NEW: Decline friend request
        private void btnDeclineRequest_Click(object sender, EventArgs e)
        {
            if (pendingRequestsList.SelectedItem is ListItem selectedItem &&
                !pendingRequestsList.SelectedItem.ToString().Contains("No pending"))
            {
                string fromUsername = selectedItem.Value;
                DialogResult result = MessageBox.Show($"Decline friend request from {fromUsername}?",
                    "Confirm Decline", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    if (userService.DeclineFriendRequest(fromUsername, currentUser.Username))
                    {
                        MessageBox.Show($"Friend request from {fromUsername} declined.", "Request Declined",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPendingRequests();
                    }
                    else
                    {
                        MessageBox.Show("Failed to decline friend request.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a friend request to decline.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Rest of the methods remain the same but updated for new structure
        private void SortFriendsAZ()
        {
            friendsList.Items.Clear();
            string[] friends = currentUser.Friends.ToArray();
            string[] sortedFriends = SortingAlgorithms.BubbleSortFriends(friends);

            foreach (string friend in sortedFriends)
            {
                friendsList.Items.Add($"👤 {friend}");
            }

            MessageBox.Show("Friends sorted A-Z!", "Sorted",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SortFriendsZA()
        {
            friendsList.Items.Clear();
            string[] friends = currentUser.Friends.ToArray();
            string[] sortedFriends = SortingAlgorithms.BubbleSortFriendsDescending(friends);

            foreach (string friend in sortedFriends)
            {
                friendsList.Items.Add($"👤 {friend}");
            }

            MessageBox.Show("Friends sorted Z-A!", "Sorted",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtSearchFriend_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearchFriend.Text.Trim();
            if (keyword.Length >= 2)
            {
                var results = userService.SearchUsers(keyword)
                    .Where(u => u.Username != currentUser.Username && !currentUser.Friends.Contains(u.Username))
                    .Select(u => u.Username)
                    .ToArray();

                searchResults.Items.Clear();

                if (results.Length > 0)
                {
                    foreach (string username in results)
                    {
                        searchResults.Items.Add($"👤 {username}");
                    }
                }
                else
                {
                    searchResults.Items.Add("No users found");
                }
            }
            else
            {
                searchResults.Items.Clear();
                searchResults.Items.Add("Type at least 2 characters to search");
            }
        }

        private void btnRemoveFriend_Click(object sender, EventArgs e)
        {
            if (friendsList.SelectedItem != null &&
                !friendsList.SelectedItem.ToString().Contains("No friends yet"))
            {
                string friendUsername = friendsList.SelectedItem.ToString().Replace("👤 ", "").Trim();
                DialogResult result = MessageBox.Show($"Are you sure you want to remove {friendUsername} from friends?",
                    "Confirm Removal", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    if (userService.RemoveFriend(currentUser, friendUsername))
                    {
                        MessageBox.Show($"Removed {friendUsername} from friends. ✅", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadFriends();
                    }
                    else
                    {
                        MessageBox.Show("Failed to remove friend.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a friend to remove.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Helper class for list items
        private class ListItem
        {
            public string Text { get; set; }
            public string Value { get; set; }

            public ListItem(string text, string value)
            {
                Text = text;
                Value = value;
            }

            public override string ToString()
            {
                return Text;
            }
        }
    }
}