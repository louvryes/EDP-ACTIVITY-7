using System;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using MySql.Data.MySqlClient;

namespace PayrollManagementSystem
{
    public partial class frmUserManagement : Form
    {
        private DatabaseHelper db;
        private int currentAdminId;
        private string currentUserRole;
        private string currentAdminUsername;
        private DataTable usersTable;

        // Class-level controls for access across methods
        private TabControl mainTabControl;
        private TabPage tabList;
        private TabPage tabForm;
        private DataGridView dgvUsers;
        private TextBox txtSearch;
        private ComboBox cmbFilterRole;

        // Form controls
        private TextBox txtUserID;
        private TextBox txtUsername;
        private TextBox txtFullName;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;
        private ComboBox cmbRole;
        private ComboBox cmbStatus;
        private Label lblFormTitle;
        private Button btnSave;
        private CheckBox chkShowPassword;

        public frmUserManagement(int adminId, string role)
        {
            InitializeComponent();
            db = DatabaseHelper.GetInstance();
            currentAdminId = adminId;
            currentUserRole = role;

            DataRow adminData = db.GetUserByUsername(GetUsernameById(adminId));
            currentAdminUsername = adminData?["username"]?.ToString() ?? "admin";

            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(1100, 750);
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.Text = "User Management - Admin Panel";

            SetupForm();
            LoadUsers();
        }

        private string GetUsernameById(int userId)
        {
            try
            {
                string query = "SELECT username FROM users WHERE user_id = @userId";
                MySqlParameter[] parameters = { new MySqlParameter("@userId", userId) };
                DataTable dt = db.ExecuteQuery(query, parameters);
                if (dt.Rows.Count > 0)
                    return dt.Rows[0]["username"].ToString();
            }
            catch { }
            return "admin";
        }

        private void SetupForm()
        {
            mainTabControl = new TabControl()
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F)
            };

            tabList = new TabPage("📋 USER LIST");
            tabForm = new TabPage("✏️ USER FORM");

            SetupListTab();
            SetupFormTab();

