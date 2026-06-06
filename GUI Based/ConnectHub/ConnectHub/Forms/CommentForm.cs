using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ConnectHub.Models;
using ConnectHub.Services;

namespace ConnectHub.Forms
{
    public partial class CommentForm : Form
    {
        private Post currentPost;
        private User currentUser;
        private PostService postService;
        private ListBox commentsList;
        private TextBox txtComment;

        public CommentForm(Post post, User user)
        {
            currentPost = post;
            currentUser = user;
            postService = new PostService();
            InitializeComponents();
            LoadComments();
        }

        private void InitializeComponents()
        {
            // Form setup
            this.Text = $"💬 Comments - {currentPost.Username}'s Post";
            this.Size = new Size(500, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.Black;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Title
            Label titleLabel = new Label();
            titleLabel.Text = $"💬 Comments ({currentPost.Comments.Count})";
            titleLabel.Font = new Font("Arial", 14, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.Location = new Point(20, 20);
            titleLabel.AutoSize = true;

            // Post Content Preview
            GroupBox postPreviewGroup = new GroupBox();
            postPreviewGroup.Text = "📄 Post Preview";
            postPreviewGroup.Location = new Point(20, 60);
            postPreviewGroup.Size = new Size(460, 80);
            postPreviewGroup.Font = new Font("Arial", 9, FontStyle.Bold);
            postPreviewGroup.ForeColor = Color.White;
            postPreviewGroup.BackColor = Color.FromArgb(30, 30, 30);

            Label postContent = new Label();
            postContent.Text = currentPost.Content.Length > 100 ?
                currentPost.Content.Substring(0, 100) + "..." : currentPost.Content;
            postContent.Location = new Point(10, 25);
            postContent.Size = new Size(440, 50);
            postContent.Font = new Font("Arial", 9);
            postContent.TextAlign = ContentAlignment.MiddleLeft;
            postContent.ForeColor = Color.White;
            postContent.BackColor = Color.FromArgb(30, 30, 30);

            postPreviewGroup.Controls.Add(postContent);

            // Comments List
            GroupBox commentsGroup = new GroupBox();
            commentsGroup.Text = "💭 All Comments";
            commentsGroup.Location = new Point(20, 160);
            commentsGroup.Size = new Size(460, 300);
            commentsGroup.Font = new Font("Arial", 10, FontStyle.Bold);
            commentsGroup.ForeColor = Color.White;
            commentsGroup.BackColor = Color.FromArgb(30, 30, 30);

            commentsList = new ListBox();
            commentsList.Location = new Point(10, 25);
            commentsList.Size = new Size(440, 200);
            commentsList.Font = new Font("Arial", 9);
            commentsList.BackColor = Color.FromArgb(50, 50, 50);
            commentsList.ForeColor = Color.White;

            // Delete Comment Button
            Button btnDeleteComment = new Button();
            btnDeleteComment.Text = "🗑️ Delete Selected Comment";
            btnDeleteComment.Location = new Point(10, 235);
            btnDeleteComment.Size = new Size(200, 35);
            btnDeleteComment.BackColor = Color.FromArgb(220, 53, 69);
            btnDeleteComment.ForeColor = Color.White;
            btnDeleteComment.Font = new Font("Arial", 9);
            btnDeleteComment.Click += btnDeleteComment_Click;

            // Refresh Button
            Button btnRefresh = new Button();
            btnRefresh.Text = "🔄 Refresh";
            btnRefresh.Location = new Point(220, 235);
            btnRefresh.Size = new Size(110, 35);
            btnRefresh.Font = new Font("Arial", 9);
            btnRefresh.BackColor = Color.FromArgb(67, 97, 238);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Click += (s, e) => LoadComments();

            commentsGroup.Controls.AddRange(new Control[] { commentsList, btnDeleteComment, btnRefresh });

            // Add Comment Section
            GroupBox addCommentGroup = new GroupBox();
            addCommentGroup.Text = "💬 Add New Comment";
            addCommentGroup.Location = new Point(20, 480);
            addCommentGroup.Size = new Size(460, 100);
            addCommentGroup.Font = new Font("Arial", 10, FontStyle.Bold);
            addCommentGroup.ForeColor = Color.White;
            addCommentGroup.BackColor = Color.FromArgb(30, 30, 30);

            txtComment = new TextBox();
            txtComment.Multiline = true;
            txtComment.Size = new Size(350, 60);
            txtComment.Location = new Point(10, 25);
            txtComment.Font = new Font("Arial", 10);
            txtComment.BackColor = Color.FromArgb(50, 50, 50);
            txtComment.ForeColor = Color.White;

            // Custom placeholder implementation
            txtComment.Text = "Write your comment here...";
            txtComment.ForeColor = Color.Gray;
            txtComment.Enter += (s, e) =>
            {
                if (txtComment.Text == "Write your comment here...")
                {
                    txtComment.Text = "";
                    txtComment.ForeColor = Color.White;
                }
            };
            txtComment.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtComment.Text))
                {
                    txtComment.Text = "Write your comment here...";
                    txtComment.ForeColor = Color.Gray;
                }
            };

