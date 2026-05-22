using System;
using System.Data;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace PayrollManagementSystem
{
    public partial class frmPasswordRecovery : Form
    {
        private DatabaseHelper db;

        public frmPasswordRecovery()
        {
            InitializeComponent();
            db = DatabaseHelper.GetInstance();
            this.StartPosition = FormStartPosition.CenterParent;
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = "Password Recovery";
            this.Size = new System.Drawing.Size(450, 300);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            Label lblTitle = new Label()
            {
                Text = "PASSWORD RECOVERY",
                Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(52, 73, 94),
                Location = new System.Drawing.Point(50, 20),
                Size = new System.Drawing.Size(350, 30),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };

            Label lblInstruction = new Label()
            {
                Text = "Enter your email address to receive a password reset link.",
                Font = new System.Drawing.Font("Segoe UI", 9F),
                ForeColor = System.Drawing.Color.Gray,
                Location = new System.Drawing.Point(50, 60),
                Size = new System.Drawing.Size(350, 25),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };

            Label lblEmail = new Label()
            {
                Text = "Email Address:",
                Font = new System.Drawing.Font("Segoe UI", 10F),
                Location = new System.Drawing.Point(50, 110),
                Size = new System.Drawing.Size(100, 25)
            };

            TextBox txtEmail = new TextBox()
            {
                Name = "txtEmail",
                Font = new System.Drawing.Font("Segoe UI", 10F),
                Location = new System.Drawing.Point(160, 108),
                Size = new System.Drawing.Size(230, 27)
            };

            Button btnSend = new Button()
            {
                Text = "Send Reset Link",
                BackColor = System.Drawing.Color.FromArgb(52, 152, 219),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(150, 160),
                Size = new System.Drawing.Size(150, 40)
            };

            Label lblStatus = new Label()
            {
                Name = "lblStatus",
                Text = "",
                Font = new System.Drawing.Font("Segoe UI", 9F),
                Location = new System.Drawing.Point(50, 220),
                Size = new System.Drawing.Size(350, 30),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };

            btnSend.Click += async (s, e) =>
            {
                string email = txtEmail.Text.Trim();

                if (string.IsNullOrEmpty(email))
                {
                    lblStatus.Text = "Please enter your email address.";
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                btnSend.Enabled = false;
                lblStatus.Text = "Checking email address...";
                lblStatus.ForeColor = System.Drawing.Color.Blue;

                try
                {
                    DataRow user = db.GetUserByEmail(email);

                    if (user == null)
                    {
                        lblStatus.Text = "Email address not found in our records.";
                        lblStatus.ForeColor = System.Drawing.Color.Red;
                        btnSend.Enabled = true;
                        return;
                    }

                    // Generate reset token
                    string resetToken = GenerateResetToken();
                    DateTime expiry = DateTime.Now.AddHours(24);

                    if (db.SetResetToken(email, resetToken, expiry))
                    {
                        // Send email
                        await SendResetEmail(email, resetToken);

                        lblStatus.Text = "Reset link sent to your email!";
                        lblStatus.ForeColor = System.Drawing.Color.Green;

                        MessageBox.Show("A password reset link has been sent to your email.\n" +
                                      "Please check your inbox and follow the instructions.\n\n" +
                                      "Note: The link expires in 24 hours.",
                                      "Reset Link Sent",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Information);

                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        lblStatus.Text = "Failed to process request.";
                        lblStatus.ForeColor = System.Drawing.Color.Red;
                    }
                }
                catch (Exception ex)
                {
                    lblStatus.Text = $"Error: {ex.Message}";
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                }
                finally
                {
                    btnSend.Enabled = true;
                }
            };

            this.Controls.AddRange(new Control[] { lblTitle, lblInstruction, lblEmail, txtEmail, btnSend, lblStatus });
        }

        private string GenerateResetToken()
        {
            using (var rng = RandomNumberGenerator.Create())
            {
                byte[] tokenData = new byte[32];
                rng.GetBytes(tokenData);
                return Convert.ToBase64String(tokenData).Replace('+', '-').Replace('/', '_').TrimEnd('=');
            }
        }

        private async System.Threading.Tasks.Task SendResetEmail(string email, string resetToken)
        {
            // Display token in a dialog for testing (since email might not be configured)
            // In production, uncomment the SMTP code

            DialogResult result = MessageBox.Show(
                $"Reset token generated for {email}\n\nToken: {resetToken}\n\n" +
                "For testing purposes, you can copy this token.\n\n" +
                "Would you like to open the reset form now?",
                "Password Reset",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Open reset password form
                frmResetPassword resetForm = new frmResetPassword(email, resetToken);
                resetForm.ShowDialog();
            }

            /* 
            // ACTUAL EMAIL SENDING CODE (uncomment and configure for production)
            try
            {
                var smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential("your-email@gmail.com", "your-app-password"),
                    EnableSsl = true,
                };
                
                var mailMessage = new MailMessage
                {
                    From = new MailAddress("noreply@payrollsystem.com"),
                    Subject = "Password Reset - Payroll Management System",
                    Body = $@"
                        <html>
                        <body style='font-family: Arial, sans-serif;'>
                            <h2>Password Reset Request</h2>
                            <p>We received a request to reset your password.</p>
                            <p>Click the button below to reset your password (valid for 24 hours):</p>
                            <p>
                                <a href='http://localhost/reset?token={resetToken}' 
                                   style='background-color: #3498db; color: white; padding: 10px 20px; 
                                          text-decoration: none; border-radius: 5px;'>
                                    Reset Password
                                </a>
                            </p>
                            <p>If you didn't request this, please ignore this email.</p>
                            <hr>
                            <small>Payroll Management System</small>
                        </body>
                        </html>",
                    IsBodyHtml = true,
                };
                mailMessage.To.Add(email);
                
                await smtpClient.SendMailAsync(mailMessage);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Email error: {ex.Message}");
                throw;
            }
            */
        }
    }
}