            mainTabControl.TabPages.Add(tabList);
            mainTabControl.TabPages.Add(tabForm);
            this.Controls.Add(mainTabControl);
        }

        private void SetupListTab()
        {
            Panel mainPanel = new Panel()
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(15),
                BackColor = Color.FromArgb(240, 242, 245)
            };

            // Top Search Panel
            Panel searchPanel = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            Label lblSearch = new Label()
            {
                Text = "🔍 Search:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(15, 16),
                AutoSize = true
            };

            txtSearch = new TextBox()
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(90, 13),
                Width = 200,
                Height = 28
            };

            Label lblFilter = new Label()
            {
                Text = "Filter by Role:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(315, 16),
                AutoSize = true
            };

            cmbFilterRole = new ComboBox()
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(420, 12),
                Width = 120,
                Height = 28,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbFilterRole.Items.AddRange(new object[] { "All", "Admin", "HR", "User" });
            cmbFilterRole.SelectedIndex = 0;

            Button btnSearch = new Button()
            {
                Text = "Search",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(555, 10),
                Size = new Size(75, 30),
                Cursor = Cursors.Hand
            };
            SetButtonRoundedCorners(btnSearch, 8);
            btnSearch.FlatAppearance.BorderSize = 0;

            Button btnRefresh = new Button()
            {
                Text = "Refresh",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(640, 10),
                Size = new Size(75, 30),
                Cursor = Cursors.Hand
            };
            SetButtonRoundedCorners(btnRefresh, 8);
            btnRefresh.FlatAppearance.BorderSize = 0;

            searchPanel.Controls.AddRange(new Control[] { lblSearch, txtSearch, lblFilter, cmbFilterRole, btnSearch, btnRefresh });

            // Action Buttons Panel
            Panel actionPanel = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            Button btnAdd = new Button()
            {
                Text = "➕ ADD NEW USER",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(120, 150, 120),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(15, 8),
                Size = new Size(145, 38),
                Cursor = Cursors.Hand
            };
            SetButtonRoundedCorners(btnAdd, 10);
            btnAdd.FlatAppearance.BorderSize = 2;
            btnAdd.FlatAppearance.BorderColor = Color.FromArgb(120, 150, 120);
            btnAdd.MouseEnter += (s, e) => { btnAdd.BackColor = Color.FromArgb(120, 150, 120); btnAdd.ForeColor = Color.White; };
            btnAdd.MouseLeave += (s, e) => { btnAdd.BackColor = Color.White; btnAdd.ForeColor = Color.FromArgb(120, 150, 120); };

            Button btnEdit = new Button()
            {
                Text = "✏️ EDIT USER",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(52, 152, 219),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(170, 8),
                Size = new Size(135, 38),
                Cursor = Cursors.Hand,
                Enabled = false
            };
            SetButtonRoundedCorners(btnEdit, 10);
            btnEdit.FlatAppearance.BorderSize = 2;
            btnEdit.FlatAppearance.BorderColor = Color.FromArgb(52, 152, 219);
            btnEdit.MouseEnter += (s, e) => { if (btnEdit.Enabled) { btnEdit.BackColor = Color.FromArgb(52, 152, 219); btnEdit.ForeColor = Color.White; } };
            btnEdit.MouseLeave += (s, e) => { if (btnEdit.Enabled) { btnEdit.BackColor = Color.White; btnEdit.ForeColor = Color.FromArgb(52, 152, 219); } };

            Button btnDelete = new Button()
            {
                Text = "🗑️ DELETE USER",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(231, 76, 60),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(315, 8),
                Size = new Size(135, 38),
                Cursor = Cursors.Hand,
                Enabled = false
            };
            SetButtonRoundedCorners(btnDelete, 10);
            btnDelete.FlatAppearance.BorderSize = 2;
            btnDelete.FlatAppearance.BorderColor = Color.FromArgb(231, 76, 60);
            btnDelete.MouseEnter += (s, e) => { if (btnDelete.Enabled) { btnDelete.BackColor = Color.FromArgb(231, 76, 60); btnDelete.ForeColor = Color.White; } };
            btnDelete.MouseLeave += (s, e) => { if (btnDelete.Enabled) { btnDelete.BackColor = Color.White; btnDelete.ForeColor = Color.FromArgb(231, 76, 60); } };

            Button btnDeactivate = new Button()
            {
                Text = "🔄 ACTIVATE/DEACTIVATE",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(241, 196, 15),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(460, 8),
                Size = new Size(165, 38),
                Cursor = Cursors.Hand,
                Enabled = false
            };
            SetButtonRoundedCorners(btnDeactivate, 10);
            btnDeactivate.FlatAppearance.BorderSize = 2;
            btnDeactivate.FlatAppearance.BorderColor = Color.FromArgb(241, 196, 15);
            btnDeactivate.MouseEnter += (s, e) => { if (btnDeactivate.Enabled) { btnDeactivate.BackColor = Color.FromArgb(241, 196, 15); btnDeactivate.ForeColor = Color.White; } };
            btnDeactivate.MouseLeave += (s, e) => { if (btnDeactivate.Enabled) { btnDeactivate.BackColor = Color.White; btnDeactivate.ForeColor = Color.FromArgb(241, 196, 15); } };

            actionPanel.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnDeactivate });

            // DataGridView Panel
            Panel gridPanel = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            dgvUsers = new DataGridView()
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9F),
                AlternatingRowsDefaultCellStyle = { BackColor = Color.FromArgb(248, 248, 248) },
                RowHeadersVisible = false
            };

            gridPanel.Controls.Add(dgvUsers);

            mainPanel.Controls.Add(gridPanel);
            mainPanel.Controls.Add(actionPanel);
            mainPanel.Controls.Add(searchPanel);
            tabList.Controls.Add(mainPanel);

            // Event Handlers
            btnAdd.Click += (s, e) => {
                ClearForm();
                mainTabControl.SelectedTab = tabForm;
            };

            btnEdit.Click += (s, e) => {
                if (dgvUsers.CurrentRow != null)
                {
                    DataRowView row = (DataRowView)dgvUsers.CurrentRow.DataBoundItem;
                    LoadUserToForm(row);
                    mainTabControl.SelectedTab = tabForm;
                }
            };

            btnDelete.Click += (s, e) => {
                if (dgvUsers.CurrentRow != null)
                {
                    DataRowView row = (DataRowView)dgvUsers.CurrentRow.DataBoundItem;
                    int userId = Convert.ToInt32(row["user_id"]);
                    string username = row["username"].ToString();

                    if (userId == currentAdminId)
                    {
                        MessageBox.Show("You cannot delete your own account.", "Action Restricted",
                                      MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    DialogResult result = MessageBox.Show($"Are you sure you want to DELETE user '{username}'?\n\nThis action cannot be undone!",
                                                          "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        if (VerifyAdminPassword())
                        {
                            try
                            {
                                string deleteQuery = "DELETE FROM users WHERE user_id = @userId";
                                MySqlParameter[] parameters = { new MySqlParameter("@userId", userId) };
                                db.ExecuteNonQuery(deleteQuery, parameters);

                                MessageBox.Show($"User '{username}' has been deleted successfully!",
                                              "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadUsers();
                                db.LogActivity(currentAdminId, "Delete User", $"Deleted user: {username} (ID: {userId})");
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Failed to delete user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            };

            btnDeactivate.Click += (s, e) => {
                if (dgvUsers.CurrentRow != null)
                {
                    DataRowView row = (DataRowView)dgvUsers.CurrentRow.DataBoundItem;
                    int userId = Convert.ToInt32(row["user_id"]);
                    string currentStatus = row["status"].ToString();
                    string username = row["username"].ToString();

                    if (userId == currentAdminId)
                    {
                        MessageBox.Show("You cannot change your own account status.", "Action Restricted",
                                      MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    bool newStatus = currentStatus != "Active";
                    string action = newStatus ? "activate" : "deactivate";

                    DialogResult result = MessageBox.Show($"Are you sure you want to {action} user '{username}'?",
                                                          "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        if (VerifyAdminPassword())
                        {
                            if (db.SetUserStatus(userId, newStatus))
                            {
                                MessageBox.Show($"User '{username}' has been {action}d successfully!",
                                              "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadUsers();
                                db.LogActivity(currentAdminId, $"User {action.ToUpper()}", $"User {userId} {action}d");
                            }
                            else
                            {
                                MessageBox.Show("Failed to update user status.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            };

            btnSearch.Click += (s, e) => {
                string search = txtSearch.Text.Trim().ToLower();
                string roleFilter = cmbFilterRole.SelectedIndex == 0 ? "" : cmbFilterRole.Text;

                DataTable filtered = usersTable.Copy();
                if (!string.IsNullOrEmpty(search))
                {
                    DataRow[] rows = filtered.Select($"username LIKE '%{search}%' OR full_name LIKE '%{search}%' OR email LIKE '%{search}%'");
                    filtered = filtered.Clone();
                    foreach (DataRow row in rows)
                        filtered.ImportRow(row);
                }
                if (!string.IsNullOrEmpty(roleFilter))
                {
                    DataRow[] rows = filtered.Select($"role = '{roleFilter}'");
                    filtered = filtered.Clone();
                    foreach (DataRow row in rows)
                        filtered.ImportRow(row);
                }
                dgvUsers.DataSource = filtered;
            };

            btnRefresh.Click += (s, e) => {
                txtSearch.Clear();
                cmbFilterRole.SelectedIndex = 0;
                LoadUsers();
            };

            dgvUsers.SelectionChanged += (s, e) => {
                btnEdit.Enabled = dgvUsers.CurrentRow != null;
                btnDelete.Enabled = dgvUsers.CurrentRow != null;
                btnDeactivate.Enabled = dgvUsers.CurrentRow != null;
            };
        }

        private void SetupFormTab()
        {
            Panel mainPanel = new Panel()
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                BackColor = Color.FromArgb(240, 242, 245),
                AutoScroll = true
            };

            // Form Container
            Panel formContainer = new Panel()
            {
                BackColor = Color.White,
                Size = new Size(600, 500),
                Location = new Point(20, 20),
                Padding = new Padding(30)
            };

            int currentY = 15;

            // Title
            lblFormTitle = new Label()
            {
                Text = "ADD NEW USER",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 86, 119),
                Location = new Point(25, currentY),
                Size = new Size(520, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };
            formContainer.Controls.Add(lblFormTitle);
            currentY += 40;

            // Separator
            Panel separator = new Panel()
            {
                BackColor = Color.FromArgb(200, 200, 200),
                Location = new Point(25, currentY),
                Size = new Size(520, 1)
            };
            formContainer.Controls.Add(separator);
            currentY += 25;

            // Hidden User ID field
            txtUserID = new TextBox() { Visible = false };
            formContainer.Controls.Add(txtUserID);

            // Username Row - Label beside TextBox
            Label lblUsername = new Label()
            {
                Text = "USERNAME:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(25, currentY),
                Size = new Size(100, 28),
                TextAlign = ContentAlignment.MiddleLeft
            };
            formContainer.Controls.Add(lblUsername);

            txtUsername = new TextBox()
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(130, currentY),
                Size = new Size(420, 30),
                BorderStyle = BorderStyle.FixedSingle
            };
            formContainer.Controls.Add(txtUsername);
            currentY += 42;

            // Full Name Row
            Label lblFullName = new Label()
            {
                Text = "FULL NAME:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(25, currentY),
                Size = new Size(100, 28),
                TextAlign = ContentAlignment.MiddleLeft
            };
            formContainer.Controls.Add(lblFullName);

            txtFullName = new TextBox()
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(130, currentY),
                Size = new Size(420, 30),
                BorderStyle = BorderStyle.FixedSingle
            };
            formContainer.Controls.Add(txtFullName);
            currentY += 42;

            // Email Row
            Label lblEmail = new Label()
            {
                Text = "EMAIL:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(25, currentY),
                Size = new Size(100, 28),
                TextAlign = ContentAlignment.MiddleLeft
            };
            formContainer.Controls.Add(lblEmail);

            txtEmail = new TextBox()
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(130, currentY),
                Size = new Size(420, 30),
                BorderStyle = BorderStyle.FixedSingle
            };
            formContainer.Controls.Add(txtEmail);
            currentY += 42;

            // Password Row
            Label lblPassword = new Label()
            {
                Text = "PASSWORD:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(25, currentY),
                Size = new Size(100, 28),
                TextAlign = ContentAlignment.MiddleLeft
            };
            formContainer.Controls.Add(lblPassword);

            txtPassword = new TextBox()
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(130, currentY),
                Size = new Size(420, 30),
                BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = '*'
            };
            formContainer.Controls.Add(txtPassword);
            currentY += 42;

            // Confirm Password Row
            Label lblConfirm = new Label()
            {
                Text = "CONFIRM PASSWORD:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(25, currentY),
                Size = new Size(100, 28),
                TextAlign = ContentAlignment.MiddleLeft
            };
            formContainer.Controls.Add(lblConfirm);

            txtConfirmPassword = new TextBox()
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(130, currentY),
                Size = new Size(420, 30),
                BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = '*'
            };
            formContainer.Controls.Add(txtConfirmPassword);
            currentY += 38;

            // Show Password Checkbox (indented under password fields)
            chkShowPassword = new CheckBox()
            {
                Text = "Show Password",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(130, currentY),
                Size = new Size(120, 22)
            };
            formContainer.Controls.Add(chkShowPassword);
            currentY += 32;

            // Role Row
            Label lblRole = new Label()
            {
                Text = "ROLE:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(25, currentY),
                Size = new Size(100, 28),
                TextAlign = ContentAlignment.MiddleLeft
            };
            formContainer.Controls.Add(lblRole);

            cmbRole = new ComboBox()
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(130, currentY),
                Size = new Size(200, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbRole.Items.AddRange(new object[] { "Admin", "HR", "User" });
            cmbRole.SelectedIndex = 2;
            formContainer.Controls.Add(cmbRole);
            currentY += 42;

            // Status Row
            Label lblStatus = new Label()
            {
                Text = "STATUS:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(25, currentY),
                Size = new Size(100, 28),
                TextAlign = ContentAlignment.MiddleLeft
            };
            formContainer.Controls.Add(lblStatus);

            cmbStatus = new ComboBox()
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(130, currentY),
                Size = new Size(200, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbStatus.Items.AddRange(new object[] { "Active", "Inactive" });
            cmbStatus.SelectedIndex = 0;
            formContainer.Controls.Add(cmbStatus);
            currentY += 50;

            // Action Buttons
            btnSave = new Button()
            {
                Text = "CREATE",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(130, currentY),
                Size = new Size(120, 40),
                Cursor = Cursors.Hand
            };
            SetButtonRoundedCorners(btnSave, 10);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.MouseEnter += (s, e) => { btnSave.BackColor = Color.FromArgb(39, 174, 96); };
            btnSave.MouseLeave += (s, e) => { btnSave.BackColor = Color.FromArgb(46, 204, 113); };

            Button btnClear = new Button()
            {
                Text = "CLEAR",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(231, 76, 60),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(260, currentY),
                Size = new Size(100, 40),
                Cursor = Cursors.Hand
            };
            SetButtonRoundedCorners(btnClear, 10);
            btnClear.FlatAppearance.BorderSize = 2;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(231, 76, 60);
            btnClear.MouseEnter += (s, e) => { btnClear.BackColor = Color.FromArgb(231, 76, 60); btnClear.ForeColor = Color.White; };
            btnClear.MouseLeave += (s, e) => { btnClear.BackColor = Color.White; btnClear.ForeColor = Color.FromArgb(231, 76, 60); };

            Button btnBack = new Button()
            {
                Text = "BACK",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(52, 73, 94),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(370, currentY),
                Size = new Size(100, 40),
                Cursor = Cursors.Hand
            };
            SetButtonRoundedCorners(btnBack, 10);
            btnBack.FlatAppearance.BorderSize = 2;
            btnBack.FlatAppearance.BorderColor = Color.FromArgb(52, 73, 94);
            btnBack.MouseEnter += (s, e) => { btnBack.BackColor = Color.FromArgb(52, 73, 94); btnBack.ForeColor = Color.White; };
            btnBack.MouseLeave += (s, e) => { btnBack.BackColor = Color.White; btnBack.ForeColor = Color.FromArgb(52, 73, 94); };
            btnBack.Click += (s, e) => {
                ClearForm();
                mainTabControl.SelectedTab = tabList;
            };

            formContainer.Controls.AddRange(new Control[] { btnSave, btnClear, btnBack });

            mainPanel.Controls.Add(formContainer);
            tabForm.Controls.Add(mainPanel);

            // Event Handlers
            chkShowPassword.CheckedChanged += (s, e) => {
                txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '*';
                txtConfirmPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '*';
            };

            btnSave.Click += (s, e) => {
                int userId = string.IsNullOrEmpty(txtUserID.Text) ? 0 : Convert.ToInt32(txtUserID.Text);

                if (userId == 0)
                {
                    if (string.IsNullOrEmpty(txtUsername.Text))
                    {
                        MessageBox.Show("Please enter a username.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (string.IsNullOrEmpty(txtPassword.Text))
                    {
                        MessageBox.Show("Please enter a password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (txtPassword.Text.Length < 6)
                    {
                        MessageBox.Show("Password must be at least 6 characters.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (txtPassword.Text != txtConfirmPassword.Text)
                    {
                        MessageBox.Show("Passwords do not match.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (string.IsNullOrEmpty(txtFullName.Text))
                    {
                        MessageBox.Show("Please enter full name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (string.IsNullOrEmpty(txtEmail.Text))
                    {
                        MessageBox.Show("Please enter email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (VerifyAdminPassword())
                    {
                        if (db.CreateUser(txtUsername.Text, txtPassword.Text, txtEmail.Text, txtFullName.Text, cmbRole.Text))
                        {
                            MessageBox.Show("User account created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadUsers();
                            ClearForm();
                            db.LogActivity(currentAdminId, "Create User", $"Created user: {txtUsername.Text}");
                            mainTabControl.SelectedTab = tabList;
                        }
                        else
                        {
                            MessageBox.Show("Failed to create user. Username or email may already exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    string status = cmbStatus.SelectedItem.ToString();

                    if (VerifyAdminPassword())
                    {
                        if (db.UpdateUser(userId, txtEmail.Text, txtFullName.Text, cmbRole.Text, status))
                        {
                            if (!string.IsNullOrEmpty(txtPassword.Text) && txtPassword.Text.Length >= 6)
                            {
                                if (txtPassword.Text == txtConfirmPassword.Text)
                                {
                                    db.ChangePassword(userId, txtPassword.Text);
                                }
                            }
                            MessageBox.Show("User account updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadUsers();
                            ClearForm();
                            db.LogActivity(currentAdminId, "Update User", $"Updated user ID: {userId}");
                            mainTabControl.SelectedTab = tabList;
                        }
                        else
                        {
                            MessageBox.Show("Failed to update user.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            };

            btnClear.Click += (s, e) => {
                ClearForm();
            };
        }

        private bool VerifyAdminPassword()
        {
            Form passwordForm = new Form()
            {
                Text = "Admin Password Verification",
                Size = new Size(380, 230),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            };

            int currentY = 18;

            Label lblMessage = new Label()
            {
                Text = "Please enter your password to confirm this action.",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(15, currentY),
                Size = new Size(340, 22),
                TextAlign = ContentAlignment.MiddleLeft
            };
            passwordForm.Controls.Add(lblMessage);
            currentY += 28;

            Label lblAdmin = new Label()
            {
                Text = $"Admin: {currentAdminUsername}",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 86, 119),
                Location = new Point(15, currentY),
                Size = new Size(340, 20),
                TextAlign = ContentAlignment.MiddleLeft
            };
            passwordForm.Controls.Add(lblAdmin);
            currentY += 30;

            Label lblPassword = new Label()
            {
                Text = "Password:",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(15, currentY),
                Size = new Size(70, 25)
            };
            passwordForm.Controls.Add(lblPassword);

            TextBox txtAdminPassword = new TextBox()
            {
                Font = new Font("Segoe UI", 10F),
                Location = new Point(90, currentY),
                Size = new Size(250, 28),
                PasswordChar = '*'
            };
            passwordForm.Controls.Add(txtAdminPassword);
            currentY += 38;

            // Show Password Checkbox - BELOW the password textbox
            CheckBox chkShow = new CheckBox()
            {
                Text = "Show Password",
                Font = new Font("Segoe UI", 8F),
                Location = new Point(90, currentY),
                Size = new Size(140, 22)
            };
            chkShow.CheckedChanged += (s, e) => {
                txtAdminPassword.PasswordChar = chkShow.Checked ? '\0' : '*';
            };
            passwordForm.Controls.Add(chkShow);
            currentY += 35;

            // Buttons
            Button btnConfirm = new Button()
            {
                Text = "CONFIRM PASSWORD",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(15, currentY),
                Size = new Size(105, 35),
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.OK
            };
            SetButtonRoundedCorners(btnConfirm, 8);
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.MouseEnter += (s, e) => { btnConfirm.BackColor = Color.FromArgb(39, 174, 96); };
            btnConfirm.MouseLeave += (s, e) => { btnConfirm.BackColor = Color.FromArgb(46, 204, 113); };

            Button btnCancel = new Button()
            {
                Text = "CANCEL",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(231, 76, 60),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(130, currentY),
                Size = new Size(105, 35),
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.Cancel
            };
            SetButtonRoundedCorners(btnCancel, 8);
            btnCancel.FlatAppearance.BorderSize = 2;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(231, 76, 60);
            btnCancel.MouseEnter += (s, e) => { btnCancel.BackColor = Color.FromArgb(231, 76, 60); btnCancel.ForeColor = Color.White; };
            btnCancel.MouseLeave += (s, e) => { btnCancel.BackColor = Color.White; btnCancel.ForeColor = Color.FromArgb(231, 76, 60); };

            Button btnBack = new Button()
            {
                Text = "BACK",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(52, 73, 94),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(245, currentY),
                Size = new Size(105, 35),
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.Cancel
            };
            SetButtonRoundedCorners(btnBack, 8);
            btnBack.FlatAppearance.BorderSize = 2;
            btnBack.FlatAppearance.BorderColor = Color.FromArgb(52, 73, 94);
            btnBack.MouseEnter += (s, e) => { btnBack.BackColor = Color.FromArgb(52, 73, 94); btnBack.ForeColor = Color.White; };
            btnBack.MouseLeave += (s, e) => { btnBack.BackColor = Color.White; btnBack.ForeColor = Color.FromArgb(52, 73, 94); };

            passwordForm.Controls.AddRange(new Control[] { btnConfirm, btnCancel, btnBack });

            bool verified = false;
            while (!verified)
            {
                DialogResult result = passwordForm.ShowDialog();
                if (result == DialogResult.OK)
                {
                    string enteredPassword = txtAdminPassword.Text;
                    if (db.AuthenticateUser(currentAdminUsername, enteredPassword))
                    {
                        verified = true;
                    }
                    else
                    {
                        MessageBox.Show("Incorrect password. Please try again.", "Verification Failed",
                                      MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtAdminPassword.Clear();
                    }
                }
                else
                {
                    return false;
                }
            }

            return true;
        }

        private void LoadUsers()
        {
            try
            {
                usersTable = db.GetAllUsers();
                dgvUsers.DataSource = usersTable;

                if (dgvUsers.Columns.Contains("password_hash"))
                    dgvUsers.Columns["password_hash"].Visible = false;
                if (dgvUsers.Columns.Contains("reset_token"))
                    dgvUsers.Columns["reset_token"].Visible = false;
                if (dgvUsers.Columns.Contains("reset_token_expiry"))
                    dgvUsers.Columns["reset_token_expiry"].Visible = false;
                if (dgvUsers.Columns.Contains("failed_attempts"))
                    dgvUsers.Columns["failed_attempts"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading users: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadUserToForm(DataRowView row)
        {
            txtUserID.Text = row["user_id"].ToString();
            txtUsername.Text = row["username"].ToString();
            txtFullName.Text = row["full_name"].ToString();
            txtEmail.Text = row["email"].ToString();
            cmbRole.Text = row["role"].ToString();
            cmbStatus.Text = row["status"].ToString();
            txtPassword.Clear();
            txtConfirmPassword.Clear();

            lblFormTitle.Text = "EDIT USER";
            btnSave.Text = "UPDATE";

            txtUsername.ReadOnly = true;
            txtUsername.BackColor = Color.FromArgb(240, 242, 245);
        }

        private void ClearForm()
        {
            txtUserID.Clear();
            txtUsername.Clear();
            txtUsername.ReadOnly = false;
            txtUsername.BackColor = Color.White;
            txtFullName.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            cmbRole.SelectedIndex = 2;
            cmbStatus.SelectedIndex = 0;

            lblFormTitle.Text = "ADD NEW USER";
            btnSave.Text = "CREATE";
        }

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
    }
}