            Button btnAddComment = new Button();
            btnAddComment.Text = "➕ Add";
            btnAddComment.Location = new Point(370, 35);
            btnAddComment.Size = new Size(80, 35);
            btnAddComment.BackColor = Color.FromArgb(75, 181, 67);
            btnAddComment.ForeColor = Color.White;
            btnAddComment.Font = new Font("Arial", 10, FontStyle.Bold);
            btnAddComment.Click += btnAddComment_Click;

            addCommentGroup.Controls.AddRange(new Control[] { txtComment, btnAddComment });
            btnAddComment.Click += (s, e) =>
            {
                // Handle placeholder text when adding comment
                string commentContent = txtComment.Text;
                if (commentContent == "Write your comment here..." || string.IsNullOrWhiteSpace(commentContent))
                {
                    MessageBox.Show("Please enter a comment.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (commentContent.Length > 300)
                {
                    MessageBox.Show("Comment is too long. Maximum 300 characters allowed.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (postService.AddComment(currentPost.PostId, currentUser.Username, commentContent))
                {
                    MessageBox.Show("Comment added successfully! ✅", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtComment.Clear();

                    // Reset placeholder
                    txtComment.Text = "Write your comment here...";
                    txtComment.ForeColor = Color.Gray;

                    LoadComments();
                }
                else
                {
                    MessageBox.Show("Failed to add comment.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            addCommentGroup.Controls.AddRange(new Control[] { txtComment, btnAddComment });

            // Close button
            Button btnClose = new Button();
            btnClose.Text = "Close";
            btnClose.Location = new Point(200, 590);
            btnClose.Size = new Size(100, 35);
            btnClose.Font = new Font("Arial", 10);
            btnClose.BackColor = Color.FromArgb(108, 117, 125);
            btnClose.ForeColor = Color.White;
            btnClose.Click += (s, e) => this.Close();

            // Add controls to form
            this.Controls.Add(titleLabel);
            this.Controls.Add(postPreviewGroup);
            this.Controls.Add(commentsGroup);
            this.Controls.Add(addCommentGroup);
            this.Controls.Add(btnClose);
        }

        private void LoadComments()
        {
            commentsList.Items.Clear();

            // Reload comments from service
            var updatedComments = postService.GetPostComments(currentPost.PostId);
            currentPost.Comments = updatedComments;

            var comments = currentPost.Comments.OrderByDescending(c => c.Timestamp).ToList();

            if (comments.Count == 0)
            {
                commentsList.Items.Add("No comments yet. Be the first to comment! 💬");
                return;
            }

            foreach (var comment in comments)
            {
                string displayText = $"[{comment.Timestamp:MM/dd HH:mm}] 👤 {comment.Username}: {comment.Content}";
                commentsList.Items.Add(new ListItem(displayText, comment.CommentId, comment.Username));
            }
        }

        private void btnAddComment_Click(object sender, EventArgs e)
        {
            string commentContent = txtComment.Text.Trim();
            if (string.IsNullOrWhiteSpace(commentContent))
            {
                MessageBox.Show("Please enter a comment.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (commentContent.Length > 300)
            {
                MessageBox.Show("Comment is too long. Maximum 300 characters allowed.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (postService.AddComment(currentPost.PostId, currentUser.Username, commentContent))
            {
                MessageBox.Show("Comment added successfully! ✅", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtComment.Clear();
                LoadComments();
            }
            else
            {
                MessageBox.Show("Failed to add comment.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteComment_Click(object sender, EventArgs e)
        {
            if (commentsList.SelectedItem is ListItem selectedItem &&
                !selectedItem.Text.Contains("No comments yet"))
            {
                string commentId = selectedItem.Value;
                string commentOwner = selectedItem.AdditionalInfo.ToString();

                // Only allow deletion if user owns the comment or the post
                if (commentOwner != currentUser.Username && currentPost.Username != currentUser.Username)
                {
                    MessageBox.Show("You can only delete your own comments.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure you want to delete this comment?",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    if (postService.DeleteComment(currentPost.PostId, commentId, currentUser.Username))
                    {
                        MessageBox.Show("Comment deleted successfully! ✅", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadComments();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete comment.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a comment to delete.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Helper class for list items
        private class ListItem
        {
            public string Text { get; set; }
            public string Value { get; set; }
            public string AdditionalInfo { get; set; }

            public ListItem(string text, string value, string additionalInfo = "")
            {
                Text = text;
                Value = value;
                AdditionalInfo = additionalInfo;
            }

            public override string ToString()
            {
                return Text;
            }
        }
    }
}