using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ConnectHub.Models;
using ConnectHub.Services;
using ConnectHub.DataStructures;
using ConnectHub.Forms;

namespace ConnectHub
{
    public partial class Form1 : Form
    {
        private User currentUser;
        private FeedService feedService;
        private PostService postService;
        private UserService userService;
        private LinkedList<Post> currentFeedPosts;
        private CustomStack<Post> navigationHistory;
        private int currentPostIndex = 0;

        // UI Components
        private Panel leftSidebar;
        private Panel rightSidebar;
        private Panel centerPanel;
        private Panel topBar;
        private FlowLayoutPanel feedPanel;
        private Panel postCreationPanel;
        private TextBox txtPostContent;

        public Form1(User user)
        {
            currentUser = user;
            feedService = new FeedService();
            postService = new PostService();
            userService = new UserService();
            currentFeedPosts = new LinkedList<Post>();
            navigationHistory = new CustomStack<Post>();

            InitializeComponents();
            LoadFeed();
            LoadFriendSuggestions();
        }

        private void InitializeComponents()
        {
            // Main Form
            this.Text = $"ConnectHub - {currentUser.Username}";
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.Black;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Create layout panels
            CreateTopBar();
            CreateLeftSidebar();
            CreateRightSidebar();
            CreateCenterPanel();
        }

        private void CreateTopBar()
        {
            topBar = new Panel();
            topBar.Size = new Size(1000, 70);
            topBar.BackColor = Color.FromArgb(30, 30, 30);
            topBar.Dock = DockStyle.Top;

            // User info on left
            Label userInfo = new Label();
            userInfo.Text = $"{currentUser.Username}";
            userInfo.Font = new Font("Arial", 12, FontStyle.Bold);
            userInfo.ForeColor = Color.White;
            userInfo.Location = new Point(20, 20);
            userInfo.AutoSize = true;

            // Stats
            Label statsLabel = new Label();
            statsLabel.Text = $"Posts: {postService.GetUserPosts(currentUser.Username).Count} | Friends: {currentUser.Friends.Count}";
            statsLabel.Font = new Font("Arial", 9);
            statsLabel.ForeColor = Color.White;
            statsLabel.Location = new Point(20, 45);
            statsLabel.AutoSize = true;

            // Logo/Center title
            Label titleLabel = new Label();
            titleLabel.Text = "ConnectHub";
            titleLabel.Font = new Font("Arial", 16, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(300, 20); // Centered better
            titleLabel.AutoSize = true;

            // Logout button on right 
            Button btnLogout = new Button();
            btnLogout.Text = "Logout";
            btnLogout.Location = new Point(580, 20);
            btnLogout.Size = new Size(100, 30);
            btnLogout.BackColor = Color.FromArgb(220, 53, 69); // Red color for logout
            btnLogout.ForeColor = Color.White;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Arial", 9, FontStyle.Bold);
            btnLogout.Click += (s, e) =>
            {
                DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    // Show login form and hide current form
                    LoginForm loginForm = new LoginForm();
                    loginForm.Show();
                    this.Hide(); // Hide current form instead of closing
                }
            };

            topBar.Controls.AddRange(new Control[] { userInfo, statsLabel, titleLabel, btnLogout });
            this.Controls.Add(topBar);
        }

        private void CreateLeftSidebar()
        {
            leftSidebar = new Panel();
            leftSidebar.Size = new Size(250, 730);
            leftSidebar.BackColor = Color.Black;
            leftSidebar.Location = new Point(0, 70);
            leftSidebar.Dock = DockStyle.Left;

            // Navigation Menu
            GroupBox navGroup = new GroupBox();
            navGroup.Text = "Navigation";
            navGroup.Location = new Point(10, 20);
            navGroup.Size = new Size(230, 300);
            navGroup.Font = new Font("Arial", 10, FontStyle.Bold);
            navGroup.ForeColor = Color.White;
            navGroup.BackColor = Color.FromArgb(30, 30, 30);

            Button[] navButtons = new Button[]
            {
                new Button { Text = "📰 My Feed", Tag = "FEED" },
                new Button { Text = "👥 Friends", Tag = "FRIENDS" },
                new Button { Text = "🔔 Notifications", Tag = "NOTIFICATIONS" },
                new Button { Text = "⚙️ Settings", Tag = "SETTINGS" }
            };

            for (int i = 0; i < navButtons.Length; i++)
            {
                navButtons[i].Location = new Point(10, 30 + (i * 45));
                navButtons[i].Size = new Size(210, 40);
                navButtons[i].Font = new Font("Arial", 10);
                navButtons[i].TextAlign = ContentAlignment.MiddleLeft;
                navButtons[i].FlatStyle = FlatStyle.Flat;
                navButtons[i].BackColor = Color.FromArgb(50, 50, 50);
                navButtons[i].ForeColor = Color.White;
                navButtons[i].Click += NavButton_Click;
                navGroup.Controls.Add(navButtons[i]);
            }

            // Footer links
            GroupBox footerGroup = new GroupBox();
            footerGroup.Text = "";
            footerGroup.Location = new Point(10, 650);
            footerGroup.Size = new Size(230, 70);
            footerGroup.Font = new Font("Arial", 8);
            footerGroup.BackColor = Color.Black;

            Label[] footerLinks = new Label[]
            {
                new Label { Text = "⚙️ Settings", ForeColor = Color.FromArgb(67, 97, 238) },
                new Label { Text = "💬 Support", ForeColor = Color.FromArgb(67, 97, 238) },
                new Label { Text = "❓ Help", ForeColor = Color.FromArgb(67, 97, 238) },
                new Label { Text = "🔒 Privacy & terms", ForeColor = Color.FromArgb(67, 97, 238) },
                new Label { Text = "© 2024 ConnectHub", ForeColor = Color.Gray }
            };

            for (int i = 0; i < footerLinks.Length; i++)
            {
                footerLinks[i].Location = new Point(10, 10 + (i * 15));
                footerLinks[i].AutoSize = true;
                footerLinks[i].Font = new Font("Arial", 8);
                footerLinks[i].Cursor = Cursors.Hand;
                footerLinks[i].BackColor = Color.Black;
                footerGroup.Controls.Add(footerLinks[i]);
            }

            leftSidebar.Controls.AddRange(new Control[] { navGroup, footerGroup });
            this.Controls.Add(leftSidebar);
        }

