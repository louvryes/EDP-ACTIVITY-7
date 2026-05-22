using System;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using MySql.Data.MySqlClient;

namespace PayrollManagementSystem
{
    public partial class frmLeaveManagement : Form
    {
        private DatabaseHelper db;
        private int currentUserId;
        private string currentUserRole;
        private DataTable leaveRequestsTable;
        private DataGridView dgvLeaveRequests;

        public frmLeaveManagement(int userId, string role)
        {
            InitializeComponent();
            db = DatabaseHelper.GetInstance();
            currentUserId = userId;
            currentUserRole = role;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(1200, 700);
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.Text = "Leave Management - Admin Panel";
            SetupForm();
            LoadLeaveRequests();
        }

        private void SetupForm()
        {
            // Top Header - Dark Blue
            Panel headerPanel = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(25, 86, 119)
            };

            Label lblTitle = new Label()
            {
                Text = "LEAVE MANAGEMENT",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 18),
                AutoSize = true
            };
            headerPanel.Controls.Add(lblTitle);

            // Control Panel
            Panel controlPanel = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.White,
                Padding = new Padding(15)
            };

            Label lblFilter = new Label()
            {
                Text = "Filter by Status:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(15, 18),
                AutoSize = true
            };

            ComboBox cmbStatusFilter = new ComboBox()
            {
                Name = "cmbStatusFilter",
                Font = new Font("Segoe UI", 10F),
                Location = new Point(140, 15),
                Width = 150,
                Height = 30,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.White,
                FlatStyle = FlatStyle.Standard
            };
            cmbStatusFilter.Items.AddRange(new object[] { "All", "Pending", "Approved", "Rejected", "Cancelled" });
            cmbStatusFilter.SelectedIndex = 0;

            Label lblSearch = new Label()
            {
                Text = "Search Employee:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(320, 18),
                AutoSize = true
            };

            TextBox txtSearch = new TextBox()
            {
                Name = "txtSearch",
                Font = new Font("Segoe UI", 10F),
                Location = new Point(440, 15),
                Width = 180,
                Height = 30
            };

            Button btnSearch = new Button()
            {
                Text = "Search",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(635, 12),
                Size = new Size(80, 32),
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
                Location = new Point(725, 12),
                Size = new Size(80, 32),
                Cursor = Cursors.Hand
            };
            SetButtonRoundedCorners(btnRefresh, 8);
            btnRefresh.FlatAppearance.BorderSize = 0;

            controlPanel.Controls.AddRange(new Control[] { lblFilter, cmbStatusFilter, lblSearch, txtSearch, btnSearch, btnRefresh });

            // Action Buttons Panel
            Panel actionPanel = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.White,
                Padding = new Padding(15),
                Margin = new Padding(0, 5, 0, 0)
            };

            Button btnApprove = new Button()
            {
                Text = "✓ APPROVE SELECTED",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(46, 204, 113),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(15, 8),
                Size = new Size(160, 38),
                Cursor = Cursors.Hand
            };
            SetButtonRoundedCorners(btnApprove, 10);
            btnApprove.FlatAppearance.BorderSize = 2;
            btnApprove.FlatAppearance.BorderColor = Color.FromArgb(46, 204, 113);
            btnApprove.MouseEnter += (s, e) => { btnApprove.BackColor = Color.FromArgb(46, 204, 113); btnApprove.ForeColor = Color.White; };
            btnApprove.MouseLeave += (s, e) => { btnApprove.BackColor = Color.White; btnApprove.ForeColor = Color.FromArgb(46, 204, 113); };

            Button btnReject = new Button()
            {
                Text = "✗ REJECT SELECTED",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(231, 76, 60),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(185, 8),
                Size = new Size(150, 38),
                Cursor = Cursors.Hand
            };
            SetButtonRoundedCorners(btnReject, 10);
            btnReject.FlatAppearance.BorderSize = 2;
            btnReject.FlatAppearance.BorderColor = Color.FromArgb(231, 76, 60);
            btnReject.MouseEnter += (s, e) => { btnReject.BackColor = Color.FromArgb(231, 76, 60); btnReject.ForeColor = Color.White; };
            btnReject.MouseLeave += (s, e) => { btnReject.BackColor = Color.White; btnReject.ForeColor = Color.FromArgb(231, 76, 60); };

            Button btnViewDetails = new Button()
            {
                Text = "📋 VIEW DETAILS",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(52, 152, 219),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(345, 8),
                Size = new Size(140, 38),
                Cursor = Cursors.Hand
            };
            SetButtonRoundedCorners(btnViewDetails, 10);
            btnViewDetails.FlatAppearance.BorderSize = 2;
            btnViewDetails.FlatAppearance.BorderColor = Color.FromArgb(52, 152, 219);
            btnViewDetails.MouseEnter += (s, e) => { btnViewDetails.BackColor = Color.FromArgb(52, 152, 219); btnViewDetails.ForeColor = Color.White; };
            btnViewDetails.MouseLeave += (s, e) => { btnViewDetails.BackColor = Color.White; btnViewDetails.ForeColor = Color.FromArgb(52, 152, 219); };

            Button btnBack = new Button()
            {
                Text = "BACK",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(52, 73, 94),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(495, 8),
                Size = new Size(100, 38),
                Cursor = Cursors.Hand
            };
            SetButtonRoundedCorners(btnBack, 10);
            btnBack.FlatAppearance.BorderSize = 2;
            btnBack.FlatAppearance.BorderColor = Color.FromArgb(52, 73, 94);
            btnBack.Click += (s, e) => this.Close();

            actionPanel.Controls.AddRange(new Control[] { btnApprove, btnReject, btnViewDetails, btnBack });

            // DataGridView Panel
            Panel gridPanel = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            dgvLeaveRequests = new DataGridView()
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9F),
                AlternatingRowsDefaultCellStyle = { BackColor = Color.FromArgb(248, 248, 248) },
                RowHeadersVisible = false
            };

            gridPanel.Controls.Add(dgvLeaveRequests);

            // Status Panel
            Panel statusPanel = new Panel()
            {
                Dock = DockStyle.Bottom,
                Height = 35,
                BackColor = Color.FromArgb(52, 73, 94)
            };

            Label lblStatus = new Label()
            {
                Name = "lblStatus",
                Text = "Ready - Select a leave request to approve or reject",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.White
            };

            Label lblRecordCount = new Label()
            {
                Name = "lblRecordCount",
                Text = "",
                Dock = DockStyle.Right,
                Width = 150,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 10, 0),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(200, 200, 200)
            };

            statusPanel.Controls.Add(lblRecordCount);
            statusPanel.Controls.Add(lblStatus);

            // Add all to form
            this.Controls.Add(statusPanel);
            this.Controls.Add(gridPanel);
            this.Controls.Add(actionPanel);
            this.Controls.Add(controlPanel);
            this.Controls.Add(headerPanel);

            // Event Handlers
            btnSearch.Click += (s, e) => {
                string search = txtSearch.Text.Trim();
                string statusFilter = cmbStatusFilter.SelectedIndex == 0 ? "" : cmbStatusFilter.Text;
                LoadLeaveRequests(search, statusFilter);
            };

            btnRefresh.Click += (s, e) => {
                txtSearch.Clear();
                cmbStatusFilter.SelectedIndex = 0;
                LoadLeaveRequests();
            };

            btnApprove.Click += (s, e) => {
                if (dgvLeaveRequests.CurrentRow != null)
                {
                    DataRowView row = (DataRowView)dgvLeaveRequests.CurrentRow.DataBoundItem;
                    int leaveRequestId = Convert.ToInt32(row["leave_request_id"]);
                    string employeeName = row["employee_name"].ToString();
                    int totalDays = Convert.ToInt32(row["total_days"]);

                    DialogResult result = MessageBox.Show($"Approve leave request for {employeeName} ({totalDays} day(s))?\n\nThis will deduct from their leave credits.",
                        "Confirm Approval", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        if (db.UpdateLeaveRequestStatus(leaveRequestId, "Approved", currentUserId))
                        {
                            MessageBox.Show($"Leave request for {employeeName} has been approved!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadLeaveRequests();
                            db.LogActivity(currentUserId, "Approve Leave", $"Approved leave request ID: {leaveRequestId}");
                        }
                        else
                        {
                            MessageBox.Show("Failed to approve leave request.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please select a leave request to approve.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            btnReject.Click += (s, e) => {
                if (dgvLeaveRequests.CurrentRow != null)
                {
                    DataRowView row = (DataRowView)dgvLeaveRequests.CurrentRow.DataBoundItem;
                    int leaveRequestId = Convert.ToInt32(row["leave_request_id"]);
                    string employeeName = row["employee_name"].ToString();

                    DialogResult result = MessageBox.Show($"Reject leave request for {employeeName}?", "Confirm Rejection",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        if (db.UpdateLeaveRequestStatus(leaveRequestId, "Rejected", currentUserId))
                        {
                            MessageBox.Show($"Leave request for {employeeName} has been rejected.", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadLeaveRequests();
                            db.LogActivity(currentUserId, "Reject Leave", $"Rejected leave request ID: {leaveRequestId}");
                        }
                        else
                        {
                            MessageBox.Show("Failed to reject leave request.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please select a leave request to reject.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            btnViewDetails.Click += (s, e) => {
                if (dgvLeaveRequests.CurrentRow != null)
                {
                    DataRowView row = (DataRowView)dgvLeaveRequests.CurrentRow.DataBoundItem;
                    ShowLeaveDetails(row);
                }
                else
                {
                    MessageBox.Show("Please select a leave request to view details.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
        }

        private void LoadLeaveRequests(string search = "", string statusFilter = "")
        {
            try
            {
                string query = @"SELECT lr.leave_request_id, e.employee_code, 
                                        CONCAT(e.first_name, ' ', e.last_name) AS employee_name,
                                        d.dept_name AS department,
                                        lt.leave_name AS leave_type,
                                        DATE_FORMAT(lr.start_date, '%b %d, %Y') AS start_date,
                                        DATE_FORMAT(lr.end_date, '%b %d, %Y') AS end_date,
                                        lr.total_days,
                                        LEFT(lr.reason, 50) AS reason_preview,
                                        lr.status,
                                        DATE_FORMAT(lr.created_at, '%b %d, %Y') AS date_filed
                                 FROM leave_requests lr
                                 JOIN employees e ON lr.employee_id = e.employee_id
                                 JOIN departments d ON e.department_id = d.department_id
                                 JOIN leave_types lt ON lr.leave_type_id = lt.leave_type_id";

                string whereClause = "";
                if (!string.IsNullOrEmpty(search))
                {
                    whereClause = $" WHERE (e.employee_code LIKE '%{search}%' OR e.first_name LIKE '%{search}%' OR e.last_name LIKE '%{search}%')";
                }
                if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "All")
                {
                    whereClause += string.IsNullOrEmpty(whereClause) ? $" WHERE lr.status = '{statusFilter}'" : $" AND lr.status = '{statusFilter}'";
                }

                query += whereClause + " ORDER BY CASE WHEN lr.status = 'Pending' THEN 0 ELSE 1 END, lr.created_at DESC";

                leaveRequestsTable = db.ExecuteQuery(query);
                dgvLeaveRequests.DataSource = leaveRequestsTable;

                // Hide ID column
                if (dgvLeaveRequests.Columns.Contains("leave_request_id"))
                    dgvLeaveRequests.Columns["leave_request_id"].Visible = false;

                // Set column headers
                if (dgvLeaveRequests.Columns.Contains("employee_code"))
                    dgvLeaveRequests.Columns["employee_code"].HeaderText = "Employee Code";
                if (dgvLeaveRequests.Columns.Contains("employee_name"))
                    dgvLeaveRequests.Columns["employee_name"].HeaderText = "Employee Name";
                if (dgvLeaveRequests.Columns.Contains("department"))
                    dgvLeaveRequests.Columns["department"].HeaderText = "Department";
                if (dgvLeaveRequests.Columns.Contains("leave_type"))
                    dgvLeaveRequests.Columns["leave_type"].HeaderText = "Leave Type";
                if (dgvLeaveRequests.Columns.Contains("total_days"))
                    dgvLeaveRequests.Columns["total_days"].HeaderText = "Days";
                if (dgvLeaveRequests.Columns.Contains("status"))
                    dgvLeaveRequests.Columns["status"].HeaderText = "Status";

                // Color code status rows
                foreach (DataGridViewRow row in dgvLeaveRequests.Rows)
                {
                    if (row.Cells["status"].Value != null)
                    {
                        string status = row.Cells["status"].Value.ToString();
                        if (status == "Pending")
                            row.DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 200);
                        else if (status == "Approved")
                            row.DefaultCellStyle.BackColor = Color.FromArgb(200, 255, 200);
                        else if (status == "Rejected")
                            row.DefaultCellStyle.BackColor = Color.FromArgb(255, 200, 200);
                    }
                }

                Label lblRecordCount = (Label)this.Controls.Find("lblRecordCount", true)[0];
                lblRecordCount.Text = $"📋 Records: {leaveRequestsTable.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading leave requests: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowLeaveDetails(DataRowView row)
        {
            Form detailsForm = new Form()
            {
                Text = "Leave Request Details",
                Size = new Size(500, 450),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                BackColor = Color.White
            };

            Panel mainPanel = new Panel() { Dock = DockStyle.Fill, Padding = new Padding(20) };

            int y = 20;
            int lineHeight = 35;

            AddDetailLabel(mainPanel, "Employee:", row["employee_name"].ToString(), ref y, lineHeight);
            AddDetailLabel(mainPanel, "Department:", row["department"].ToString(), ref y, lineHeight);
            AddDetailLabel(mainPanel, "Leave Type:", row["leave_type"].ToString(), ref y, lineHeight);
            AddDetailLabel(mainPanel, "Start Date:", row["start_date"].ToString(), ref y, lineHeight);
            AddDetailLabel(mainPanel, "End Date:", row["end_date"].ToString(), ref y, lineHeight);
            AddDetailLabel(mainPanel, "Total Days:", row["total_days"].ToString(), ref y, lineHeight);
            AddDetailLabel(mainPanel, "Status:", row["status"].ToString(), ref y, lineHeight);
            AddDetailLabel(mainPanel, "Date Filed:", row["date_filed"].ToString(), ref y, lineHeight);

            // Reason (multiline)
            Label lblReasonTitle = new Label()
            {
                Text = "Reason:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(15, y),
                Size = new Size(80, 25)
            };
            mainPanel.Controls.Add(lblReasonTitle);

            TextBox txtReason = new TextBox()
            {
                Text = row["reason_preview"].ToString(),
                Font = new Font("Segoe UI", 10F),
                Location = new Point(15, y + 30),
                Size = new Size(430, 80),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical
            };
            mainPanel.Controls.Add(txtReason);

            Button btnClose = new Button()
            {
                Text = "CLOSE",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(185, y + 130),
                Size = new Size(100, 35),
                Cursor = Cursors.Hand
            };
            SetButtonRoundedCorners(btnClose, 8);
            btnClose.Click += (s, e) => detailsForm.Close();

            mainPanel.Controls.Add(btnClose);

            detailsForm.Controls.Add(mainPanel);
            detailsForm.ShowDialog();
        }

        private void AddDetailLabel(Panel panel, string label, string value, ref int y, int lineHeight)
        {
            Label lblLabel = new Label()
            {
                Text = label,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(15, y),
                Size = new Size(100, 25)
            };
            panel.Controls.Add(lblLabel);

            Label lblValue = new Label()
            {
                Text = value,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(80, 80, 80),
                Location = new Point(120, y),
                Size = new Size(330, 25)
            };
            panel.Controls.Add(lblValue);

            y += lineHeight;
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