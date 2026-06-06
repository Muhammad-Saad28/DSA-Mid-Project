using System;
using System.Drawing;
using System.Windows.Forms;
using ConnectHub.Models;
using ConnectHub.Services;

namespace ConnectHub.Forms
{
    public partial class EditPostForm : Form
    {
        private Post currentPost;
        private User currentUser;
        private PostService postService;
        private TextBox txtContent;
        private Label charCountLabel;

        public EditPostForm(Post post, User user)
        {
            currentPost = post;
            currentUser = user;
            postService = new PostService();
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            // Form setup
            this.Text = "✏️ Edit Post";
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.Black;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Title
            Label titleLabel = new Label();
            titleLabel.Text = "✏️ Edit Your Post";
            titleLabel.Font = new Font("Arial", 16, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(20, 20);
            titleLabel.AutoSize = true;

            // Content Label
            Label contentLabel = new Label();
            contentLabel.Text = "Post Content:";
            contentLabel.Font = new Font("Arial", 11, FontStyle.Bold);
            contentLabel.ForeColor = Color.White;
            contentLabel.Location = new Point(20, 70);
            contentLabel.AutoSize = true;

            // Content TextBox
            txtContent = new TextBox();
            txtContent.Multiline = true;
            txtContent.Size = new Size(440, 150);
            txtContent.Location = new Point(20, 100);
            txtContent.Font = new Font("Arial", 11);
            txtContent.Text = currentPost.Content;
            txtContent.ScrollBars = ScrollBars.Vertical;
            txtContent.BackColor = Color.FromArgb(50, 50, 50);
            txtContent.ForeColor = Color.White;

            // Character count
            charCountLabel = new Label();
            charCountLabel.Text = $"{txtContent.Text.Length}/500 characters";
            charCountLabel.Font = new Font("Arial", 9);
            charCountLabel.ForeColor = Color.Gray;
            charCountLabel.Location = new Point(20, 260);
            charCountLabel.AutoSize = true;

            txtContent.TextChanged += (s, e) => {
                charCountLabel.Text = $"{txtContent.Text.Length}/500 characters";

                // Change color if approaching limit
                if (txtContent.Text.Length > 450)
                {
                    charCountLabel.ForeColor = Color.Red;
                }
                else if (txtContent.Text.Length > 400)
                {
                    charCountLabel.ForeColor = Color.Orange;
                }
                else
                {
                    charCountLabel.ForeColor = Color.Gray;
                }
            };

            // Buttons Panel
            Panel buttonsPanel = new Panel();
            buttonsPanel.Location = new Point(20, 300);
            buttonsPanel.Size = new Size(440, 50);
            buttonsPanel.BackColor = Color.Black;

            // Save Button
            Button btnSave = new Button();
            btnSave.Text = "💾 Save Changes";
            btnSave.Location = new Point(0, 0);
            btnSave.Size = new Size(150, 40);
            btnSave.BackColor = Color.FromArgb(75, 181, 67);
            btnSave.ForeColor = Color.White;
            btnSave.Font = new Font("Arial", 11, FontStyle.Bold);
            btnSave.Click += btnSave_Click;

            // Cancel Button
            Button btnCancel = new Button();
            btnCancel.Text = "❌ Cancel";
            btnCancel.Location = new Point(160, 0);
            btnCancel.Size = new Size(130, 40);
            btnCancel.Font = new Font("Arial", 11);
            btnCancel.BackColor = Color.FromArgb(108, 117, 125);
            btnCancel.ForeColor = Color.White;
            btnCancel.Click += (s, e) => this.Close();

            // Delete Button
            Button btnDelete = new Button();
            btnDelete.Text = "🗑️ Delete Post";
            btnDelete.Location = new Point(300, 0);
            btnDelete.Size = new Size(140, 40);
            btnDelete.BackColor = Color.FromArgb(220, 53, 69);
            btnDelete.ForeColor = Color.White;
            btnDelete.Font = new Font("Arial", 11);
            btnDelete.Click += btnDelete_Click;

            buttonsPanel.Controls.AddRange(new Control[] { btnSave, btnCancel, btnDelete });

            // Add controls to form
            this.Controls.Add(titleLabel);
            this.Controls.Add(contentLabel);
            this.Controls.Add(txtContent);
            this.Controls.Add(charCountLabel);
            this.Controls.Add(buttonsPanel);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string newContent = txtContent.Text.Trim();

            if (string.IsNullOrWhiteSpace(newContent))
            {
                MessageBox.Show("Post content cannot be empty.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (newContent.Length > 500)
            {
                MessageBox.Show("Post content is too long. Maximum 500 characters allowed.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (postService.UpdatePost(currentPost.PostId, currentUser.Username, newContent))
            {
                MessageBox.Show("Post updated successfully! ✅", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Failed to update post.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this post? This action cannot be undone.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                if (postService.DeletePost(currentPost.PostId, currentUser.Username))
                {
                    MessageBox.Show("Post deleted successfully! ✅", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to delete post.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}