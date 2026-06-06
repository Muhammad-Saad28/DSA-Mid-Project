using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ConnectHub.Services;

namespace ConnectHub.Forms
{
    public partial class RegisterForm : Form
    {
        private UserService userService;
        private TextBox txtUsername;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private Label titleLabel;
        private Label userLabel;
        private Label emailLabel;
        private Label passLabel;
        private Label confirmLabel;
        private Button btnRegister;
        private LinkLabel linkLogin;
        private TextBox txtConfirmPassword;

        // NEW: Validation feedback labels
        private Label usernameValidation;
        private Label passwordValidation;
        private Label emailValidation;

        public RegisterForm()
        {
            InitializeComponents();
            userService = new UserService();

            // Connect event handlers
            btnRegister.Click += btnRegister_Click;
            linkLogin.LinkClicked += linkLogin_LinkClicked;

            // NEW: Real-time validation
            txtUsername.TextChanged += (s, e) => ValidateUsername();
            txtPassword.TextChanged += (s, e) => ValidatePassword();
            txtEmail.TextChanged += (s, e) => ValidateEmail();
            txtConfirmPassword.TextChanged += (s, e) => ValidatePasswordMatch();
        }

        private void InitializeComponents()
        {
            // Main Form
            this.Text = "ConnectHub - Register";
            this.Size = new Size(500, 650); // Increased height for validation labels
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.Black;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Title Label
            titleLabel = new Label();
            titleLabel.Text = "Create Account";
            titleLabel.Font = new Font("Arial", 20, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(125, 30);
            titleLabel.Size = new Size(250, 50);
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;

            // Username Label
            userLabel = new Label();
            userLabel.Text = "Username:";
            userLabel.Font = new Font("Arial", 10, FontStyle.Regular);
            userLabel.ForeColor = Color.White;
            userLabel.Location = new Point(50, 100);
            userLabel.Size = new Size(100, 20);

            // Username TextBox
            txtUsername = new TextBox();
            txtUsername.Font = new Font("Arial", 12);
            txtUsername.Location = new Point(50, 125);
            txtUsername.Size = new Size(400, 35);
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.BackColor = Color.FromArgb(50, 50, 50);
            txtUsername.ForeColor = Color.White;

            // NEW: Username validation feedback
            usernameValidation = new Label();
            usernameValidation.Font = new Font("Arial", 8);
            usernameValidation.Location = new Point(50, 160);
            usernameValidation.Size = new Size(400, 15);
            usernameValidation.ForeColor = Color.Red;

            // Email Label
            emailLabel = new Label();
            emailLabel.Text = "Email:";
            emailLabel.Font = new Font("Arial", 10, FontStyle.Regular);
            emailLabel.ForeColor = Color.White;
            emailLabel.Location = new Point(50, 185);
            emailLabel.Size = new Size(100, 20);

            // Email TextBox
            txtEmail = new TextBox();
            txtEmail.Font = new Font("Arial", 12);
            txtEmail.Location = new Point(50, 210);
            txtEmail.Size = new Size(400, 35);
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.BackColor = Color.FromArgb(50, 50, 50);
            txtEmail.ForeColor = Color.White;

            // NEW: Email validation feedback
            emailValidation = new Label();
            emailValidation.Font = new Font("Arial", 8);
            emailValidation.Location = new Point(50, 245);
            emailValidation.Size = new Size(400, 15);
            emailValidation.ForeColor = Color.Red;

            // Password Label
            passLabel = new Label();
            passLabel.Text = "Password:";
            passLabel.Font = new Font("Arial", 10, FontStyle.Regular);
            passLabel.ForeColor = Color.White;
            passLabel.Location = new Point(50, 270);
            passLabel.Size = new Size(100, 20);

            // Password TextBox
            txtPassword = new TextBox();
            txtPassword.Font = new Font("Arial", 12);
            txtPassword.Location = new Point(50, 295);
            txtPassword.Size = new Size(400, 35);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.BackColor = Color.FromArgb(50, 50, 50);
            txtPassword.ForeColor = Color.White;

            // NEW: Password validation feedback
            passwordValidation = new Label();
            passwordValidation.Font = new Font("Arial", 8);
            passwordValidation.Location = new Point(50, 330);
            passwordValidation.Size = new Size(400, 15);
            passwordValidation.ForeColor = Color.Red;

            // Confirm Password Label
            confirmLabel = new Label();
            confirmLabel.Text = "Confirm Password:";
            confirmLabel.Font = new Font("Arial", 10, FontStyle.Regular);
            confirmLabel.ForeColor = Color.White;
            confirmLabel.Location = new Point(50, 355);
            confirmLabel.Size = new Size(150, 20);

            // Confirm Password TextBox
            txtConfirmPassword = new TextBox();
            txtConfirmPassword.Font = new Font("Arial", 12);
            txtConfirmPassword.Location = new Point(50, 380);
            txtConfirmPassword.Size = new Size(400, 35);
            txtConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
            txtConfirmPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.BackColor = Color.FromArgb(50, 50, 50);
            txtConfirmPassword.ForeColor = Color.White;

            // NEW: Password match validation
            Label passwordMatchValidation = new Label();
            passwordMatchValidation.Font = new Font("Arial", 8);
            passwordMatchValidation.Location = new Point(50, 415);
            passwordMatchValidation.Size = new Size(400, 15);
            passwordMatchValidation.ForeColor = Color.Red;
            passwordMatchValidation.Name = "passwordMatchValidation";

            // Register Button
            btnRegister = new Button();
            btnRegister.Text = "Register";
            btnRegister.BackColor = Color.FromArgb(67, 97, 238);
            btnRegister.ForeColor = Color.White;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Arial", 12, FontStyle.Bold);
            btnRegister.Location = new Point(50, 450);
            btnRegister.Size = new Size(400, 40);

            // Login Link
            linkLogin = new LinkLabel();
            linkLogin.Text = "Already have an account? Login here";
            linkLogin.Location = new Point(125, 500);
            linkLogin.Size = new Size(250, 20);
            linkLogin.TextAlign = ContentAlignment.MiddleCenter;
            linkLogin.LinkColor = Color.FromArgb(67, 97, 238);
            linkLogin.ActiveLinkColor = Color.FromArgb(87, 117, 255);
            linkLogin.VisitedLinkColor = Color.FromArgb(67, 97, 238);

            // Add controls to form
            this.Controls.Add(titleLabel);
            this.Controls.Add(userLabel);
            this.Controls.Add(txtUsername);
            this.Controls.Add(usernameValidation);
            this.Controls.Add(emailLabel);
            this.Controls.Add(txtEmail);
            this.Controls.Add(emailValidation);
            this.Controls.Add(passLabel);
            this.Controls.Add(txtPassword);
            this.Controls.Add(passwordValidation);
            this.Controls.Add(confirmLabel);
            this.Controls.Add(txtConfirmPassword);
            this.Controls.Add(passwordMatchValidation);
            this.Controls.Add(btnRegister);
            this.Controls.Add(linkLogin);
        }

        // NEW: Real-time validation methods
        private void ValidateUsername()
        {
            string error = ValidationHelper.GetUsernameValidationMessage(txtUsername.Text);
            usernameValidation.Text = error ?? "";
            usernameValidation.ForeColor = string.IsNullOrEmpty(error) ? Color.Green : Color.Red;

            if (string.IsNullOrEmpty(error))
            {
                txtUsername.BackColor = Color.FromArgb(50, 50, 50);
            }
            else
            {
                txtUsername.BackColor = Color.FromArgb(80, 50, 50); // Light red background
            }
        }

        private void ValidatePassword()
        {
            string error = ValidationHelper.GetPasswordValidationMessage(txtPassword.Text);
            passwordValidation.Text = error ?? "";
            passwordValidation.ForeColor = string.IsNullOrEmpty(error) ? Color.Green : Color.Red;

            if (string.IsNullOrEmpty(error))
            {
                txtPassword.BackColor = Color.FromArgb(50, 50, 50);
            }
            else
            {
                txtPassword.BackColor = Color.FromArgb(80, 50, 50);
            }

            ValidatePasswordMatch(); // Also check if passwords match
        }

        private void ValidatePasswordMatch()
        {
            var matchLabel = this.Controls.Find("passwordMatchValidation", true).FirstOrDefault() as Label;
            if (matchLabel != null)
            {
                if (txtPassword.Text != txtConfirmPassword.Text && !string.IsNullOrEmpty(txtConfirmPassword.Text))
                {
                    matchLabel.Text = "Passwords do not match";
                    matchLabel.ForeColor = Color.Red;
                    txtConfirmPassword.BackColor = Color.FromArgb(80, 50, 50);
                }
                else
                {
                    matchLabel.Text = "";
                    txtConfirmPassword.BackColor = Color.FromArgb(50, 50, 50);
                }
            }
        }

        private void ValidateEmail()
        {
            if (string.IsNullOrEmpty(txtEmail.Text))
            {
                emailValidation.Text = "";
                txtEmail.BackColor = Color.FromArgb(50, 50, 50);
            }
            else if (!ValidationHelper.IsValidEmail(txtEmail.Text))
            {
                emailValidation.Text = "Please enter a valid email address";
                emailValidation.ForeColor = Color.Red;
                txtEmail.BackColor = Color.FromArgb(80, 50, 50);
            }
            else
            {
                emailValidation.Text = "Valid email format";
                emailValidation.ForeColor = Color.Green;
                txtEmail.BackColor = Color.FromArgb(50, 50, 50);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            Register(txtUsername.Text, txtEmail.Text, txtPassword.Text, txtConfirmPassword.Text);
        }

        private void linkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }

        private void Register(string username, string email, string password, string confirmPassword)
        {
            try
            {
                // Use enhanced validation
                if (userService.RegisterUser(username, password, email))
                {
                    MessageBox.Show("Registration successful! Please login.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (ArgumentException ex)
            {
                // NEW: Specific validation errors from UserService
                MessageBox.Show(ex.Message, "Registration Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // NEW: System errors
                MessageBox.Show(ex.Message, "System Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}