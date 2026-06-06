using System;
using System.Drawing;
using System.Windows.Forms;
using ConnectHub.Models;
using ConnectHub.Services;

namespace ConnectHub.Forms
{
    public partial class LoginForm : Form
    {
        private UserService userService;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Label titleLabel;
        private Label userLabel;
        private Label passLabel;
        private LinkLabel linkRegister;

        public LoginForm()
        {
            InitializeComponents();
            userService = new UserService();

            // Connect event handlers
            btnLogin.Click += btnLogin_Click;
            linkRegister.LinkClicked += linkRegister_LinkClicked;
        }

        private void InitializeComponents()
        {
            // Main Form
            this.Text = "ConnectHub - Login";
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.Black;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Title Label
            titleLabel = new Label();
            titleLabel.Text = "ConnectHub";
            titleLabel.Font = new Font("Arial", 24, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(125, 50);
            titleLabel.Size = new Size(250, 50);
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;

            // Username Label
            userLabel = new Label();
            userLabel.Text = "Username:";
            userLabel.Font = new Font("Arial", 10, FontStyle.Regular);
            userLabel.ForeColor = Color.White;
            userLabel.Location = new Point(100, 130);
            userLabel.Size = new Size(100, 20);

            // Username TextBox
            txtUsername = new TextBox();
            txtUsername.Font = new Font("Arial", 12);
            txtUsername.Location = new Point(100, 155);
            txtUsername.Size = new Size(300, 35);
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.BackColor = Color.FromArgb(50, 50, 50);
            txtUsername.ForeColor = Color.White;

            // Password Label
            passLabel = new Label();
            passLabel.Text = "Password:";
            passLabel.Font = new Font("Arial", 10, FontStyle.Regular);
            passLabel.ForeColor = Color.White;
            passLabel.Location = new Point(100, 195);
            passLabel.Size = new Size(100, 20);

            // Password TextBox
            txtPassword = new TextBox();
            txtPassword.Font = new Font("Arial", 12);
            txtPassword.Location = new Point(100, 220);
            txtPassword.Size = new Size(300, 35);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.BackColor = Color.FromArgb(50, 50, 50);
            txtPassword.ForeColor = Color.White;

            // Login Button
            btnLogin = new Button();
            btnLogin.Text = "Login";
            btnLogin.BackColor = Color.FromArgb(67, 97, 238);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Arial", 12, FontStyle.Bold);
            btnLogin.Location = new Point(100, 270);
            btnLogin.Size = new Size(300, 40);

            // Register Link
            linkRegister = new LinkLabel();
            linkRegister.Text = "Don't have an account? Register here";
            linkRegister.Location = new Point(125, 320);
            linkRegister.Size = new Size(250, 20);
            linkRegister.TextAlign = ContentAlignment.MiddleCenter;
            linkRegister.LinkColor = Color.FromArgb(67, 97, 238);
            linkRegister.ActiveLinkColor = Color.FromArgb(87, 117, 255);
            linkRegister.VisitedLinkColor = Color.FromArgb(67, 97, 238);

            // Add controls to form
            this.Controls.Add(titleLabel);
            this.Controls.Add(userLabel);
            this.Controls.Add(txtUsername);
            this.Controls.Add(passLabel);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnLogin);
            this.Controls.Add(linkRegister);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Login(txtUsername.Text, txtPassword.Text);
        }

        private void linkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ShowRegisterForm();
        }

        private void Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            User user = userService.Login(username, password);
            if (user != null)
            {
                this.Hide();
                Form1 mainForm = new Form1(user);
                mainForm.Closed += (s, e) => this.Close();
                mainForm.Show();
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowRegisterForm()
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.ShowDialog();
        }
    }
}