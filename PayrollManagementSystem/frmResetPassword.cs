using System;
using System.Windows.Forms;

namespace PayrollManagementSystem
{
    public partial class frmResetPassword : Form
    {
        private DatabaseHelper db;
        private string email;
        private string token;

        public frmResetPassword(string userEmail, string resetToken)
        {
            InitializeComponent();
            db = DatabaseHelper.GetInstance();
            email = userEmail;
            token = resetToken;
            this.StartPosition = FormStartPosition.CenterParent;
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = "Reset Password";
            this.Size = new System.Drawing.Size(450, 350);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Label lblTitle = new Label()
            {
                Text = "RESET YOUR PASSWORD",
                Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(52, 73, 94),
                Location = new System.Drawing.Point(50, 20),
                Size = new System.Drawing.Size(350, 30),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };

            Label lblNewPass = new Label()
            {
                Text = "New Password:",
                Font = new System.Drawing.Font("Segoe UI", 10F),
                Location = new System.Drawing.Point(50, 80),
                Size = new System.Drawing.Size(110, 25)
            };

            TextBox txtNewPassword = new TextBox()
            {
                Name = "txtNewPassword",
                Font = new System.Drawing.Font("Segoe UI", 10F),
                Location = new System.Drawing.Point(170, 78),
                Size = new System.Drawing.Size(230, 27),
                PasswordChar = '*'
            };

            Label lblConfirm = new Label()
            {
                Text = "Confirm Password:",
                Font = new System.Drawing.Font("Segoe UI", 10F),
                Location = new System.Drawing.Point(50, 120),
                Size = new System.Drawing.Size(110, 25)
            };

            TextBox txtConfirmPassword = new TextBox()
            {
                Name = "txtConfirmPassword",
                Font = new System.Drawing.Font("Segoe UI", 10F),
                Location = new System.Drawing.Point(170, 118),
                Size = new System.Drawing.Size(230, 27),
                PasswordChar = '*'
            };

            CheckBox chkShow = new CheckBox()
            {
                Text = "Show Password",
                Font = new System.Drawing.Font("Segoe UI", 9F),
                Location = new System.Drawing.Point(170, 150),
                Size = new System.Drawing.Size(120, 20)
            };

            Button btnReset = new Button()
            {
                Text = "RESET PASSWORD",
                BackColor = System.Drawing.Color.FromArgb(46, 204, 113),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(150, 190),
                Size = new System.Drawing.Size(150, 40)
            };

            Label lblStatus = new Label()
            {
                Name = "lblStatus",
                Text = "",
                Font = new System.Drawing.Font("Segoe UI", 9F),
                Location = new System.Drawing.Point(50, 250),
                Size = new System.Drawing.Size(350, 30),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };

            chkShow.CheckedChanged += (s, e) =>
            {
                txtNewPassword.PasswordChar = chkShow.Checked ? '\0' : '*';
                txtConfirmPassword.PasswordChar = chkShow.Checked ? '\0' : '*';
            };

            btnReset.Click += (s, e) =>
            {
                string newPass = txtNewPassword.Text;
                string confirmPass = txtConfirmPassword.Text;

                if (string.IsNullOrEmpty(newPass))
                {
                    lblStatus.Text = "Please enter a new password.";
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                if (newPass.Length < 6)
                {
                    lblStatus.Text = "Password must be at least 6 characters.";
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                if (newPass != confirmPass)
                {
                    lblStatus.Text = "Passwords do not match.";
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                // Verify token and reset password
                string verifiedEmail;
                if (db.VerifyResetToken(token, out verifiedEmail) && verifiedEmail == email)
                {
                    if (db.ResetPassword(token, newPass))
                    {
                        MessageBox.Show("Your password has been successfully reset!\n\nPlease login with your new password.",
                                      "Password Reset Successful",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        lblStatus.Text = "Failed to reset password. Please try again.";
                        lblStatus.ForeColor = System.Drawing.Color.Red;
                    }
                }
                else
                {
                    lblStatus.Text = "Invalid or expired reset token. Please request a new reset.";
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                }
            };

            this.Controls.AddRange(new Control[] { lblTitle, lblNewPass, txtNewPassword, lblConfirm,
                                                   txtConfirmPassword, chkShow, btnReset, lblStatus });
        }
    }
}