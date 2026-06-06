using System;
using System.Drawing;
using System.Windows.Forms;
using ConnectHub.Models;
using ConnectHub.Services;

namespace ConnectHub.Forms
{
    public partial class ProfileForm : Form
    {
        private User currentUser;
        private UserService userService;
        private PostService postService;
        private bool isViewOnly;

        private TextBox txtUsername;
        private TextBox txtEmail;
        private TextBox txtJoinDate;
        private TextBox txtFriendsCount;
        private TextBox txtProfileCompletion;

        // DECLARE the missing variables
        private TextBox txtBio;
        private TextBox txtLocation;
        private TextBox txtWebsite;
        private DateTimePicker dtpBirthDate;

        private ListBox postsList;

        public ProfileForm(User user, bool isViewOnly = false)  // ADD isViewOnly parameter
        {
            currentUser = user;
            this.isViewOnly = isViewOnly;  // ADD THIS LINE
            userService = new UserService();
            postService = new PostService();
            InitializeComponents();
            LoadUserData();
            LoadUserPosts();
        }

        private void InitializeComponents()
        {
            // Form setup
            this.Text = $"👤 Profile - {currentUser.Username}";
            this.Size = new Size(650, 800);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.Black;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Title
            Label titleLabel = new Label();
            titleLabel.Text = "👤 Your Profile";
            titleLabel.Font = new Font("Arial", 16, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(20, 20);
            titleLabel.AutoSize = true;

            // User Info Section - FIXED HEIGHT AND POSITIONING
            GroupBox userInfoGroup = new GroupBox();
            userInfoGroup.Text = "📋 User Information";
            userInfoGroup.Location = new Point(20, 60);
            userInfoGroup.Size = new Size(600, 380); // Increased height
            userInfoGroup.Font = new Font("Arial", 10, FontStyle.Bold);
            userInfoGroup.ForeColor = Color.White;
            userInfoGroup.BackColor = Color.FromArgb(30, 30, 30);

            int yPos = 35;

            // Username
            Label lblUsername = new Label();
            lblUsername.Text = "Username:";
            lblUsername.Location = new Point(20, yPos);
            lblUsername.Size = new Size(100, 20);
            lblUsername.Font = new Font("Arial", 10);
            lblUsername.ForeColor = Color.White;

            txtUsername = new TextBox();
            txtUsername.Location = new Point(150, yPos - 3);
            txtUsername.Size = new Size(420, 25);
            txtUsername.Font = new Font("Arial", 10);
            txtUsername.ReadOnly = true;
            txtUsername.BackColor = Color.FromArgb(50, 50, 50);
            txtUsername.ForeColor = Color.White;

            yPos += 35;

            // Email
            Label lblEmail = new Label();
            lblEmail.Text = "Email:";
            lblEmail.Location = new Point(20, yPos);
            lblEmail.Size = new Size(100, 20);
            lblEmail.Font = new Font("Arial", 10);
            lblEmail.ForeColor = Color.White;

            txtEmail = new TextBox();
            txtEmail.Location = new Point(150, yPos - 3);
            txtEmail.Size = new Size(420, 25);
            txtEmail.Font = new Font("Arial", 10);
            txtEmail.BackColor = Color.FromArgb(50, 50, 50);
            txtEmail.ForeColor = Color.White;

            yPos += 35;

            // Bio
            Label lblBio = new Label();
            lblBio.Text = "Bio:";
            lblBio.Location = new Point(20, yPos);
            lblBio.Size = new Size(100, 20);
            lblBio.Font = new Font("Arial", 10);
            lblBio.ForeColor = Color.White;

            txtBio = new TextBox();
            txtBio.Location = new Point(150, yPos - 3);
            txtBio.Size = new Size(420, 25);
            txtBio.Font = new Font("Arial", 10);
            txtBio.BackColor = Color.FromArgb(50, 50, 50);
            txtBio.ForeColor = Color.White;

            yPos += 35;

            // Location
            Label lblLocation = new Label();
            lblLocation.Text = "Location:";
            lblLocation.Location = new Point(20, yPos);
            lblLocation.Size = new Size(100, 20);
            lblLocation.Font = new Font("Arial", 10);
            lblLocation.ForeColor = Color.White;

            txtLocation = new TextBox();
            txtLocation.Location = new Point(150, yPos - 3);
            txtLocation.Size = new Size(420, 25);
            txtLocation.Font = new Font("Arial", 10);
            txtLocation.BackColor = Color.FromArgb(50, 50, 50);
            txtLocation.ForeColor = Color.White;

            yPos += 35;

            // Website
            Label lblWebsite = new Label();
            lblWebsite.Text = "Website:";
            lblWebsite.Location = new Point(20, yPos);
            lblWebsite.Size = new Size(100, 20);
            lblWebsite.Font = new Font("Arial", 10);
            lblWebsite.ForeColor = Color.White;

            txtWebsite = new TextBox();
            txtWebsite.Location = new Point(150, yPos - 3);
            txtWebsite.Size = new Size(420, 25);
            txtWebsite.Font = new Font("Arial", 10);
            txtWebsite.BackColor = Color.FromArgb(50, 50, 50);
            txtWebsite.ForeColor = Color.White;

            yPos += 35;

            // Birth Date
            Label lblBirthDate = new Label();
            lblBirthDate.Text = "Birth Date:";
            lblBirthDate.Location = new Point(20, yPos);
            lblBirthDate.Size = new Size(100, 20);
            lblBirthDate.Font = new Font("Arial", 10);
            lblBirthDate.ForeColor = Color.White;

            dtpBirthDate = new DateTimePicker();
            dtpBirthDate.Location = new Point(150, yPos - 3);
            dtpBirthDate.Size = new Size(200, 25);
            dtpBirthDate.Font = new Font("Arial", 10);
            dtpBirthDate.Format = DateTimePickerFormat.Short;
            dtpBirthDate.ShowCheckBox = true;
            dtpBirthDate.Checked = false;

            yPos += 35;

            // Join Date
            Label lblJoinDate = new Label();
            lblJoinDate.Text = "Join Date:";
            lblJoinDate.Location = new Point(20, yPos);
            lblJoinDate.Size = new Size(100, 20);
            lblJoinDate.Font = new Font("Arial", 10);
            lblJoinDate.ForeColor = Color.White;

            txtJoinDate = new TextBox();
            txtJoinDate.Location = new Point(150, yPos - 3);
            txtJoinDate.Size = new Size(420, 25);
            txtJoinDate.Font = new Font("Arial", 10);
            txtJoinDate.ReadOnly = true;
            txtJoinDate.BackColor = Color.FromArgb(50, 50, 50);
            txtJoinDate.ForeColor = Color.White;

            yPos += 35;

            // Friends Count
            Label lblFriendsCount = new Label();
            lblFriendsCount.Text = "Friends Count:";
            lblFriendsCount.Location = new Point(20, yPos);
            lblFriendsCount.Size = new Size(120, 20);
            lblFriendsCount.Font = new Font("Arial", 10);
            lblFriendsCount.ForeColor = Color.White;

            txtFriendsCount = new TextBox();
            txtFriendsCount.Location = new Point(150, yPos - 3);
            txtFriendsCount.Size = new Size(200, 25);
            txtFriendsCount.Font = new Font("Arial", 10);
            txtFriendsCount.ReadOnly = true;
            txtFriendsCount.BackColor = Color.FromArgb(50, 50, 50);
            txtFriendsCount.ForeColor = Color.White;

            // Profile Completion
            Label lblProfileCompletion = new Label();
            lblProfileCompletion.Text = "Profile Complete:";
            lblProfileCompletion.Location = new Point(360, yPos);
            lblProfileCompletion.Size = new Size(120, 20);
            lblProfileCompletion.Font = new Font("Arial", 10);
            lblProfileCompletion.ForeColor = Color.White;

            txtProfileCompletion = new TextBox();
            txtProfileCompletion.Location = new Point(480, yPos - 3);
            txtProfileCompletion.Size = new Size(90, 25);
            txtProfileCompletion.Font = new Font("Arial", 10);
            txtProfileCompletion.ReadOnly = true;
            txtProfileCompletion.BackColor = Color.FromArgb(50, 50, 50);
            txtProfileCompletion.ForeColor = Color.White;
            txtProfileCompletion.TextAlign = HorizontalAlignment.Center;

            yPos += 40;

            // Update Button - FIXED POSITION (now visible)
            Button btnUpdate = new Button();
            btnUpdate.Text = "💾 Update Profile";
            btnUpdate.Location = new Point(150, yPos);
            btnUpdate.Size = new Size(420, 35);
            btnUpdate.BackColor = Color.FromArgb(67, 97, 238);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Font = new Font("Arial", 10, FontStyle.Bold);
            btnUpdate.Click += btnUpdate_Click;

            if (isViewOnly)
            {
                txtEmail.ReadOnly = true;
                txtBio.ReadOnly = true;
                txtLocation.ReadOnly = true;
                txtWebsite.ReadOnly = true;
                dtpBirthDate.Enabled = false;
                btnUpdate.Visible = false;  // Hide update button in view-only mode
            }

            userInfoGroup.Controls.AddRange(new Control[] {
            lblUsername, txtUsername, lblEmail, txtEmail,
            lblBio, txtBio, lblLocation, txtLocation,
            lblWebsite, txtWebsite, lblBirthDate, dtpBirthDate,
            lblJoinDate, txtJoinDate, lblFriendsCount, txtFriendsCount,
            lblProfileCompletion, txtProfileCompletion, btnUpdate // NOW INCLUDED
        });

            // User Posts Section - ADJUSTED POSITION
            GroupBox postsGroup = new GroupBox();
            postsGroup.Text = "📝 Your Posts";
            postsGroup.Location = new Point(20, 460); // Moved down to make space
            postsGroup.Size = new Size(600, 280);
            postsGroup.Font = new Font("Arial", 10, FontStyle.Bold);
            postsGroup.ForeColor = Color.White;
            postsGroup.BackColor = Color.FromArgb(30, 30, 30);

            postsList = new ListBox();
            postsList.Location = new Point(10, 25);
            postsList.Size = new Size(580, 160);
            postsList.Font = new Font("Arial", 9);
            postsList.BackColor = Color.FromArgb(50, 50, 50);
            postsList.ForeColor = Color.White;

            // Delete Post Button
            Button btnDeletePost = new Button();
            btnDeletePost.Text = "🗑️ Delete Selected Post";
            btnDeletePost.Location = new Point(10, 195);
            btnDeletePost.Size = new Size(180, 35);
            btnDeletePost.BackColor = Color.FromArgb(220, 53, 69);
            btnDeletePost.ForeColor = Color.White;
            btnDeletePost.Font = new Font("Arial", 10);
            btnDeletePost.Click += btnDeletePost_Click;

            // Close button
            Button btnClose = new Button();
            btnClose.Text = "Close";
            btnClose.Location = new Point(200, 195);
            btnClose.Size = new Size(180, 35);
            btnClose.Font = new Font("Arial", 10);
            btnClose.BackColor = Color.FromArgb(108, 117, 125);
            btnClose.ForeColor = Color.White;
            btnClose.Click += btnClose_Click;

            // Refresh Button 
            Button btnRefresh = new Button();
            btnRefresh.Text = "🔄 Refresh Posts";
            btnRefresh.Location = new Point(390, 195);
            btnRefresh.Size = new Size(200, 35);
            btnRefresh.Font = new Font("Arial", 10);
            btnRefresh.BackColor = Color.FromArgb(40, 167, 69);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Click += (s, e) => LoadUserPosts();

            postsGroup.Controls.AddRange(new Control[] {
        postsList, btnDeletePost, btnClose, btnRefresh
    });

            // Add controls to form
            this.Controls.Add(titleLabel);
            this.Controls.Add(userInfoGroup);
            this.Controls.Add(postsGroup);
        }

        private void LoadUserData()
        {
            txtUsername.Text = currentUser.Username;
            txtEmail.Text = currentUser.Email;
            txtBio.Text = currentUser.Bio;
            txtLocation.Text = currentUser.Location;
            txtWebsite.Text = currentUser.Website;

            if (currentUser.BirthDate.HasValue)
            {
                dtpBirthDate.Value = currentUser.BirthDate.Value;
                dtpBirthDate.Checked = true;
            }
            else
            {
                dtpBirthDate.Checked = false;
            }

            txtJoinDate.Text = currentUser.JoinDate.ToString("MMMM dd, yyyy 'at' hh:mm tt");
            txtFriendsCount.Text = $"{currentUser.Friends.Count} friends";
            txtProfileCompletion.Text = $"{currentUser.ProfileCompletion}%";

            // Color code profile completion
            if (currentUser.ProfileCompletion >= 75)
                txtProfileCompletion.BackColor = Color.FromArgb(40, 167, 69);
            else if (currentUser.ProfileCompletion >= 50)
                txtProfileCompletion.BackColor = Color.FromArgb(255, 193, 7);
            else
                txtProfileCompletion.BackColor = Color.FromArgb(220, 53, 69);
        }

        private void LoadUserPosts()
        {
            postsList.Items.Clear();
            var userPosts = postService.GetUserPosts(currentUser.Username);

            if (userPosts.Count == 0)
            {
                postsList.Items.Add("No posts yet. Create your first post!");
                postsList.Items.Add("Go to the main feed to create a post.");
                return;
            }

            foreach (var post in userPosts)
            {
                string shortContent = post.Content.Length > 50 ?
                    post.Content.Substring(0, 50) + "..." : post.Content;
                string displayText = $"[{post.Timestamp:MM/dd HH:mm}] {shortContent} (❤️ {post.Likes} | 💬 {post.Comments.Count})";
                postsList.Items.Add(new ListItem(displayText, post.PostId));
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate email
                if (!ValidationHelper.IsValidEmail(txtEmail.Text))
                {
                    MessageBox.Show("Please enter a valid email address.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Update user object with new values
                currentUser.Email = txtEmail.Text;
                currentUser.Bio = txtBio.Text;
                currentUser.Location = txtLocation.Text;
                currentUser.Website = txtWebsite.Text;
                currentUser.BirthDate = dtpBirthDate.Checked ? dtpBirthDate.Value : (DateTime?)null;

                if (userService.UpdateProfile(currentUser))
                {
                    MessageBox.Show("Profile updated successfully! ✅", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUserData(); // Refresh to show updated completion percentage
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeletePost_Click(object sender, EventArgs e)
        {
            if (postsList.SelectedItem is ListItem selectedItem &&
                !selectedItem.Text.Contains("No posts yet"))
            {
                string postId = selectedItem.Value;
                DialogResult result = MessageBox.Show("Are you sure you want to delete this post?",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    if (postService.DeletePost(postId, currentUser.Username))
                    {
                        MessageBox.Show("Post deleted successfully! ✅", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadUserPosts();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete post.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a post to delete.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Helper class for list items with value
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