        private void CreateRightSidebar()
        {
            rightSidebar = new Panel();
            rightSidebar.Size = new Size(250, 730);
            rightSidebar.BackColor = Color.Black;
            rightSidebar.Location = new Point(950, 70);
            rightSidebar.Dock = DockStyle.Right;

            // Friend Requests Section
            GroupBox requestsGroup = new GroupBox();
            requestsGroup.Text = "👥 Friend Requests";
            requestsGroup.Location = new Point(10, 20);
            requestsGroup.Size = new Size(230, 150);
            requestsGroup.Font = new Font("Arial", 10, FontStyle.Bold);
            requestsGroup.ForeColor = Color.White;
            requestsGroup.BackColor = Color.FromArgb(30, 30, 30);

            ListBox requestsList = new ListBox();
            requestsList.Location = new Point(10, 25);
            requestsList.Size = new Size(210, 80);
            requestsList.Font = new Font("Arial", 9);
            requestsList.BackColor = Color.FromArgb(50, 50, 50);
            requestsList.ForeColor = Color.White;

            // Load actual pending requests for CURRENT user
            var pendingRequests = userService.GetPendingFriendRequests(currentUser.Username);
            if (pendingRequests.Count > 0)
            {
                requestsList.Items.Add($"You have {pendingRequests.Count} pending");
                foreach (var request in pendingRequests.Take(2))
                {
                    requestsList.Items.Add($"📨 {request.FromUser}");
                }
                if (pendingRequests.Count > 2)
                {
                    requestsList.Items.Add($"+{pendingRequests.Count - 2} more");
                }
            }
            else
            {
                requestsList.Items.Add("No pending requests");
                requestsList.Items.Add("All caught up! 🎉");
            }

            Button btnViewRequests = new Button();
            btnViewRequests.Text = "View All Requests";
            btnViewRequests.Location = new Point(10, 110);
            btnViewRequests.Size = new Size(210, 30);
            btnViewRequests.Font = new Font("Arial", 9);
            btnViewRequests.BackColor = Color.FromArgb(67, 97, 238);
            btnViewRequests.ForeColor = Color.White;
            btnViewRequests.Click += (s, e) => ShowFriendsForm();

            requestsGroup.Controls.AddRange(new Control[] { requestsList, btnViewRequests });

            // Contacts Section
            GroupBox contactsGroup = new GroupBox();
            contactsGroup.Text = "📞 Contacts";
            contactsGroup.Location = new Point(10, 190);
            contactsGroup.Size = new Size(230, 200);
            contactsGroup.Font = new Font("Arial", 10, FontStyle.Bold);
            contactsGroup.ForeColor = Color.White;
            contactsGroup.BackColor = Color.FromArgb(30, 30, 30);

            ListBox contactsList = new ListBox();
            contactsList.Location = new Point(10, 25);
            contactsList.Size = new Size(210, 130);
            contactsList.Font = new Font("Arial", 9);
            contactsList.BackColor = Color.FromArgb(50, 50, 50);
            contactsList.ForeColor = Color.White;

            // Load actual friends with completion indicators
            string[] friends = currentUser.Friends.ToArray();
            string[] sortedFriends = SortingAlgorithms.BubbleSortFriends(friends);

            if (sortedFriends.Length > 0)
            {
                var userService = new UserService();
                foreach (string friend in sortedFriends.Take(5))
                {
                    var friendUser = userService.GetUser(friend);
                    if (friendUser != null)
                    {
                        string completionIndicator = GetCompletionIndicator(friendUser.ProfileCompletion);
                        contactsList.Items.Add($"{completionIndicator} {friend}");
                    }
                    else
                    {
                        contactsList.Items.Add($"👤 {friend}");
                    }
                }

                if (sortedFriends.Length > 5)
                {
                    contactsList.Items.Add($"... and {sortedFriends.Length - 5} more");
                }
            }
            else
            {
                contactsList.Items.Add("No friends yet");
                contactsList.Items.Add("Add some friends!");
            }

            Button btnManageFriends = new Button();
            btnManageFriends.Text = "Manage Friends";
            btnManageFriends.Location = new Point(10, 160);
            btnManageFriends.Size = new Size(210, 30);
            btnManageFriends.Font = new Font("Arial", 9);
            btnManageFriends.BackColor = Color.FromArgb(67, 97, 238);
            btnManageFriends.ForeColor = Color.White;
            btnManageFriends.Click += (s, e) => ShowFriendsForm();

            contactsGroup.Controls.AddRange(new Control[] { contactsList, btnManageFriends });

            // NEW: Sort Feed Section
            GroupBox sortGroup = new GroupBox();
            sortGroup.Text = "📊 Sort Feed";
            sortGroup.Location = new Point(10, 410);
            sortGroup.Size = new Size(230, 180);
            sortGroup.Font = new Font("Arial", 10, FontStyle.Bold);
            sortGroup.ForeColor = Color.White;
            sortGroup.BackColor = Color.FromArgb(30, 30, 30);

            // Sort by Likes Button
            Button btnSortLikes = new Button();
            btnSortLikes.Text = "❤️ Sort by Likes";
            btnSortLikes.Location = new Point(10, 30);
            btnSortLikes.Size = new Size(210, 30);
            btnSortLikes.Font = new Font("Arial", 9);
            btnSortLikes.BackColor = Color.FromArgb(220, 53, 69);
            btnSortLikes.ForeColor = Color.White;
            btnSortLikes.Click += (s, e) => SortFeedByLikes();

            // Sort by Date Button
            Button btnSortDate = new Button();
            btnSortDate.Text = "📅 Sort by Date";
            btnSortDate.Location = new Point(10, 70);
            btnSortDate.Size = new Size(210, 30);
            btnSortDate.Font = new Font("Arial", 9);
            btnSortDate.BackColor = Color.FromArgb(40, 167, 69);
            btnSortDate.ForeColor = Color.White;
            btnSortDate.Click += (s, e) => SortFeedByDate();

            // Sort by Comments Button
            Button btnSortComments = new Button();
            btnSortComments.Text = "💬 Sort by Comments";
            btnSortComments.Location = new Point(10, 110);
            btnSortComments.Size = new Size(210, 30);
            btnSortComments.Font = new Font("Arial", 9);
            btnSortComments.BackColor = Color.FromArgb(255, 193, 7);
            btnSortComments.ForeColor = Color.White;
            btnSortComments.Click += (s, e) => SortFeedByComments();

            sortGroup.Controls.AddRange(new Control[] { btnSortLikes, btnSortDate, btnSortComments });

            // Quick Actions Section
            GroupBox actionsGroup = new GroupBox();
            actionsGroup.Text = "🚀 Quick Actions";
            actionsGroup.Location = new Point(10, 610);
            actionsGroup.Size = new Size(230, 130);
            actionsGroup.Font = new Font("Arial", 10, FontStyle.Bold);
            actionsGroup.ForeColor = Color.White;
            actionsGroup.BackColor = Color.FromArgb(30, 30, 30);

            Button btnSearch = new Button();
            btnSearch.Text = "🔍 Search Posts";
            btnSearch.Location = new Point(10, 30);
            btnSearch.Size = new Size(210, 30);
            btnSearch.Font = new Font("Arial", 9);
            btnSearch.BackColor = Color.FromArgb(67, 97, 238);
            btnSearch.ForeColor = Color.White;
            btnSearch.Click += (s, e) => ShowSearchDialog();

            Button btnUndo = new Button();
            btnUndo.Text = "↩️ Undo Last Action";
            btnUndo.Location = new Point(10, 70);
            btnUndo.Size = new Size(210, 30);
            btnUndo.Font = new Font("Arial", 9);
            btnUndo.BackColor = Color.FromArgb(108, 117, 125);
            btnUndo.ForeColor = Color.White;
            btnUndo.Click += (s, e) => PerformUndo();

            actionsGroup.Controls.AddRange(new Control[] { btnSearch, btnUndo });

            rightSidebar.Controls.AddRange(new Control[] {
        requestsGroup, contactsGroup, sortGroup, actionsGroup
    });
            this.Controls.Add(rightSidebar);
        }

