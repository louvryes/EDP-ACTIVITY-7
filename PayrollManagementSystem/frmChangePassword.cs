using System;
using System.Data;
using System.Windows.Forms;

namespace PayrollManagementSystem
{
    public partial class frmChangePassword : Form
    {
        private DatabaseHelper db;
        private int userId;

        public frmChangePassword(int id)
        {
            InitializeComponent();
            db = DatabaseHelper.GetInstance();
            userId = id;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(450, 320);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = "Change Password";

            Label lblTitle = new Label()
            {
                Text = "CHANGE PASSWORD",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(50, 20),
                Size = new Size(350, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblCurrent = new Label()
            {
                Text = "Current Password:",
                Font = new Font("Segoe UI", 10F),
                Location = new Point(40, 80),
                Size = new Size(130, 25)
            };

            TextBox txtCurrentPassword = new TextBox()
            {
                Name = "txtCurrentPassword",
                Font = new Font("Segoe UI", 10F),
                Location = new Point(180, 78),
                Size = new Size(220, 27),
                PasswordChar = '*'
            };

            Label lblNew = new Label()
            {
                Text = "New Password:",
                Font = new Font("Segoe UI", 10F),
                Location = new Point(40, 120),
                Size = new Size(130, 25)
            };

            TextBox txtNewPassword = new TextBox()
            {
                Name = "txtNewPassword",
                Font = new Font("Segoe UI", 10F),
                Location = new Point(180, 118),
                Size = new Size(220, 27),
                PasswordChar = '*'
            };

            Label lblConfirm = new Label()
            {
                Text = "Confirm Password:",
                Font = new Font("Segoe UI", 10F),
                Location = new Point(40, 160),
                Size = new Size(130, 25)
            };

            TextBox txtConfirmPassword = new TextBox()
            {
                Name = "txtConfirmPassword",
                Font = new Font("Segoe UI", 10F),
                Location = new Point(180, 158),
                Size = new Size(220, 27),
                PasswordChar = '*'
            };

            CheckBox chkShow = new CheckBox()
            {
                Text = "Show Password",
                Font = new Font("Segoe UI", 9F),
                Location = new Point(180, 190),
                AutoSize = true
            };

            Button btnChange = new Button()
            {
                Text = "CHANGE PASSWORD",
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(150, 230),
                Size = new Size(150, 40)
            };

            Label lblStatus = new Label()
            {
                Name = "lblStatus",
                Text = "",
                Font = new Font("Segoe UI", 9F),
                Location = new Point(40, 280),
                Size = new Size(370, 25),
                TextAlign = ContentAlignment.MiddleCenter
            };

            chkShow.CheckedChanged += (s, e) =>
            {
                txtCurrentPassword.PasswordChar = chkShow.Checked ? '\0' : '*';
                txtNewPassword.PasswordChar = chkShow.Checked ? '\0' : '*';
                txtConfirmPassword.PasswordChar = chkShow.Checked ? '\0' : '*';
            };

            btnChange.Click += (s, e) =>
            {
                string currentPass = txtCurrentPassword.Text;
                string newPass = txtNewPassword.Text;
                string confirmPass = txtConfirmPassword.Text;

                if (string.IsNullOrEmpty(currentPass))
                {
                    lblStatus.Text = "Enter current password.";
                    lblStatus.ForeColor = Color.Red;
                    return;
                }

                if (string.IsNullOrEmpty(newPass))
                {
                    lblStatus.Text = "Enter new password.";
                    lblStatus.ForeColor = Color.Red;
                    return;
                }

                if (newPass.Length < 6)
                {
                    lblStatus.Text = "Password must be at least 6 characters.";
                    lblStatus.ForeColor = Color.Red;
                    return;
                }

                if (newPass != confirmPass)
                {
                    lblStatus.Text = "New passwords do not match.";
                    lblStatus.ForeColor = Color.Red;
                    return;
                }

                // Verify current password
                DataRow user = db.GetUserByUsername(GetUsername());
                if (user != null)
                {
                    string storedHash = user["password_hash"].ToString();
                    if (storedHash == "temp_placeholder" && currentPass == "Admin123!")
                    {
                        if (db.ChangePassword(userId, newPass))
                        {
                            MessageBox.Show("Password changed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                        }
                    }
                    else if (BCrypt.Net.BCrypt.Verify(currentPass, storedHash))
                    {
                        if (db.ChangePassword(userId, newPass))
                        {
                            MessageBox.Show("Password changed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                        }
                        else
                        {
                            lblStatus.Text = "Failed to change password.";
                            lblStatus.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        lblStatus.Text = "Current password is incorrect.";
                        lblStatus.ForeColor = Color.Red;
                    }
                }
            };

            this.Controls.AddRange(new Control[] { lblTitle, lblCurrent, txtCurrentPassword, lblNew, txtNewPassword,
                                                   lblConfirm, txtConfirmPassword, chkShow, btnChange, lblStatus });
        }

        private string GetUsername()
        {
            DataTable dt = db.ExecuteQuery($"SELECT username FROM users WHERE user_id = {userId}");
            if (dt.Rows.Count > 0)
                return dt.Rows[0]["username"].ToString();
            return "";
        }
    }
}