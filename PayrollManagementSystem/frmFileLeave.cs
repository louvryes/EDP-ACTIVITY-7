using System;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using MySql.Data.MySqlClient;

namespace PayrollManagementSystem
{
    public partial class frmFileLeave : Form
    {
        private DatabaseHelper db;
        private int currentUserId;
        private int employeeId;
        private string employeeName;

        public frmFileLeave(int userId, string username, string role)
        {
            InitializeComponent();
            db = DatabaseHelper.GetInstance();
            currentUserId = userId;

            // Get employee ID for this user
            employeeId = db.GetEmployeeIdFromUser(userId);

            // Get employee name
            DataTable empDt = db.ExecuteQuery($"SELECT CONCAT(first_name, ' ', last_name) AS name FROM employees WHERE employee_id = {employeeId}");
            if (empDt.Rows.Count > 0)
                employeeName = empDt.Rows[0]["name"].ToString();

            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(550, 600);
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.Text = "File Leave Request";
            SetupForm();
            LoadLeaveCredits();
            LoadLeaveHistory();
        }

        private void SetupForm()
        {
            // Header
            Panel headerPanel = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(25, 86, 119)
            };

            Label lblTitle = new Label()
            {
                Text = "FILE LEAVE REQUEST",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 20),
                AutoSize = true
            };
            headerPanel.Controls.Add(lblTitle);

