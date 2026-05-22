using System;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;

namespace PayrollManagementSystem
{
    public partial class frmLogin : Form
    {
        private DatabaseHelper db;
        private int loginAttempts = 0;

        public frmLogin()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            // Apply custom styling after InitializeComponent
            CustomizeForm();

            db = DatabaseHelper.GetInstance();
            EnsureAdminExists();
        }

        private void CustomizeForm()
        {
            // Form settings
            this.Text = "Arcane Enterprises - Payroll System Login";
            this.Size = new System.Drawing.Size(650, 620);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = System.Drawing.Color.FromArgb(240, 242, 245);

            // Clear existing controls and create new ones
            this.Controls.Clear();

            // Main Container Panel
            Panel panelContainer = new Panel()
            {
                BackColor = System.Drawing.Color.White,
                Location = new System.Drawing.Point(75, 40),
                Size = new System.Drawing.Size(500, 530),
                BorderStyle = BorderStyle.FixedSingle
            };

            // Title - PAYROLL MANAGEMENT SYSTEM (fully visible)
            Label lblTitle = new Label()
            {
                Text = "PAYROLL MANAGEMENT SYSTEM",
                Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(25, 86, 119),
                Location = new System.Drawing.Point(50, 30),
                Size = new System.Drawing.Size(400, 45),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Welcome Subtitle - Italicized
            Label lblWelcome = new Label()
            {
                Text = "Welcome!",
                Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic),
                ForeColor = System.Drawing.Color.FromArgb(52, 152, 219),
                Location = new System.Drawing.Point(50, 75),
                Size = new System.Drawing.Size(400, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Separator Line
            Panel separator = new Panel()
            {
                BackColor = System.Drawing.Color.FromArgb(200, 200, 200),
                Location = new System.Drawing.Point(50, 115),
                Size = new System.Drawing.Size(400, 1)
            };

            // Username Label
            Label lblUsername = new Label()
            {
                Text = "Username",
                Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(52, 73, 94),
                Location = new System.Drawing.Point(50, 140),
                Size = new System.Drawing.Size(400, 25)
            };

            // Username TextBox
            TextBox txtUsername = new TextBox()
            {
                Name = "txtUsername",
                Font = new System.Drawing.Font("Segoe UI", 11F),
                Location = new System.Drawing.Point(50, 170),
                Size = new System.Drawing.Size(400, 35),
                BackColor = System.Drawing.Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Password Label
            Label lblPassword = new Label()
            {
                Text = "Password",
                Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(52, 73, 94),
                Location = new System.Drawing.Point(50, 225),
                Size = new System.Drawing.Size(400, 25)
            };

            // Password TextBox
            TextBox txtPassword = new TextBox()
            {
                Name = "txtPassword",
                Font = new System.Drawing.Font("Segoe UI", 11F),
                Location = new System.Drawing.Point(50, 255),
                Size = new System.Drawing.Size(400, 35),
                BackColor = System.Drawing.Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = '*'
            };

            // Forgot Password LinkLabel (directly under password field)
            LinkLabel lnkForgotPassword = new LinkLabel()
            {
                Text = "Forgot Password?",
                Font = new System.Drawing.Font("Segoe UI", 9F),
                ForeColor = System.Drawing.Color.FromArgb(25, 86, 119),
                LinkColor = System.Drawing.Color.FromArgb(25, 86, 119),
                ActiveLinkColor = System.Drawing.Color.FromArgb(52, 152, 219),
                Location = new System.Drawing.Point(50, 298),
                Size = new System.Drawing.Size(120, 20),
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Show Password Checkbox (aligned to the right of Forgot Password)
            CheckBox chkShowPassword = new CheckBox()
            {
                Text = "Show Password",
                Font = new System.Drawing.Font("Segoe UI", 9F),
                ForeColor = System.Drawing.Color.FromArgb(100, 100, 100),
                Location = new System.Drawing.Point(330, 295),
                Size = new System.Drawing.Size(120, 25),
                BackColor = System.Drawing.Color.Transparent
            };

            // Login Button
            Button btnLogin = new Button()
            {
                Text = "LOGIN",
                BackColor = System.Drawing.Color.FromArgb(25, 86, 119),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(50, 340),
                Size = new System.Drawing.Size(400, 50),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;

            // Bottom Panel for Show Users (left) and About Button (right)
            Panel bottomPanel = new Panel()
            {
                Location = new System.Drawing.Point(50, 415),
                Size = new System.Drawing.Size(400, 40)
            };

            // Show Users LinkLabel (aligned to the LEFT)
            LinkLabel lnkShowUsers = new LinkLabel()
            {
                Text = "Show Users",
                Font = new System.Drawing.Font("Segoe UI", 10F),
                LinkColor = System.Drawing.Color.FromArgb(46, 204, 113),
                ActiveLinkColor = System.Drawing.Color.FromArgb(39, 174, 96),
                Location = new System.Drawing.Point(0, 10),
                Size = new System.Drawing.Size(100, 25),
                TextAlign = ContentAlignment.MiddleLeft
            };

            // About Button (Rounded corners, aligned to the RIGHT)
            Button btnAbout = new Button()
            {
                Text = "About",
                BackColor = System.Drawing.Color.FromArgb(52, 152, 219),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(320, 5),
                Size = new System.Drawing.Size(80, 30),
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };
            btnAbout.FlatAppearance.BorderSize = 0;

            // Apply rounded corners to About button
            SetButtonRoundedCorners(btnAbout, 15);

            bottomPanel.Controls.AddRange(new Control[] { lnkShowUsers, btnAbout });

            // Add all controls to panel
            panelContainer.Controls.AddRange(new Control[] {
                lblTitle, lblWelcome, separator, lblUsername, txtUsername,
                lblPassword, txtPassword, lnkForgotPassword, chkShowPassword,
                btnLogin, bottomPanel
            });

            this.Controls.Add(panelContainer);

            // Event Handlers
            btnLogin.Click += (sender, e) => {
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text;

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Please enter both username and password.", "Login Required",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                btnLogin.Enabled = false;

                try
                {
                    if (db.AuthenticateUser(username, password))
                    {
                        DataRow user = db.GetUserByUsername(username);
                        int userId = Convert.ToInt32(user["user_id"]);
                        string role = user["role"].ToString();  // Gets "Admin", "HR", or "User"
                        string fullName = user["full_name"].ToString();

                        // Pass role to dashboard
                        frmDashboard dashboard = new frmDashboard(userId, username, role, fullName);
                        dashboard.Show();
                        this.Hide();
                    }
                    else
                    {
                        loginAttempts++;
                        int remaining = 3 - loginAttempts;

                        if (remaining <= 0)
                        {
                            MessageBox.Show("Too many failed attempts. Contact administrator.",
                                          "Account Locked", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            Application.Exit();
                        }
                        else
                        {
                            MessageBox.Show($"Invalid username/password. {remaining} attempts remaining.\n\nClick 'Show Users' to see available accounts.",
                                          "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtPassword.Clear();
                            txtPassword.Focus();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Login Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    btnLogin.Enabled = true;
                }
            };

            lnkForgotPassword.LinkClicked += (sender, e) => {
                frmPasswordRecovery recovery = new frmPasswordRecovery();
                recovery.ShowDialog();
            };

            lnkShowUsers.LinkClicked += (sender, e) => {
                try
                {
                    string query = @"SELECT username, email, full_name, role, status FROM users ORDER BY user_id";
                    DataTable users = db.ExecuteQuery(query);

                    if (users.Rows.Count == 0)
                    {
                        MessageBox.Show("No users found in database.", "No Users", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string userList = "═══════════════════════════════════════\n";
                    userList += "         AVAILABLE USER ACCOUNTS\n";
                    userList += "═══════════════════════════════════════\n\n";

                    foreach (DataRow row in users.Rows)
                    {
                        userList += $"📌 Username: {row["username"]}\n";
                        userList += $"   Name: {row["full_name"]}\n";
                        userList += $"   Email: {row["email"]}\n";
                        userList += $"   Role: {row["role"]}\n";
                        userList += $"   Status: {row["status"]}\n";
                        userList += "────────────────────────────────────────\n";
                    }

                    userList += "\n💡 Default Password: Admin123!";

                    MessageBox.Show(userList, "User Accounts", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading users: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            btnAbout.Click += (sender, e) => {
                frmAbout about = new frmAbout();
                about.ShowDialog();
            };

            chkShowPassword.CheckedChanged += (sender, e) => {
                txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '*';
            };

            txtUsername.KeyPress += (sender, e) => {
                if (e.KeyChar == (char)Keys.Enter)
                    txtPassword.Focus();
            };

            txtPassword.KeyPress += (sender, e) => {
                if (e.KeyChar == (char)Keys.Enter)
                    btnLogin.PerformClick();
            };
        }

        // Helper method to create rounded corners on a button
        private void SetButtonRoundedCorners(Button button, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(button.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(button.Width - radius, button.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, button.Height - radius, radius, radius, 90, 90);
            path.CloseFigure();
            button.Region = new Region(path);
        }

        private void EnsureAdminExists()
        {
            try
            {
                string checkQuery = "SELECT COUNT(*) FROM users WHERE role = 'Admin'";
                int adminCount = Convert.ToInt32(db.ExecuteScalar(checkQuery));

                if (adminCount == 0)
                {
                    string insertQuery = @"INSERT INTO users (username, password_hash, email, full_name, role, status) 
                                          VALUES ('admin', 'temp_placeholder', 'admin@payroll.com', 'System Administrator', 'Admin', 'Active')";
                    db.ExecuteNonQuery(insertQuery);
                }

                // Also ensure rhona.pancho exists
                string checkRhona = "SELECT COUNT(*) FROM users WHERE username = 'rhona.pancho'";
                int rhonaCount = Convert.ToInt32(db.ExecuteScalar(checkRhona));

                if (rhonaCount == 0)
                {
                    string insertRhona = @"INSERT INTO users (username, password_hash, email, full_name, role, status) 
                                          VALUES ('rhona.pancho', 'temp_placeholder', 'rmpancho404@gmail.com', 'Rhona Mae Pancho', 'Admin', 'Active')";
                    db.ExecuteNonQuery(insertRhona);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error ensuring admin: {ex.Message}");
            }
        }
    }
}