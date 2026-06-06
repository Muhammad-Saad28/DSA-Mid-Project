using System;
using System.Drawing;
using System.Windows.Forms;
using ConnectHub.Models;
using ConnectHub.Services;

namespace ConnectHub.Forms
{
    public partial class NotificationsForm : Form
    {
        private User currentUser;
        private UserService userService;
        private ListBox notificationsList;

        public NotificationsForm(User user)
        {
            currentUser = user;
            userService = new UserService();
            InitializeComponents();
            LoadNotifications();
        }

        private void InitializeComponents()
        {
            // Form setup
            this.Text = "🔔 Notifications";
            this.Size = new Size(650, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.Black;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Title
            Label titleLabel = new Label();
            titleLabel.Text = "🔔 Notifications";
            titleLabel.Font = new Font("Arial", 18, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(20, 20);
            titleLabel.AutoSize = true;

            // Friend Requests Section
            GroupBox requestsGroup = new GroupBox();
            requestsGroup.Text = "📥 Friend Requests";
            requestsGroup.Location = new Point(20, 70);
            requestsGroup.Size = new Size(600, 350);
            requestsGroup.Font = new Font("Arial", 11, FontStyle.Bold);
            requestsGroup.ForeColor = Color.White;
            requestsGroup.BackColor = Color.FromArgb(30, 30, 30);

            notificationsList = new ListBox();
            notificationsList.Location = new Point(15, 30);
            notificationsList.Size = new Size(570, 250);
            notificationsList.Font = new Font("Arial", 10);
            notificationsList.BackColor = Color.FromArgb(50, 50, 50);
            notificationsList.ForeColor = Color.White;

            Button btnAccept = new Button();
            btnAccept.Text = "✅ Accept Request";
            btnAccept.Location = new Point(15, 295);
            btnAccept.Size = new Size(180, 40);
            btnAccept.BackColor = Color.FromArgb(40, 167, 69);
            btnAccept.ForeColor = Color.White;
            btnAccept.Font = new Font("Arial", 10, FontStyle.Bold);
            btnAccept.Click += BtnAccept_Click;

            Button btnDecline = new Button();
            btnDecline.Text = "❌ Decline Request";
            btnDecline.Location = new Point(205, 295);
            btnDecline.Size = new Size(180, 40);
            btnDecline.BackColor = Color.FromArgb(220, 53, 69);
            btnDecline.ForeColor = Color.White;
            btnDecline.Font = new Font("Arial", 10, FontStyle.Bold);
            btnDecline.Click += BtnDecline_Click;

            Button btnRefresh = new Button();
            btnRefresh.Text = "🔄 Refresh";
            btnRefresh.Location = new Point(395, 295);
            btnRefresh.Size = new Size(190, 40);
            btnRefresh.BackColor = Color.FromArgb(67, 97, 238);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Font = new Font("Arial", 10, FontStyle.Bold);
            btnRefresh.Click += (s, e) => LoadNotifications();

            requestsGroup.Controls.AddRange(new Control[] { 
                notificationsList, btnAccept, btnDecline, btnRefresh 
            });

            // Close button
            Button btnClose = new Button();
            btnClose.Text = "Close";
            btnClose.Location = new Point(275, 610);
            btnClose.Size = new Size(100, 40);
            btnClose.Font = new Font("Arial", 11);
            btnClose.BackColor = Color.FromArgb(108, 117, 125);
            btnClose.ForeColor = Color.White;
            btnClose.Click += (s, e) => this.Close();

            // Add controls to form
            this.Controls.Add(titleLabel);
            this.Controls.Add(requestsGroup);
            this.Controls.Add(btnClose);
        }

        private void LoadNotifications()
        {
            notificationsList.Items.Clear();
            // Get pending friend requests
            var pendingRequests = userService.GetPendingFriendRequests(currentUser.Username);
            if (pendingRequests.Count == 0)
            {
                notificationsList.Items.Add("No new notifications");
            }
            else
            {
                foreach (var request in pendingRequests)
                {
                    string timeAgo = GetTimeAgo(request.Timestamp);
                    notificationsList.Items.Add($"👥 {request.FromUser} sent you a friend request • {timeAgo}");
                }
            }
        }

        private string GetTimeAgo(DateTime timestamp)
        {
            TimeSpan diff = DateTime.Now - timestamp;
            
            if (diff.TotalMinutes < 1)
                return "just now";
            else if (diff.TotalMinutes < 60)
                return $"{(int)diff.TotalMinutes}m ago";
            else if (diff.TotalHours < 24)
                return $"{(int)diff.TotalHours}h ago";
            else if (diff.TotalDays < 7)
                return $"{(int)diff.TotalDays}d ago";
            else
                return timestamp.ToString("MMM dd");
        }

        private void BtnAccept_Click(object sender, EventArgs e)
        {
            if (notificationsList.SelectedItem is NotificationItem selectedItem &&
                selectedItem.Type == "FRIEND_REQUEST")
            {
                string fromUsername = selectedItem.Value;
                
                try
                {
                    if (userService.AcceptFriendRequest(fromUsername, currentUser.Username))
                    {
                        MessageBox.Show($"You are now friends with {fromUsername}! ✅", 
                            "Friend Added",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        // Refresh user data
                        currentUser = userService.Login(currentUser.Username, currentUser.Password);
                        LoadNotifications();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to accept friend request.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a friend request to accept.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDecline_Click(object sender, EventArgs e)
        {
            if (notificationsList.SelectedItem is NotificationItem selectedItem &&
                selectedItem.Type == "FRIEND_REQUEST")
            {
                string fromUsername = selectedItem.Value;
                
                DialogResult result = MessageBox.Show(
                    $"Decline friend request from {fromUsername}?",
                    "Confirm Decline", 
                    MessageBoxButtons.YesNo, 
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    if (userService.DeclineFriendRequest(fromUsername, currentUser.Username))
                    {
                        MessageBox.Show($"Friend request from {fromUsername} declined.", 
                            "Request Declined",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadNotifications();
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

        // Helper class for notification items
        private class NotificationItem
        {
            public string Text { get; set; }
            public string Value { get; set; }
            public string Type { get; set; }

            public NotificationItem(string text, string value, string type)
            {
                Text = text;
                Value = value;
                Type = type;
            }

            public override string ToString()
            {
                return Text;
            }
        }
    }
}