            // Main Panel with scroll
            Panel mainPanel = new Panel()
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                AutoScroll = true,
                BackColor = Color.FromArgb(240, 242, 245)
            };

            // Employee Info Card
            Panel infoCard = new Panel()
            {
                BackColor = Color.White,
                Size = new Size(480, 80),
                Location = new Point(10, 10),
                Padding = new Padding(15)
            };
            SetPanelRoundedCorners(infoCard, 10);

            Label lblEmpName = new Label()
            {
                Text = $"Employee: {employeeName}",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 86, 119),
                Location = new Point(15, 15),
                AutoSize = true
            };

            Label lblEmpId = new Label()
            {
                Text = $"Employee ID: {employeeId}",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(15, 45),
                AutoSize = true
            };

            infoCard.Controls.AddRange(new Control[] { lblEmpName, lblEmpId });

            // Leave Type
            Label lblLeaveType = new Label()
            {
                Text = "Leave Type:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(15, 110),
                AutoSize = true
            };

            ComboBox cmbLeaveType = new ComboBox()
            {
                Name = "cmbLeaveType",
                Font = new Font("Segoe UI", 10F),
                Location = new Point(130, 107),
                Width = 200,
                Height = 30,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            LoadLeaveTypes(cmbLeaveType);

            // Start Date
            Label lblStartDate = new Label()
            {
                Text = "Start Date:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(15, 155),
                AutoSize = true
            };

            DateTimePicker dtpStartDate = new DateTimePicker()
            {
                Name = "dtpStartDate",
                Font = new Font("Segoe UI", 10F),
                Location = new Point(130, 152),
                Width = 150,
                Format = DateTimePickerFormat.Short,
                MinDate = DateTime.Today
            };

            // End Date
            Label lblEndDate = new Label()
            {
                Text = "End Date:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(15, 195),
                AutoSize = true
            };

            DateTimePicker dtpEndDate = new DateTimePicker()
            {
                Name = "dtpEndDate",
                Font = new Font("Segoe UI", 10F),
                Location = new Point(130, 192),
                Width = 150,
                Format = DateTimePickerFormat.Short,
                MinDate = DateTime.Today
            };

            // Total Days (calculated)
            Label lblTotalDays = new Label()
            {
                Text = "Total Days:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(15, 235),
                AutoSize = true
            };

            Label lblTotalDaysValue = new Label()
            {
                Name = "lblTotalDaysValue",
                Text = "0",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(46, 204, 113),
                Location = new Point(130, 232),
                AutoSize = true
            };

            // Calculate days when dates change
            dtpStartDate.ValueChanged += (s, e) => {
                int days = (dtpEndDate.Value - dtpStartDate.Value).Days + 1;
                lblTotalDaysValue.Text = days > 0 ? days.ToString() : "0";
            };
            dtpEndDate.ValueChanged += (s, e) => {
                int days = (dtpEndDate.Value - dtpStartDate.Value).Days + 1;
                lblTotalDaysValue.Text = days > 0 ? days.ToString() : "0";
            };

            // Reason
            Label lblReason = new Label()
            {
                Text = "Reason:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94),
                Location = new Point(15, 275),
                AutoSize = true
            };

            TextBox txtReason = new TextBox()
            {
                Name = "txtReason",
                Font = new Font("Segoe UI", 10F),
                Location = new Point(15, 300),
                Width = 460,
                Height = 80,
                Multiline = true
            };

            // Submit Button
            Button btnSubmit = new Button()
            {
                Text = "SUBMIT LEAVE REQUEST",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(100, 400),
                Size = new Size(200, 45),
                Cursor = Cursors.Hand
            };
            SetButtonRoundedCorners(btnSubmit, 10);
            btnSubmit.FlatAppearance.BorderSize = 0;

            // Cancel Button
            Button btnCancel = new Button()
            {
                Text = "CANCEL",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(231, 76, 60),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(310, 400),
                Size = new Size(120, 45),
                Cursor = Cursors.Hand
            };
            SetButtonRoundedCorners(btnCancel, 10);
            btnCancel.FlatAppearance.BorderSize = 2;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(231, 76, 60);
            btnCancel.Click += (s, e) => this.Close();

            // Leave Credits Display Panel
            Panel creditsPanel = new Panel()
            {
                BackColor = Color.FromArgb(248, 248, 248),
                Size = new Size(480, 80),
                Location = new Point(10, 460),
                Padding = new Padding(10)
            };
            SetPanelRoundedCorners(creditsPanel, 8);

            Label lblCreditsTitle = new Label()
            {
                Text = "Your Leave Credits (Current Year)",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 86, 119),
                Location = new Point(10, 5),
                AutoSize = true
            };
            creditsPanel.Controls.Add(lblCreditsTitle);

            FlowLayoutPanel creditsFlow = new FlowLayoutPanel()
            {
                Location = new Point(10, 30),
                Size = new Size(460, 45),
                FlowDirection = FlowDirection.LeftToRight
            };
            creditsPanel.Controls.Add(creditsFlow);

            // Store credits flow for later update
            creditsPanel.Tag = creditsFlow;

            // Leave History Panel
            Panel historyPanel = new Panel()
            {
                BackColor = Color.White,
                Size = new Size(480, 200),
                Location = new Point(10, 555),
                Padding = new Padding(10)
            };
            SetPanelRoundedCorners(historyPanel, 8);

            Label lblHistoryTitle = new Label()
            {
                Text = "Recent Leave Requests",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 86, 119),
                Location = new Point(10, 5),
                AutoSize = true
            };

            DataGridView dgvHistory = new DataGridView()
            {
                Name = "dgvHistory",
                Location = new Point(10, 35),
                Size = new Size(460, 150),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9F),
                RowHeadersVisible = false
            };

            historyPanel.Controls.AddRange(new Control[] { lblHistoryTitle, dgvHistory });

            // Add all controls to main panel
            mainPanel.Controls.Add(infoCard);
            mainPanel.Controls.Add(lblLeaveType);
            mainPanel.Controls.Add(cmbLeaveType);
            mainPanel.Controls.Add(lblStartDate);
            mainPanel.Controls.Add(dtpStartDate);
            mainPanel.Controls.Add(lblEndDate);
            mainPanel.Controls.Add(dtpEndDate);
            mainPanel.Controls.Add(lblTotalDays);
            mainPanel.Controls.Add(lblTotalDaysValue);
            mainPanel.Controls.Add(lblReason);
            mainPanel.Controls.Add(txtReason);
            mainPanel.Controls.Add(btnSubmit);
            mainPanel.Controls.Add(btnCancel);
            mainPanel.Controls.Add(creditsPanel);
            mainPanel.Controls.Add(historyPanel);

            this.Controls.Add(mainPanel);
            this.Controls.Add(headerPanel);

            // Submit event
            btnSubmit.Click += (s, e) => {
                if (cmbLeaveType.SelectedItem == null)
                {
                    MessageBox.Show("Please select a leave type.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(txtReason.Text))
                {
                    MessageBox.Show("Please provide a reason for your leave.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int leaveTypeId = (int)cmbLeaveType.SelectedValue;
                DateTime startDate = dtpStartDate.Value;
                DateTime endDate = dtpEndDate.Value;
                int totalDays = (endDate - startDate).Days + 1;

                DialogResult result = MessageBox.Show($"Submit leave request for {totalDays} day(s)?\n\nLeave Type: {cmbLeaveType.Text}\nDates: {startDate:MM/dd/yyyy} - {endDate:MM/dd/yyyy}",
                    "Confirm Submission", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    if (db.SubmitLeaveRequest(employeeId, leaveTypeId, startDate, endDate, totalDays, txtReason.Text))
                    {
                        MessageBox.Show("Leave request submitted successfully!\n\nYour request is pending approval.",
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadLeaveHistory();
                        txtReason.Clear();
                        dtpStartDate.Value = DateTime.Today;
                        dtpEndDate.Value = DateTime.Today;
                    }
                    else
                    {
                        MessageBox.Show("Failed to submit leave request. Please try again.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            };
        }

        private void LoadLeaveTypes(ComboBox cmb)
        {
            DataTable dt = db.GetLeaveTypes();
            cmb.DisplayMember = "leave_name";
            cmb.ValueMember = "leave_type_id";
            cmb.DataSource = dt;
        }

        private void LoadLeaveCredits()
        {
            DataTable dt = db.GetEmployeeLeaveCredits(employeeId, DateTime.Now.Year);

            // Find the credits flow panel
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Panel mainPanel)
                {
                    foreach (Control inner in mainPanel.Controls)
                    {
                        if (inner is Panel creditsPanel && creditsPanel.Tag is FlowLayoutPanel flow)
                        {
                            flow.Controls.Clear();
                            foreach (DataRow row in dt.Rows)
                            {
                                Panel card = new Panel()
                                {
                                    Width = 140,
                                    Height = 40,
                                    BackColor = Color.FromArgb(240, 242, 245),
                                    Margin = new Padding(2)
                                };

                                Label lblName = new Label()
                                {
                                    Text = row["leave_name"].ToString(),
                                    Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                                    ForeColor = Color.FromArgb(52, 73, 94),
                                    Location = new Point(5, 5),
                                    AutoSize = true
                                };

                                Label lblRemaining = new Label()
                                {
                                    Text = $"{row["remaining_credits"]} days",
                                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                                    ForeColor = Color.FromArgb(46, 204, 113),
                                    Location = new Point(5, 20),
                                    AutoSize = true
                                };

                                card.Controls.AddRange(new Control[] { lblName, lblRemaining });
                                flow.Controls.Add(card);
                            }
                            break;
                        }
                    }
                    break;
                }
            }
        }

        private void LoadLeaveHistory()
        {
            DataTable dt = db.GetEmployeeLeaveRequests(employeeId);

            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Panel mainPanel)
                {
                    foreach (Control inner in mainPanel.Controls)
                    {
                        if (inner is Panel historyPanel)
                        {
                            foreach (Control gridCtrl in historyPanel.Controls)
                            {
                                if (gridCtrl is DataGridView dgv)
                                {
                                    dgv.DataSource = dt;
                                    if (dgv.Columns.Contains("leave_request_id"))
                                        dgv.Columns["leave_request_id"].Visible = false;
                                    break;
                                }
                            }
                            break;
                        }
                    }
                    break;
                }
            }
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

        private void SetPanelRoundedCorners(Panel panel, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(panel.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(panel.Width - radius, panel.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, panel.Height - radius, radius, radius, 90, 90);
            path.CloseFigure();
            panel.Region = new Region(path);
        }
    }
}