        // Profile Complete status
        private string GetCompletionIndicator(int completion)
        {
            if (completion >= 90) return "🏆";
            if (completion >= 75) return "✅";
            if (completion >= 50) return "📝";
            if (completion >= 25) return "🆕";
            return "🔴";
        }

        // Smart friend suggestions
        private void ShowSmartFriendSuggestions()
        {
            var suggestions = userService.GetSmartFriendSuggestions(currentUser, 8);

            Form suggestionsForm = new Form();
            suggestionsForm.Text = "💡 Smart Friend Suggestions";
            suggestionsForm.Size = new Size(350, 400);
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
            suggestionsList.Size = new Size(300, 200);
            suggestionsList.Font = new Font("Arial", 10);
            suggestionsList.BackColor = Color.FromArgb(50, 50, 50);
            suggestionsList.ForeColor = Color.White;

            if (suggestions.Count == 0)
            {
                suggestionsList.Items.Add("No suggestions available.");
                suggestionsList.Items.Add("Add more friends to get better suggestions!");
            }
            else
            {
                foreach (var user in suggestions)
                {
                    string completion = user.ProfileCompletion >= 75 ? "✅" : "📝";
                    suggestionsList.Items.Add($"{completion} {user.Username} ({user.ProfileCompletion}%)");
                }
            }

            Button btnSendRequest = new Button();
            btnSendRequest.Text = "Send Friend Request";
            btnSendRequest.Location = new Point(20, 280);
            btnSendRequest.Size = new Size(300, 35);
            btnSendRequest.BackColor = Color.FromArgb(75, 181, 67);
            btnSendRequest.ForeColor = Color.White;
            btnSendRequest.Font = new Font("Arial", 10);
            btnSendRequest.Click += (s, e) =>
            {
                if (suggestionsList.SelectedItem != null)
                {
                    string selectedUsername = suggestionsList.SelectedItem.ToString()
                        .Replace("✅ ", "").Replace("📝 ", "").Split(' ')[0];

                    try
                    {
                        if (userService.SendFriendRequest(currentUser.Username, selectedUsername))
                        {
                            MessageBox.Show($"Friend request sent to {selectedUsername}!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            suggestionsForm.Close();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Please select a user first.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            Button btnClose = new Button();
            btnClose.Text = "Close";
            btnClose.Location = new Point(20, 325);
            btnClose.Size = new Size(300, 30);
            btnClose.Font = new Font("Arial", 10);
            btnClose.BackColor = Color.FromArgb(108, 117, 125);
            btnClose.ForeColor = Color.White;
            btnClose.Click += (s, e) => suggestionsForm.Close();

            suggestionsForm.Controls.AddRange(new Control[] {
        titleLabel, suggestionsList, btnSendRequest, btnClose
    });
            suggestionsForm.ShowDialog();
        }

        private void CreateCenterPanel()
        {
            centerPanel = new Panel();
            centerPanel.BackColor = Color.Black;
            centerPanel.Location = new Point(244, 70);
            centerPanel.Size = new Size(700, 730);
            centerPanel.AutoScroll = true;
            centerPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            CreatePostCreationPanel();

            // Feed Panel
            feedPanel = new FlowLayoutPanel();
            feedPanel.Location = new Point(10, 120);
            feedPanel.Size = new Size(680, 600);
            feedPanel.AutoScroll = true;
            feedPanel.FlowDirection = FlowDirection.TopDown;
            feedPanel.WrapContents = false;
            feedPanel.AutoScrollMargin = new Size(0, 10);
            feedPanel.BackColor = Color.Black;

            centerPanel.Controls.AddRange(new Control[] { postCreationPanel, feedPanel });
            this.Controls.Add(centerPanel);
        }

        private void CreatePostCreationPanel()
        {
            postCreationPanel = new Panel();
            postCreationPanel.Size = new Size(680, 100);
            postCreationPanel.Location = new Point(10, 10);
            postCreationPanel.BackColor = Color.FromArgb(30, 30, 30);
            postCreationPanel.BorderStyle = BorderStyle.FixedSingle;
            postCreationPanel.Padding = new Padding(15);

            // User avatar and input area
            Label userAvatar = new Label();
            userAvatar.Text = "👤";
            userAvatar.Font = new Font("Arial", 16);
            userAvatar.Location = new Point(15, 15);
            userAvatar.Size = new Size(40, 40);
            userAvatar.ForeColor = Color.White;
            userAvatar.BackColor = Color.FromArgb(30, 30, 30);

            txtPostContent = new TextBox();
            txtPostContent.Multiline = true;
            txtPostContent.Size = new Size(480, 60);
            txtPostContent.Location = new Point(65, 15);
            txtPostContent.Font = new Font("Arial", 11);
            txtPostContent.BorderStyle = BorderStyle.FixedSingle;
            txtPostContent.BackColor = Color.FromArgb(50, 50, 50);
            txtPostContent.ForeColor = Color.White;

            // Custom placeholder implementation
            txtPostContent.Text = "What's on your mind?";
            txtPostContent.ForeColor = Color.Gray;
            txtPostContent.Enter += (s, e) =>
            {
                if (txtPostContent.Text == "What's on your mind?")
                {
                    txtPostContent.Text = "";
                    txtPostContent.ForeColor = Color.White;
                }
            };
            txtPostContent.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtPostContent.Text))
                {
                    txtPostContent.Text = "What's on your mind?";
                    txtPostContent.ForeColor = Color.Gray;
                }
            };

            Button btnPost = new Button();
            btnPost.Text = "Post";
            btnPost.Location = new Point(555, 25);
            btnPost.Size = new Size(80, 40);
            btnPost.BackColor = Color.FromArgb(67, 97, 238);
            btnPost.ForeColor = Color.White;
            btnPost.Font = new Font("Arial", 10, FontStyle.Bold);
            btnPost.Click += (s, e) =>
            {
                // Handle placeholder text when posting
                string content = txtPostContent.Text;
                if (content == "What's on your mind?" || string.IsNullOrWhiteSpace(content))
                {
                    MessageBox.Show("Please enter some content for your post.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                CreatePost(content);

                // Reset the textbox after posting
                txtPostContent.Text = "What's on your mind?";
                txtPostContent.ForeColor = Color.Gray;
            };

            postCreationPanel.Controls.AddRange(new Control[] { userAvatar, txtPostContent, btnPost });
        }

        private void NavButton_Click(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                string action = btn.Tag?.ToString();
                switch (action)
                {
                    case "FEED":
                        LoadFeed();
                        break;
                    case "FRIENDS":
                        ShowFriendsForm();
                        break;
                    case "NOTIFICATIONS":
                        ShowNotificationsForm();
                        break;
                    case "SETTINGS":
                        ShowSettingsForm();
                        break;
                }
            }
        }

        private void LoadFriendSuggestions()
        {
            Console.WriteLine("Loading friend suggestions...");
        }

        private void CreatePost(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                MessageBox.Show("Please enter some content for your post.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (content.Length > 500)
            {
                MessageBox.Show("Post content is too long. Maximum 500 characters allowed.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (postService.CreatePost(currentUser.Username, content))
            {
                feedService.AddToUndoStack("CREATE", content);
                MessageBox.Show("Post created successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadFeed();
            }
            else
            {
                MessageBox.Show("Failed to create post.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadFeed()
        {
            try
            {
                feedPanel.Controls.Clear();
                currentFeedPosts.Clear();

                // Reload the feed service to get fresh data
                feedService.LoadFeed(currentUser.Username);

                // Load actual posts from service
                var userPosts = postService.GetUserPosts(currentUser.Username);
                foreach (var post in userPosts)
                {
                    currentFeedPosts.AddLast(post);
                    AddPostToFeedUI(post);
                }

                // Also load posts from feed service 
                var allPosts = postService.GetFeedPosts(currentUser.Username);
                foreach (var post in allPosts)
                {
                    if (!currentFeedPosts.Any(p => p.PostId == post.PostId))
                    {
                        currentFeedPosts.AddLast(post);
                        AddPostToFeedUI(post);
                    }
                }

                if (feedPanel.Controls.Count == 0)
                {
                    AddNoPostsMessage();
                }

                Console.WriteLine($"Loaded {currentFeedPosts.Count} posts into feed");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading feed: {ex.Message}");
                AddNoPostsMessage();

            }
        }

        private void AddTestPost()
        {
            Panel testPanel = new Panel();
            testPanel.Size = new Size(660, 180);
            testPanel.BackColor = Color.FromArgb(30, 30, 30);
            testPanel.BorderStyle = BorderStyle.FixedSingle;
            testPanel.Margin = new Padding(0, 0, 0, 15);

            Label testLabel = new Label();
            testLabel.Text = "🎉 Welcome to ConnectHub!\n\nThis is a test post. Create your first post above! 👆\n\nYou should see:\n• Post creation area at the top\n• This test post below it\n• Your actual feed posts";
            testLabel.Font = new Font("Arial", 11);
            testLabel.Location = new Point(20, 20);
            testLabel.Size = new Size(620, 140);
            testLabel.TextAlign = ContentAlignment.MiddleCenter;
            testLabel.ForeColor = Color.White;
            testLabel.BackColor = Color.FromArgb(30, 30, 30);

            testPanel.Controls.Add(testLabel);
            feedPanel.Controls.Add(testPanel);
        }

        private void AddPostToFeedUI(Post post)
        {
            Panel postPanel = CreatePostPanel(post);
            feedPanel.Controls.Add(postPanel);
        }

        private Panel CreatePostPanel(Post post)
        {
            Panel panel = new Panel();
            panel.Size = new Size(660, 220);
            panel.Margin = new Padding(0, 0, 0, 15);
            panel.BackColor = Color.FromArgb(30, 30, 30);
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Padding = new Padding(15);

            // User info header
            Panel headerPanel = new Panel();
            headerPanel.Size = new Size(630, 40);
            headerPanel.Location = new Point(0, 0);
            headerPanel.BackColor = Color.FromArgb(30, 30, 30);

            Label userAvatar = new Label();
            userAvatar.Text = "👤";
            userAvatar.Font = new Font("Arial", 14);
            userAvatar.Location = new Point(0, 5);
            userAvatar.Size = new Size(30, 30);
            userAvatar.ForeColor = Color.White;
            userAvatar.BackColor = Color.FromArgb(30, 30, 30);

            Label lblUser = new Label();
            lblUser.Text = post.Username;
            lblUser.Font = new Font("Arial", 12, FontStyle.Bold);
            lblUser.Location = new Point(35, 5);
            lblUser.AutoSize = true;
            lblUser.ForeColor = Color.White;
            lblUser.BackColor = Color.FromArgb(30, 30, 30);

            Label lblTime = new Label();
            lblTime.Text = post.GetDisplayTime();
            lblTime.Font = new Font("Arial", 9);
            lblTime.ForeColor = Color.Gray;
            lblTime.Location = new Point(35, 25);
            lblTime.AutoSize = true;
            lblTime.BackColor = Color.FromArgb(30, 30, 30);

            headerPanel.Controls.AddRange(new Control[] { userAvatar, lblUser, lblTime });

            // Post content
            TextBox txtContent = new TextBox();
            txtContent.Text = post.Content;
            txtContent.Multiline = true;
            txtContent.Size = new Size(630, 80);
            txtContent.Location = new Point(0, 50);
            txtContent.Font = new Font("Arial", 11);
            txtContent.BorderStyle = BorderStyle.None;
            txtContent.BackColor = Color.FromArgb(30, 30, 30);
            txtContent.ForeColor = Color.White;
            txtContent.ReadOnly = true;
            txtContent.ScrollBars = ScrollBars.Vertical;

            // Engagement metrics
            Label engagementLabel = new Label();
            engagementLabel.Text = $"❤️ {post.Likes} likes • 💬 {post.Comments.Count} comments";
            engagementLabel.Font = new Font("Arial", 9);
            engagementLabel.ForeColor = Color.Gray;
            engagementLabel.Location = new Point(0, 140);
            engagementLabel.AutoSize = true;
            engagementLabel.BackColor = Color.FromArgb(30, 30, 30);

            // Action buttons
            Panel actionsPanel = new Panel();
            actionsPanel.Size = new Size(630, 40);
            actionsPanel.Location = new Point(0, 165);
            actionsPanel.BackColor = Color.FromArgb(30, 30, 30);

            Button btnLike = new Button();
            btnLike.Text = post.IsLiked ? "❤️ Liked" : "🤍 Like";
            btnLike.Size = new Size(80, 30);
            btnLike.Location = new Point(0, 5);
            btnLike.Font = new Font("Arial", 9);
            btnLike.Tag = post;
            btnLike.Click += BtnLike_Click;
            btnLike.BackColor = Color.FromArgb(67, 97, 238);
            btnLike.ForeColor = Color.White;

            Button btnComment = new Button();
            btnComment.Text = "💬 Comment";
            btnComment.Size = new Size(90, 30);
            btnComment.Location = new Point(90, 5);
            btnComment.Font = new Font("Arial", 9);
            btnComment.Tag = post;
            btnComment.Click += BtnComment_Click;
            btnComment.BackColor = Color.FromArgb(67, 97, 238);
            btnComment.ForeColor = Color.White;

            Button btnShare = new Button();
            btnShare.Text = "↗️ Share";
            btnShare.Size = new Size(80, 30);
            btnShare.Location = new Point(190, 5);
            btnShare.Font = new Font("Arial", 9);
            btnShare.Click += (s, e) => MessageBox.Show("Share feature coming soon!", "Info");
            btnShare.BackColor = Color.FromArgb(67, 97, 238);
            btnShare.ForeColor = Color.White;

            // Edit/Delete buttons for own posts
            if (post.Username == currentUser.Username)
            {
                Button btnEdit = new Button();
                btnEdit.Text = "✏️ Edit";
                btnEdit.Size = new Size(70, 30);
                btnEdit.Location = new Point(280, 5);
                btnEdit.Font = new Font("Arial", 9);
                btnEdit.Tag = post;
                btnEdit.Click += BtnEdit_Click;
                btnEdit.BackColor = Color.FromArgb(75, 181, 67);
                btnEdit.ForeColor = Color.White;

                Button btnDelete = new Button();
                btnDelete.Text = "🗑️ Delete";
                btnDelete.Size = new Size(70, 30);
                btnDelete.Location = new Point(360, 5);
                btnDelete.BackColor = Color.FromArgb(220, 53, 69);
                btnDelete.ForeColor = Color.White;
                btnDelete.Font = new Font("Arial", 9);
                btnDelete.Tag = post;
                btnDelete.Click += BtnDelete_Click;

                actionsPanel.Controls.AddRange(new Control[] { btnEdit, btnDelete });
            }

            actionsPanel.Controls.AddRange(new Control[] { btnLike, btnComment, btnShare });

            panel.Controls.AddRange(new Control[] { headerPanel, txtContent, engagementLabel, actionsPanel });
            return panel;
        }

        private void AddNoPostsMessage()
        {
            Panel noPostsPanel = new Panel();
            noPostsPanel.Size = new Size(660, 100);
            noPostsPanel.BackColor = Color.FromArgb(30, 30, 30);
            noPostsPanel.BorderStyle = BorderStyle.FixedSingle;

            Label noPostsLabel = new Label();
            noPostsLabel.Text = "No posts available. Be the first to post!";
            noPostsLabel.TextAlign = ContentAlignment.MiddleCenter;
            noPostsLabel.Dock = DockStyle.Fill;
            noPostsLabel.Font = new Font("Arial", 14, FontStyle.Italic);
            noPostsLabel.ForeColor = Color.White;
            noPostsLabel.BackColor = Color.FromArgb(30, 30, 30);

            noPostsPanel.Controls.Add(noPostsLabel);
            feedPanel.Controls.Add(noPostsPanel);
        }

        // Event Handlers
        private void BtnLike_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is Post post)
            {
                // Store the current state BEFORE changing it
                bool currentLikeState = post.IsLiked;
                int currentLikeCount = post.Likes;

                // Add to undo stack before performing action
                feedService.AddToUndoStack("LIKE", post, currentLikeState);

                if (post.IsLiked)
                {
                    if (postService.UnlikePost(post.PostId, currentUser.Username))
                    {
                        post.Likes--;
                        post.IsLiked = false;
                        btn.Text = "🤍 Like";

                        // Update engagement label
                        Panel postPanel = (Panel)btn.Parent.Parent;
                        Label engagementLabel = (Label)postPanel.Controls[2];
                        engagementLabel.Text = $"❤️ {post.Likes} likes • 💬 {post.Comments.Count} comments";
                    }
                }
                else
                {
                    if (postService.LikePost(post.PostId, currentUser.Username))
                    {
                        post.Likes++;
                        post.IsLiked = true;
                        btn.Text = "❤️ Liked";

                        // Update engagement label
                        Panel postPanel = (Panel)btn.Parent.Parent;
                        Label engagementLabel = (Label)postPanel.Controls[2];
                        engagementLabel.Text = $"❤️ {post.Likes} likes • 💬 {post.Comments.Count} comments";
                    }
                }
            }
        }

        private void BtnComment_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is Post post)
            {
                CommentForm commentForm = new CommentForm(post, currentUser);
                commentForm.ShowDialog();

                // Refresh the post to show updated comment count
                LoadFeed();
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is Post post)
            {
                EditPostForm editForm = new EditPostForm(post, currentUser);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    // Refresh feed after editing
                    LoadFeed();
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is Post post)
            {
                Console.WriteLine($"Starting delete process for post: {post.PostId}");

                // SIMPLE COPY - Just store essential data
                Post postCopy = new Post(post.Username, post.Content)
                {
                    PostId = post.PostId,
                    Timestamp = post.Timestamp,
                    Likes = post.Likes,
                    IsLiked = post.IsLiked
                };

                Console.WriteLine($"Created post copy for undo: {postCopy.PostId}");

                // Add to undo stack IMMEDIATELY
                feedService.AddToUndoStack("DELETE", postCopy);
                Console.WriteLine($"Added to undo stack. Stack count: {feedService.GetUndoCount()}");

                DialogResult result = MessageBox.Show("Are you sure you want to delete this post?", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    Console.WriteLine($"User confirmed delete. Proceeding with deletion...");

                    if (postService.DeletePost(post.PostId, currentUser.Username))
                    {
                        MessageBox.Show("Post deleted successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Check undo stack after deletion
                        Console.WriteLine($"Post deleted. Undo stack count: {feedService.GetUndoCount()}");

                        LoadFeed();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete post.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // User cancelled - remove the undo entry we just added
                    Console.WriteLine($"User cancelled delete. Removing undo entry...");
                    var removed = feedService.PerformUndo();
                    if (removed != null)
                    {
                        Console.WriteLine($"Removed undo entry: {removed.ActionType}");
                    }
                }
            }
        }

        // Working search posts functionality
        private void ShowSearchDialog()
        {
            string keyword = ShowInputDialog("Enter search keyword:", "Search Posts");
            if (!string.IsNullOrEmpty(keyword))
            {
                // Make sure feed service has current data
                feedService.LoadFeed(currentUser.Username);
                var results = feedService.SearchPosts(keyword);

                if (results.Count > 0)
                {
                    ShowSearchResults(results, $"Search Results for '{keyword}' ({results.Count} posts found)");
                }
                else
                {
                    MessageBox.Show($"No posts found matching '{keyword}'", "Search Results",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void PerformUndo()
        {
            if (feedService.CanUndo())
            {
                ActionHistory lastAction = feedService.PerformUndo();
                if (lastAction != null)
                {
                    bool success = false;
                    string actionMessage = "";

                    switch (lastAction.ActionType)
                    {
                        case "LIKE":
                            if (lastAction.Data is Post post)
                            {
                                bool wasLiked = (bool)lastAction.AdditionalData;

                                if (wasLiked)
                                {
                                    if (postService.LikePost(post.PostId, currentUser.Username))
                                    {
                                        post.Likes++;
                                        post.IsLiked = true;
                                        success = true;
                                        actionMessage = "restored like";
                                    }
                                }
                                else
                                {
                                    if (postService.UnlikePost(post.PostId, currentUser.Username))
                                    {
                                        post.Likes--;
                                        post.IsLiked = false;
                                        success = true;
                                        actionMessage = "removed like";
                                    }
                                }
                                if (success)
                                {
                                    LoadFeed();
                                }
                            }
                            break;

                        case "DELETE":
                            // FIXED: Actually restore deleted post
                            if (lastAction.Data is Post deletedPost)
                            {
                                Console.WriteLine($"Attempting to restore deleted post: {deletedPost.PostId}");

                                if (feedService.RestorePost(deletedPost))
                                {
                                    success = true;
                                    actionMessage = "post restored";

                                    // Refresh the current user's data
                                    currentUser = userService.Login(currentUser.Username, currentUser.Password);

                                    LoadFeed();

                                    MessageBox.Show($"Post restored successfully!", "Undo Successful",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else
                                {
                                    MessageBox.Show($"Failed to restore post. It may have been permanently deleted.", "Restore Failed",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            break;

                        case "CREATE":
                            // FIXED: Delete the created post
                            if (lastAction.Data is string postContent)
                            {
                                // Find and delete the most recent post by current user with this content
                                var userPosts = postService.GetUserPosts(currentUser.Username);
                                var postToDelete = userPosts
                                    .Where(p => p.Content == postContent)
                                    .OrderByDescending(p => p.Timestamp)
                                    .FirstOrDefault();

                                if (postToDelete != null && postService.DeletePost(postToDelete.PostId, currentUser.Username))
                                {
                                    success = true;
                                    actionMessage = "post creation undone";
                                    LoadFeed();
                                }
                            }
                            break;

                        case "FRIEND_REQUEST":
                            // Undo friend request
                            if (lastAction.Data is string friendUsername)
                            {
                                // Remove the friend request
                                userService.DeclineFriendRequest(currentUser.Username, friendUsername);
                                success = true;
                                actionMessage = "friend request cancelled";
                            }
                            break;

                        case "FRIEND_ADD":
                            // Undo friend addition
                            if (lastAction.Data is string removedFriend)
                            {
                                if (userService.RemoveFriend(currentUser, removedFriend))
                                {
                                    success = true;
                                    actionMessage = "friend removal undone";
                                }
                            }
                            break;

                        case "VIEW":
                            // Navigation undo is handled by the navigation stack
                            success = true;
                            actionMessage = "navigation undone";
                            break;
                    }

                    if (success)
                    {
                        MessageBox.Show($"Undid {lastAction.ActionType}: {actionMessage}", "Undo Successful",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show($"Could not undo {lastAction.ActionType}", "Undo Failed",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            else
            {
                MessageBox.Show("No actions to undo", "Undo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ShowFriendsForm()
        {
            FriendsForm friendsForm = new FriendsForm(currentUser);
            friendsForm.ShowDialog();
            // Refresh user data after friends form closes
            currentUser = userService.Login(currentUser.Username, currentUser.Password);
            LoadFriendSuggestions();
        }

        private void ShowSettingsForm()
        {
            SettingsForm settingsForm = new SettingsForm(currentUser);
            settingsForm.ShowDialog();
            // Refresh user data after settings form closes
            currentUser = userService.Login(currentUser.Username, currentUser.Password);
        }

        private void ShowNotificationsForm()
        {
            NotificationsForm notificationsForm = new NotificationsForm(currentUser);
            notificationsForm.ShowDialog();
            // Refresh user data after notifications form closes
            currentUser = userService.Login(currentUser.Username, currentUser.Password);
        }

        private void SortFeedByLikes()
        {
            try
            {
                // Make sure feed service has current data
                feedService.LoadFeed(currentUser.Username);
                var sortedPosts = feedService.SortPostsByLikes();
                ShowSearchResults(sortedPosts, "🔥 Trending Posts (Most Liked)");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error sorting posts: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SortFeedByDate()
        {
            try
            {
                // Make sure feed service has current data
                feedService.LoadFeed(currentUser.Username);
                var sortedPosts = feedService.SortPostsByDate();
                ShowSearchResults(sortedPosts, "📅 Recent Posts (Newest First)");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error sorting posts: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SortFeedByComments()
        {
            try
            {
                // Make sure feed service has current data
                feedService.LoadFeed(currentUser.Username);
                var sortedPosts = feedService.SortPostsByComments();
                ShowSearchResults(sortedPosts, "💬 Most Discussed Posts");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error sorting posts: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowTrendingPosts()
        {
            var trendingPosts = feedService.SortPostsByLikes();
            ShowSearchResults(trendingPosts, "🔥 Trending Posts (Most Liked)");
        }

        private void ShowSearchResults(LinkedList<Post> posts, string title)
        {
            Form resultsForm = new Form();
            resultsForm.Text = title;
            resultsForm.Size = new Size(800, 600);
            resultsForm.StartPosition = FormStartPosition.CenterParent;
            resultsForm.BackColor = Color.Black;

            FlowLayoutPanel resultsPanel = new FlowLayoutPanel();
            resultsPanel.Dock = DockStyle.Fill;
            resultsPanel.AutoScroll = true;
            resultsPanel.FlowDirection = FlowDirection.TopDown;
            resultsPanel.WrapContents = false;
            resultsPanel.Padding = new Padding(20);
            resultsPanel.BackColor = Color.Black;

            if (posts.Count == 0)
            {
                Label noResults = new Label();
                noResults.Text = "No posts found.";
                noResults.TextAlign = ContentAlignment.MiddleCenter;
                noResults.Dock = DockStyle.Fill;
                noResults.Font = new Font("Arial", 12, FontStyle.Italic);
                noResults.ForeColor = Color.White;
                noResults.BackColor = Color.FromArgb(30, 30, 30);

                resultsPanel.Controls.Add(noResults);
            }
            else
            {
                foreach (var post in posts.Take(20))
                {
                    Panel postPanel = CreatePostPanel(post);
                    resultsPanel.Controls.Add(postPanel);
                }
            }

            resultsForm.Controls.Add(resultsPanel);
            resultsForm.ShowDialog();
        }

        private string ShowInputDialog(string text, string caption)
        {
            Form prompt = new Form()
            {
                Width = 400,
                Height = 200,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = caption,
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.Black
            };

            Label textLabel = new Label()
            {
                Left = 20,
                Top = 20,
                Text = text,
                Width = 360,
                Font = new Font("Arial", 10),
                ForeColor = Color.White,
                BackColor = Color.Black
            };
            TextBox textBox = new TextBox()
            {
                Left = 20,
                Top = 50,
                Width = 360,
                Font = new Font("Arial", 11),
                BackColor = Color.FromArgb(50, 50, 50),
                ForeColor = Color.White
            };
            Button confirmation = new Button()
            {
                Text = "OK",
                Left = 160,
                Top = 120,
                Width = 80,
                Height = 30,
                DialogResult = DialogResult.OK,
                Font = new Font("Arial", 10),
                BackColor = Color.FromArgb(67, 97, 238),
                ForeColor = Color.White
            };

            confirmation.Click += (sender, e) => { prompt.Close(); };
            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(textLabel);
            prompt.AcceptButton = confirmation;

            return prompt.ShowDialog() == DialogResult.OK ? textBox.Text : "";
        }

        // DEBUG: Check what posts are available
        private void CheckAvailablePosts()
        {
            try
            {
                var userPosts = postService.GetUserPosts(currentUser.Username);
                var allPosts = postService.GetFeedPosts(currentUser.Username);

                Console.WriteLine($"User posts: {userPosts.Count}");
                Console.WriteLine($"All posts: {allPosts.Count}");
                Console.WriteLine($"Current feed posts: {currentFeedPosts.Count}");
                Console.WriteLine($"Feed service all posts: {feedService.GetFeedCount()}");

                MessageBox.Show($"User Posts: {userPosts.Count}\nAll Posts: {allPosts.Count}\nCurrent Feed: {currentFeedPosts.Count}",
                    "Post Count Debug", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Debug error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
