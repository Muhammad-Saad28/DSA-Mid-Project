using System;
using System.Drawing;
using System.Windows.Forms;
using ConnectHub.Models;
using ConnectHub.Services;

namespace ConnectHub.Forms
{
    public partial class SettingsForm : Form
    {
        private User currentUser;
        private UserService userService;

        public SettingsForm(User user)
        {
            currentUser = user;
            userService = new UserService();
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            // Form setup
            this.Text = "⚙️ Settings";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.Black;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Title
            Label titleLabel = new Label();
            titleLabel.Text = "⚙️ Settings";
            titleLabel.Font = new Font("Arial", 18, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(20, 20);
            titleLabel.AutoSize = true;

            // User info display
            Label userInfoLabel = new Label();
            userInfoLabel.Text = $"Logged in as: {currentUser.Username}";
            userInfoLabel.Font = new Font("Arial", 10);
            userInfoLabel.ForeColor = Color.LightGray;
            userInfoLabel.Location = new Point(20, 60);
            userInfoLabel.AutoSize = true;

            // Profile Section
            GroupBox profileGroup = new GroupBox();
            profileGroup.Text = "👤 Profile Management";
            profileGroup.Location = new Point(20, 100);
            profileGroup.Size = new Size(550, 150);
            profileGroup.Font = new Font("Arial", 11, FontStyle.Bold);
            profileGroup.ForeColor = Color.White;
            profileGroup.BackColor = Color.FromArgb(30, 30, 30);

            Button btnViewProfile = new Button();
            btnViewProfile.Text = "👁️ View Profile";
            btnViewProfile.Location = new Point(20, 35);
            btnViewProfile.Size = new Size(510, 45);
            btnViewProfile.BackColor = Color.FromArgb(67, 97, 238);
            btnViewProfile.ForeColor = Color.White;
            btnViewProfile.Font = new Font("Arial", 11, FontStyle.Bold);
            btnViewProfile.Click += (s, e) =>
            {
                ProfileForm profileForm = new ProfileForm(currentUser, isViewOnly: true);
                profileForm.ShowDialog();
                // Refresh user data after profile form closes
                currentUser = userService.Login(currentUser.Username, currentUser.Password);
            };

            Button btnEditProfile = new Button();
            btnEditProfile.Text = "✏️ Edit Profile";
            btnEditProfile.Location = new Point(20, 90);
            btnEditProfile.Size = new Size(510, 45);
            btnEditProfile.BackColor = Color.FromArgb(75, 181, 67);
            btnEditProfile.ForeColor = Color.White;
            btnEditProfile.Font = new Font("Arial", 11, FontStyle.Bold);
            btnEditProfile.Click += (s, e) =>
            {
                ProfileForm profileForm = new ProfileForm(currentUser, isViewOnly: false);
                profileForm.ShowDialog();
                // Refresh user data after profile form closes
                currentUser = userService.Login(currentUser.Username, currentUser.Password);
            };

            profileGroup.Controls.AddRange(new Control[] { btnViewProfile, btnEditProfile });

            // About Section
            GroupBox aboutGroup = new GroupBox();
            aboutGroup.Text = "ℹ️ About";
            aboutGroup.Location = new Point(20, 270);
            aboutGroup.Size = new Size(550, 130);
            aboutGroup.Font = new Font("Arial", 11, FontStyle.Bold);
            aboutGroup.ForeColor = Color.White;
            aboutGroup.BackColor = Color.FromArgb(30, 30, 30);

            Label aboutLabel = new Label();
            aboutLabel.Text = "ConnectHub - Social Media Application\n\n" +
                             "Version: 2.0\n" +
                             "Developed with C# WinForms\n\n" +
                             "Features: Posts, Friends, Feed, Undo";
            aboutLabel.Location = new Point(20, 30);
            aboutLabel.Size = new Size(510, 90);
            aboutLabel.Font = new Font("Arial", 9);
            aboutLabel.ForeColor = Color.LightGray;

            aboutGroup.Controls.Add(aboutLabel);

            // Close button
            Button btnClose = new Button();
            btnClose.Text = "Close";
            btnClose.Location = new Point(250, 420);
            btnClose.Size = new Size(100, 40);
            btnClose.Font = new Font("Arial", 11);
            btnClose.BackColor = Color.FromArgb(108, 117, 125);
            btnClose.ForeColor = Color.White;
            btnClose.Click += (s, e) => this.Close();

            // Add controls to form
            this.Controls.Add(titleLabel);
            this.Controls.Add(userInfoLabel);
            this.Controls.Add(profileGroup);
            this.Controls.Add(aboutGroup);
            this.Controls.Add(btnClose);
        }
    }
}
