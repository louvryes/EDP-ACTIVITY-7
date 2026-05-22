using System;
using System.Windows.Forms;
using System.Drawing;
using System.Data;
using System.Drawing.Drawing2D;
using MySql.Data.MySqlClient;

namespace PayrollManagementSystem
{
    public partial class frmDashboard : Form
    {
        private DatabaseHelper db;
        private int currentUserId;
        private string currentUsername;
        private string currentUserRole;
        private string currentUserFullName;

        // Control references for dynamic updates
        private Label lblActiveCount;
        private Label lblInactiveCount;
        private Label lblTotalCount;
        private Label lblAdminCount;
        private Label lblHRCount;
        private Label lblUserCount;
        private System.Windows.Forms.Timer clockTimer;

        public frmDashboard(int userId, string username, string role, string fullName)
        {
            InitializeComponent();
            db = DatabaseHelper.GetInstance();
            currentUserId = userId;
            currentUsername = username;
            currentUserRole = role;
            currentUserFullName = fullName;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = System.Drawing.Color.FromArgb(240, 242, 245);

            BuildRoleBasedInterface();
        }

        private void BuildRoleBasedInterface()
        {
            this.Text = $"Payroll Management System - Dashboard ({currentUserRole})";

            Panel headerPanel = CreateHeaderPanel();
            Control mainContent = null;

            switch (currentUserRole)
            {
                case "Admin":
                    mainContent = CreateAdminDashboard();
                    break;
                case "HR":
                    mainContent = CreateHRDashboard();
                    break;
                default:
                    mainContent = CreateUserDashboard();
                    break;
            }

            this.Controls.Add(mainContent);
            this.Controls.Add(headerPanel);
            StartClockTimer();
Label lblFooter = new Label()
            {
                Text = "© 2025 Arcane Enterprises Payroll System | All Rights Reserved",
                Font = new Font("Segoe UI", 8F, FontStyle.Italic),
                ForeColor = Color.Gray,
                Dock = DockStyle.Bottom,
                Height = 25,
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblFooter);
        }

        private Panel CreateHeaderPanel()
        {
            Panel headerPanel = new Panel()
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = System.Drawing.Color.FromArgb(25, 86, 119)
            };

            Label lblWelcome = new Label()
            {
                Text = $"Welcome, {currentUsername}!",
                Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.White,
                Location = new System.Drawing.Point(30, 25),
                AutoSize = true
            };

            Label lblRole = new Label()
            {
                Text = $"Role: {currentUserRole}",
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic),
                ForeColor = System.Drawing.Color.FromArgb(200, 200, 200),
                Location = new System.Drawing.Point(30, 55),
                AutoSize = true
            };

            Panel dateTimePanel = new Panel()
            {
                Location = new System.Drawing.Point(this.Width - 280, 20),
                Size = new System.Drawing.Size(250, 60),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            Label lblDate = new Label()
            {
                Name = "lblDate",
                Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.White,
                Location = new System.Drawing.Point(0, 5),
                Size = new System.Drawing.Size(250, 25),
                TextAlign = ContentAlignment.MiddleRight
            };

            Label lblTime = new Label()
            {
                Name = "lblTime",
                Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(52, 152, 219),
                Location = new System.Drawing.Point(0, 30),
                Size = new System.Drawing.Size(250, 30),
                TextAlign = ContentAlignment.MiddleRight
            };

            dateTimePanel.Controls.AddRange(new Control[] { lblDate, lblTime });
            headerPanel.Controls.AddRange(new Control[] { lblWelcome, lblRole, dateTimePanel });

            return headerPanel;
        }

        // ============================================================
        // ADMIN DASHBOARD
        // ============================================================
        private Control CreateAdminDashboard()
        {
            TableLayoutPanel mainLayout = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(20),
                BackColor = System.Drawing.Color.FromArgb(240, 242, 245)
            };

            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));

            // LEFT PANEL - Navigation Buttons (Add Leave Management button)
            Panel leftPanel = CreateNavigationPanel(
    ("📊 REPORT GENERATION", Color.FromArgb(120, 150, 120), new Action(() => OpenReportGenerator())),
    ("👥 USER MANAGEMENT", Color.FromArgb(119, 158, 119), new Action(() => OpenUserManagement())),
    ("📋 LEAVE MANAGEMENT", Color.FromArgb(100, 150, 130), new Action(() => OpenLeaveManagement())),
    ("ℹ️ ABOUT", Color.FromArgb(100, 150, 130), new Action(() => OpenAbout())),
    ("🚪 LOGOUT", Color.FromArgb(200, 100, 100), new Action(() => Logout()))
);

            // RIGHT PANEL - Admin Content
            Panel rightPanel = CreateAdminRightPanel();

            mainLayout.Controls.Add(leftPanel, 0, 0);
            mainLayout.Controls.Add(rightPanel, 1, 0);

            return mainLayout;
        }

        private Panel CreateAdminRightPanel()
        {
            Panel rightPanel = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = System.Drawing.Color.White,
                Padding = new Padding(20),
                AutoScroll = true
            };

            int currentY = 0;

            // SECTION 1: Login Activity Table
            Label lblActivityTitle = new Label()
            {
                Text = "RECENT LOGIN / LOGOUT ACTIVITIES",
                Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(25, 86, 119),
                Location = new System.Drawing.Point(0, currentY),
                Size = new System.Drawing.Size(500, 25),
                TextAlign = ContentAlignment.MiddleLeft
            };
            rightPanel.Controls.Add(lblActivityTitle);
            currentY += 30;

            Panel separatorActivity = new Panel()
            {
                BackColor = System.Drawing.Color.FromArgb(200, 200, 200),
                Location = new System.Drawing.Point(0, currentY),
                Size = new System.Drawing.Size(550, 1)
            };
            rightPanel.Controls.Add(separatorActivity);
            currentY += 10;

            DataGridView dgvActivities = new DataGridView()
            {
                Location = new System.Drawing.Point(0, currentY),
                Size = new System.Drawing.Size(550, 220),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = System.Drawing.Color.White,
                BorderStyle = BorderStyle.None,
                Font = new System.Drawing.Font("Segoe UI", 9F),
                AlternatingRowsDefaultCellStyle = { BackColor = System.Drawing.Color.FromArgb(248, 248, 248) }
            };
            rightPanel.Controls.Add(dgvActivities);
            LoadAllActivities(dgvActivities);
            currentY += 230;

            // SECTION 2: Account Summary Report (Active/Inactive/Total by Role)
            Label lblSummaryTitle = new Label()
            {
                Text = "ACCOUNT SUMMARY REPORT",
                Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(25, 86, 119),
                Location = new System.Drawing.Point(0, currentY),
                Size = new System.Drawing.Size(500, 25),
                TextAlign = ContentAlignment.MiddleLeft
            };
            rightPanel.Controls.Add(lblSummaryTitle);
            currentY += 30;

            Panel separatorSummary = new Panel()
            {
                BackColor = System.Drawing.Color.FromArgb(200, 200, 200),
                Location = new System.Drawing.Point(0, currentY),
                Size = new System.Drawing.Size(550, 1)
            };
            rightPanel.Controls.Add(separatorSummary);
            currentY += 15;

            // Summary Cards Row 1 - Account Status
            Label lblStatusSubtitle = new Label()
            {
                Text = "By Account Status",
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(52, 73, 94),
                Location = new System.Drawing.Point(0, currentY),
                Size = new System.Drawing.Size(550, 20),
                TextAlign = ContentAlignment.MiddleLeft
            };
            rightPanel.Controls.Add(lblStatusSubtitle);
            currentY += 25;

            FlowLayoutPanel statusCards = new FlowLayoutPanel()
            {
                Location = new System.Drawing.Point(0, currentY),
                Size = new System.Drawing.Size(550, 100),
                FlowDirection = FlowDirection.LeftToRight
            };

            Panel activeCard = CreateSummaryCard("Active Users", "0", Color.FromArgb(46, 204, 113));
            Panel inactiveCard = CreateSummaryCard("Inactive Users", "0", Color.FromArgb(231, 76, 60));
            Panel totalCard = CreateSummaryCard("Total Accounts", "0", Color.FromArgb(52, 152, 219));

            statusCards.Controls.AddRange(new Control[] { activeCard, inactiveCard, totalCard });
            rightPanel.Controls.Add(statusCards);
            currentY += 110;

            // Summary Cards Row 2 - By Role
            Label lblRoleSubtitle = new Label()
            {
                Text = "By User Role",
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(52, 73, 94),
                Location = new System.Drawing.Point(0, currentY),
                Size = new System.Drawing.Size(550, 20),
                TextAlign = ContentAlignment.MiddleLeft
            };
            rightPanel.Controls.Add(lblRoleSubtitle);
            currentY += 25;

            FlowLayoutPanel roleCards = new FlowLayoutPanel()
            {
                Location = new System.Drawing.Point(0, currentY),
                Size = new System.Drawing.Size(550, 100),
                FlowDirection = FlowDirection.LeftToRight
            };

            Panel adminCard = CreateSummaryCard("Admin Accounts", "0", Color.FromArgb(155, 89, 182));
            Panel hrCard = CreateSummaryCard("HR Accounts", "0", Color.FromArgb(241, 196, 15));
            Panel userCard = CreateSummaryCard("Regular Users", "0", Color.FromArgb(52, 152, 219));

            roleCards.Controls.AddRange(new Control[] { adminCard, hrCard, userCard });
            rightPanel.Controls.Add(roleCards);

            // Store references for updates
            lblActiveCount = (Label)activeCard.Controls.Find("lblValue", true)[0];
            lblInactiveCount = (Label)inactiveCard.Controls.Find("lblValue", true)[0];
            lblTotalCount = (Label)totalCard.Controls.Find("lblValue", true)[0];
            lblAdminCount = (Label)adminCard.Controls.Find("lblValue", true)[0];
            lblHRCount = (Label)hrCard.Controls.Find("lblValue", true)[0];
            lblUserCount = (Label)userCard.Controls.Find("lblValue", true)[0];

            LoadAccountSummary();

            return rightPanel;
        }

        // ============================================================
        // HR DASHBOARD
        // ============================================================
        private Control CreateHRDashboard()
        {
            TableLayoutPanel mainLayout = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(20),
                BackColor = System.Drawing.Color.FromArgb(240, 242, 245)
            };

            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));

            Panel leftPanel = CreateNavigationPanel(
                ("ℹ️ ABOUT", Color.FromArgb(100, 150, 130), () => OpenAbout()),
                ("🚪 LOGOUT", Color.FromArgb(200, 100, 100), () => Logout())
            );

            Panel rightPanel = CreateHRRightPanel();

            mainLayout.Controls.Add(leftPanel, 0, 0);
            mainLayout.Controls.Add(rightPanel, 1, 0);

            return mainLayout;
        }

        private Panel CreateHRRightPanel()
        {
            Panel rightPanel = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = System.Drawing.Color.White,
                Padding = new Padding(20),
                AutoScroll = true
            };

            int currentY = 0;

            Label lblTitle = new Label()
            {
                Text = "EMPLOYEE SURVEY STATUS",
                Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(25, 86, 119),
                Location = new System.Drawing.Point(0, currentY),
                Size = new System.Drawing.Size(550, 30),
                TextAlign = ContentAlignment.MiddleLeft
            };
            rightPanel.Controls.Add(lblTitle);
            currentY += 35;

            Panel separator = new Panel()
            {
                BackColor = System.Drawing.Color.FromArgb(200, 200, 200),
                Location = new System.Drawing.Point(0, currentY),
                Size = new System.Drawing.Size(550, 1)
            };
            rightPanel.Controls.Add(separator);
            currentY += 15;

            FlowLayoutPanel surveyCards = new FlowLayoutPanel()
            {
                Location = new System.Drawing.Point(0, currentY),
                Size = new System.Drawing.Size(550, 200),
                FlowDirection = FlowDirection.LeftToRight
            };

            Panel completedCard = CreateSurveyCard("Completed Surveys", "42", Color.FromArgb(46, 204, 113), "Employees who have submitted");
            Panel pendingCard = CreateSurveyCard("Pending Surveys", "28", Color.FromArgb(241, 196, 15), "Employees who haven't responded");
            Panel notStartedCard = CreateSurveyCard("Not Started", "15", Color.FromArgb(231, 76, 60), "New employees not yet invited");
            Panel satisfactionCard = CreateSurveyCard("Satisfaction Rate", "87%", Color.FromArgb(52, 152, 219), "Overall employee satisfaction");

            surveyCards.Controls.AddRange(new Control[] { completedCard, pendingCard, notStartedCard, satisfactionCard });
            rightPanel.Controls.Add(surveyCards);
            currentY += 210;

            Label lblResultsTitle = new Label()
            {
                Text = "RECENT SURVEY RESPONSES",
                Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(52, 73, 94),
                Location = new System.Drawing.Point(0, currentY),
                Size = new System.Drawing.Size(550, 25),
                TextAlign = ContentAlignment.MiddleLeft
            };
            rightPanel.Controls.Add(lblResultsTitle);
            currentY += 30;

            DataGridView dgvSurveyResults = new DataGridView()
            {
                Location = new System.Drawing.Point(0, currentY),
                Size = new System.Drawing.Size(550, 200),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = System.Drawing.Color.White,
                BorderStyle = BorderStyle.None,
                Font = new System.Drawing.Font("Segoe UI", 9F)
            };
            rightPanel.Controls.Add(dgvSurveyResults);
            LoadSampleSurveyData(dgvSurveyResults);

            return rightPanel;
        }

        // ============================================================
        // USER DASHBOARD (FUNCTIONAL - DATA FROM DATABASE)
        // ============================================================
        private Control CreateUserDashboard()
        {
            TableLayoutPanel mainLayout = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(20),
                BackColor = System.Drawing.Color.FromArgb(240, 242, 245)
            };

            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));

            Panel leftPanel = CreateNavigationPanel(
                ("ℹ️ ABOUT", Color.FromArgb(100, 150, 130), () => OpenAbout()),
                ("🚪 LOGOUT", Color.FromArgb(200, 100, 100), () => Logout())
            );
            foreach (Control ctrl in leftPanel.Controls)
            {
                if (ctrl is FlowLayoutPanel buttonPanel)
                {
                    // Create File Leave Button
                    Button btnFileLeave = new Button()
                    {
                        Text = "📝 FILE LEAVE",
                        Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                        BackColor = Color.FromArgb(100, 150, 130),
                        ForeColor = Color.White,
                        FlatStyle = FlatStyle.Flat,
                        Size = new Size(260, 55),
                        TextAlign = ContentAlignment.MiddleLeft,
                        Cursor = Cursors.Hand
                    };
                    SetButtonRoundedCorners(btnFileLeave, 10);
                    btnFileLeave.FlatAppearance.BorderSize = 0;
                    btnFileLeave.Click += (s, e) => {
                        frmFileLeave leaveForm = new frmFileLeave(currentUserId, currentUsername, currentUserRole);
                        leaveForm.ShowDialog();
                    };

                    // Add to button panel
                    buttonPanel.Controls.Add(btnFileLeave);
                    break;
                }
            }

            Panel rightPanel = CreateUserRightPanel();

            mainLayout.Controls.Add(leftPanel, 0, 0);
            mainLayout.Controls.Add(rightPanel, 1, 0);

            return mainLayout;
        }

        private Panel CreateUserRightPanel()
        {
            Panel rightPanel = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = System.Drawing.Color.White,
                Padding = new Padding(20),
                AutoScroll = true
            };

            // Get REAL employee data from database for the current user
            DataRow employeeData = GetEmployeeDataByUser();

            int currentY = 0;

            Label lblTitle = new Label()
            {
                Text = "MY PAYROLL SUMMARY",
                Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(25, 86, 119),
                Location = new System.Drawing.Point(0, currentY),
                Size = new System.Drawing.Size(550, 35),
                TextAlign = ContentAlignment.MiddleLeft
            };
            rightPanel.Controls.Add(lblTitle);
            currentY += 40;

            Panel separator = new Panel()
            {
                BackColor = System.Drawing.Color.FromArgb(200, 200, 200),
                Location = new System.Drawing.Point(0, currentY),
                Size = new System.Drawing.Size(550, 1)
            };
            rightPanel.Controls.Add(separator);
            currentY += 15;

            // ============================================================
            // PERSONAL INFORMATION CARD (Functional - from Database)
            // ============================================================
            Panel personalCard = new Panel()
            {
                Width = 530,
                BackColor = System.Drawing.Color.FromArgb(248, 248, 248),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 0, 15),
                Padding = new Padding(15)
            };

            Label lblPersonalTitle = new Label()
            {
                Text = "PERSONAL INFORMATION",
                Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(25, 86, 119),
                Location = new System.Drawing.Point(15, 10),
                Size = new System.Drawing.Size(500, 25),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Panel personalSeparator = new Panel()
            {
                BackColor = System.Drawing.Color.FromArgb(200, 200, 200),
                Location = new System.Drawing.Point(15, 40),
                Size = new System.Drawing.Size(500, 1)
            };

            TableLayoutPanel personalContent = new TableLayoutPanel()
            {
                Location = new System.Drawing.Point(15, 50),
                Size = new System.Drawing.Size(500, 140),
                ColumnCount = 2,
                RowCount = 4
            };

            personalContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            personalContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));

            string fullName = employeeData?["first_name"] != null && employeeData?["last_name"] != null
                ? $"{employeeData["first_name"]} {employeeData["last_name"]}"
                : currentUserFullName;
            string position = employeeData?["position"]?.ToString() ?? "Not Assigned";
            string department = employeeData?["dept_name"]?.ToString() ?? "Not Assigned";
            string employeeCode = employeeData?["employee_code"]?.ToString() ?? "N/A";
            string email = employeeData?["email"]?.ToString() ?? currentUsername + "@company.com";

            var personalFields = new (string label, string value)[]
            {
                ("Full Name", fullName),
                ("Position", position),
                ("Department", department),
                ("Employee Code", employeeCode),
                ("Email", email)
            };

            for (int i = 0; i < personalFields.Length; i++)
            {
                Label lblLabel = new Label()
                {
                    Text = personalFields[i].label + ":",
                    Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold),
                    ForeColor = System.Drawing.Color.FromArgb(52, 73, 94),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft
                };

                Label lblValue = new Label()
                {
                    Text = personalFields[i].value,
                    Font = new System.Drawing.Font("Segoe UI", 10F),
                    ForeColor = System.Drawing.Color.FromArgb(80, 80, 80),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft
                };

                personalContent.Controls.Add(lblLabel, 0, i);
                personalContent.Controls.Add(lblValue, 1, i);
            }

            personalCard.Controls.AddRange(new Control[] { lblPersonalTitle, personalSeparator, personalContent });
            personalCard.Height = 210;
            personalCard.Location = new System.Drawing.Point(0, currentY);
            rightPanel.Controls.Add(personalCard);
            currentY += 220;

            // ============================================================
            // PAYROLL INFORMATION CARD (Functional - from Database)
            // ============================================================
            Panel payrollCard = new Panel()
            {
                Width = 530,
                BackColor = System.Drawing.Color.FromArgb(248, 248, 248),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 0, 15),
                Padding = new Padding(15)
            };

            Label lblPayrollTitle = new Label()
            {
                Text = "PAYROLL INFORMATION",
                Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(25, 86, 119),
                Location = new System.Drawing.Point(15, 10),
                Size = new System.Drawing.Size(500, 25),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Panel payrollSeparator = new Panel()
            {
                BackColor = System.Drawing.Color.FromArgb(200, 200, 200),
                Location = new System.Drawing.Point(15, 40),
                Size = new System.Drawing.Size(500, 1)
            };

            TableLayoutPanel payrollContent = new TableLayoutPanel()
            {
                Location = new System.Drawing.Point(15, 50),
                Size = new System.Drawing.Size(500, 140),
                ColumnCount = 2,
                RowCount = 4
            };

            payrollContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            payrollContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));

            decimal basicSalary = employeeData?["basic_salary"] != null ? Convert.ToDecimal(employeeData["basic_salary"]) : 0;
            string salaryGrade = employeeData?["grade_code"]?.ToString() ?? "Not Assigned";
            string employmentType = employeeData?["employment_type"]?.ToString() ?? "Regular";
            string hireDate = employeeData?["hire_date"] != null ? Convert.ToDateTime(employeeData["hire_date"]).ToString("MMMM dd, yyyy") : "N/A";

            var payrollFields = new (string label, string value)[]
            {
                ("Salary Grade", salaryGrade),
                ("Basic Salary", basicSalary.ToString("C")),
                ("Employment Type", employmentType),
                ("Hire Date", hireDate),
                ("Next Pay Day", GetNextPayDay()),
                ("Current Pay Period", GetCurrentPayPeriod())
            };

            for (int i = 0; i < payrollFields.Length; i++)
            {
                Label lblLabel = new Label()
                {
                    Text = payrollFields[i].label + ":",
                    Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold),
                    ForeColor = System.Drawing.Color.FromArgb(52, 73, 94),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft
                };

                Label lblValue = new Label()
                {
                    Text = payrollFields[i].value,
                    Font = new System.Drawing.Font("Segoe UI", 10F),
                    ForeColor = System.Drawing.Color.FromArgb(80, 80, 80),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft
                };

                payrollContent.Controls.Add(lblLabel, 0, i);
                payrollContent.Controls.Add(lblValue, 1, i);
            }

            payrollCard.Controls.AddRange(new Control[] { lblPayrollTitle, payrollSeparator, payrollContent });
            payrollCard.Height = 240;
            payrollCard.Location = new System.Drawing.Point(0, currentY);
            rightPanel.Controls.Add(payrollCard);
            currentY += 250;

            // ============================================================
            // SALARY BREAKDOWN CARD (Functional - Calculated from Database)
            // ============================================================
            Panel breakdownCard = new Panel()
            {
                Width = 530,
                BackColor = System.Drawing.Color.FromArgb(248, 248, 248),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 0, 15),
                Padding = new Padding(15)
            };

            Label lblBreakdownTitle = new Label()
            {
                Text = "SALARY BREAKDOWN (Current Month)",
                Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(25, 86, 119),
                Location = new System.Drawing.Point(15, 10),
                Size = new System.Drawing.Size(500, 25),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Panel breakdownSeparator = new Panel()
            {
                BackColor = System.Drawing.Color.FromArgb(200, 200, 200),
                Location = new System.Drawing.Point(15, 40),
                Size = new System.Drawing.Size(500, 1)
            };

            TableLayoutPanel breakdownContent = new TableLayoutPanel()
            {
                Location = new System.Drawing.Point(15, 50),
                Size = new System.Drawing.Size(500, 210),
                ColumnCount = 2,
                RowCount = 8
            };

            breakdownContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            breakdownContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            // Calculate deductions based on actual basic salary
            decimal sss = Math.Min(basicSalary * 0.045m, 1350m); // Max SSS contribution
            decimal philhealth = basicSalary * 0.03m;
            decimal pagibig = 100;
            decimal tax = basicSalary > 20833 ? basicSalary * 0.15m : 0;
            decimal totalDeductions = sss + philhealth + pagibig + tax;
            decimal netPay = basicSalary - totalDeductions;
            decimal overtimePay = 0;
            decimal allowances = 0;
            decimal grossPay = basicSalary + overtimePay + allowances;

            var breakdownFields = new (string label, string value, bool isBold, Color? color)[]
            {
                ("Basic Salary", basicSalary.ToString("C"), true, null),
                ("Overtime Pay", overtimePay.ToString("C"), false, null),
                ("Allowances", allowances.ToString("C"), false, null),
                ("Gross Pay", grossPay.ToString("C"), true, Color.FromArgb(25, 86, 119)),
                ("─".PadRight(30, '─'), "", false, null),
                ("SSS Contribution", sss.ToString("C"), false, null),
                ("PhilHealth", philhealth.ToString("C"), false, null),
                ("Pag-IBIG", pagibig.ToString("C"), false, null),
                ("Withholding Tax", tax.ToString("C"), false, null),
                ("Total Deductions", totalDeductions.ToString("C"), true, Color.FromArgb(231, 76, 60)),
                ("NET PAY", netPay.ToString("C"), true, Color.FromArgb(46, 204, 113))
            };

            for (int i = 0; i < breakdownFields.Length; i++)
            {
                Label lblLabel = new Label()
                {
                    Text = breakdownFields[i].label,
                    Font = new System.Drawing.Font("Segoe UI", 10F, breakdownFields[i].isBold ? FontStyle.Bold : FontStyle.Regular),
                    ForeColor = breakdownFields[i].color ?? (breakdownFields[i].isBold ? Color.FromArgb(25, 86, 119) : Color.FromArgb(52, 73, 94)),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft
                };

                Label lblValue = new Label()
                {
                    Text = breakdownFields[i].value,
                    Font = new System.Drawing.Font("Segoe UI", 10F, breakdownFields[i].isBold ? FontStyle.Bold : FontStyle.Regular),
                    ForeColor = breakdownFields[i].color ?? (breakdownFields[i].isBold ? Color.FromArgb(25, 86, 119) : Color.FromArgb(80, 80, 80)),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleRight
                };

                breakdownContent.Controls.Add(lblLabel, 0, i);
                if (!string.IsNullOrEmpty(breakdownFields[i].value))
                    breakdownContent.Controls.Add(lblValue, 1, i);
            }

            breakdownCard.Controls.AddRange(new Control[] { lblBreakdownTitle, breakdownSeparator, breakdownContent });
            breakdownCard.Height = 320;
            breakdownCard.Location = new System.Drawing.Point(0, currentY);
            rightPanel.Controls.Add(breakdownCard);

            return rightPanel;
        }

        // ============================================================
        // HELPER METHODS
        // ============================================================

        private Panel CreateNavigationPanel(params (string text, Color color, Action onClick)[] buttons)
        {
            Panel panel = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = System.Drawing.Color.White,
                Padding = new Padding(20)
            };

            Label lblNavigationTitle = new Label()
            {
                Text = "NAVIGATION",
                Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(25, 86, 119),
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(250, 30),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Panel separator = new Panel()
            {
                BackColor = System.Drawing.Color.FromArgb(200, 200, 200),
                Location = new System.Drawing.Point(20, 55),
                Size = new System.Drawing.Size(280, 1)
            };

            FlowLayoutPanel buttonPanel = new FlowLayoutPanel()
            {
                Location = new System.Drawing.Point(20, 70),
                Size = new System.Drawing.Size(280, 350),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };

            foreach (var btn in buttons)
            {
                Button button = new Button()
                {
                    Text = btn.text,
                    Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold),
                    BackColor = btn.color,
                    ForeColor = System.Drawing.Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Size = new System.Drawing.Size(260, 55),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Cursor = Cursors.Hand
                };
                button.FlatAppearance.BorderSize = 0;
                SetButtonRoundedCorners(button, 10);
                button.Click += (s, e) => btn.onClick();
                buttonPanel.Controls.Add(button);
            }

            panel.Controls.AddRange(new Control[] { lblNavigationTitle, separator, buttonPanel });

            return panel;
        }

        private Panel CreateSummaryCard(string title, string value, Color color)
        {
            Panel card = new Panel()
            {
                Width = 165,
                Height = 85,
                BackColor = System.Drawing.Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(8)
            };

            Label lblTitle = new Label()
            {
                Text = title,
                Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(52, 73, 94),
                Location = new System.Drawing.Point(5, 10),
                Size = new System.Drawing.Size(155, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblValue = new Label()
            {
                Name = "lblValue",
                Text = value,
                Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold),
                ForeColor = color,
                Location = new System.Drawing.Point(5, 35),
                Size = new System.Drawing.Size(155, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            card.Controls.AddRange(new Control[] { lblTitle, lblValue });

            return card;
        }

        private Panel CreateSurveyCard(string title, string value, Color color, string subtitle)
        {
            Panel card = new Panel()
            {
                Width = 260,
                Height = 95,
                BackColor = System.Drawing.Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(5)
            };

            Label lblTitle = new Label()
            {
                Text = title,
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(52, 73, 94),
                Location = new System.Drawing.Point(10, 8),
                Size = new System.Drawing.Size(240, 20),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label lblValue = new Label()
            {
                Text = value,
                Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold),
                ForeColor = color,
                Location = new System.Drawing.Point(10, 30),
                Size = new System.Drawing.Size(100, 40),
                TextAlign = ContentAlignment.MiddleLeft
            };

            Label lblSubtitle = new Label()
            {
                Text = subtitle,
                Font = new System.Drawing.Font("Segoe UI", 8F),
                ForeColor = System.Drawing.Color.Gray,
                Location = new System.Drawing.Point(10, 72),
                Size = new System.Drawing.Size(240, 15),
                TextAlign = ContentAlignment.MiddleLeft
            };

            card.Controls.AddRange(new Control[] { lblTitle, lblValue, lblSubtitle });

            return card;
        }

        private DataRow GetEmployeeDataByUser()
        {
            try
            {
                // Try to find employee by email first
                string emailSearch = currentUsername.Contains("@") ? currentUsername : currentUsername + "@company.com";

                string query = @"SELECT e.*, d.dept_name, sg.grade_code, sg.grade_name
                                FROM employees e
                                LEFT JOIN departments d ON e.department_id = d.department_id
                                LEFT JOIN salary_grades sg ON e.grade_id = sg.grade_id
                                WHERE e.email = @email OR e.employee_code = @username";

                MySqlParameter[] parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@email", emailSearch),
                    new MySqlParameter("@username", currentUsername)
                };

                DataTable dt = db.ExecuteQuery(query, parameters);
                if (dt.Rows.Count > 0)
                    return dt.Rows[0];
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting employee data: {ex.Message}");
            }
            return null;
        }

        private string GetNextPayDay()
        {
            DateTime today = DateTime.Today;
            DateTime nextPayday;

            if (today.Day <= 15)
                nextPayday = new DateTime(today.Year, today.Month, 20);
            else if (today.Day <= 20)
                nextPayday = new DateTime(today.Year, today.Month, 20);
            else
                nextPayday = new DateTime(today.Year, today.Month, 5).AddMonths(1);

            return nextPayday.ToString("MMMM dd, yyyy");
        }

        private string GetCurrentPayPeriod()
        {
            DateTime today = DateTime.Today;
            if (today.Day <= 15)
                return $"{today:MMMM 01} - {today:MMMM 15}";
            else
                return $"{today:MMMM 16} - {today:MMMM 30}";
        }

        private void LoadAllActivities(DataGridView dgv)
        {
            try
            {
                string query = @"SELECT u.username, u.full_name, ul.action, ul.timestamp, ul.ip_address
                                FROM user_activity_log ul
                                JOIN users u ON ul.user_id = u.user_id
                                ORDER BY ul.timestamp DESC LIMIT 15";
                DataTable dt = db.ExecuteQuery(query);
                dgv.DataSource = dt;

                if (dt.Rows.Count > 0 && dgv.Columns.Count > 0)
                {
                    if (dgv.Columns.Contains("username"))
                        dgv.Columns["username"].HeaderText = "Username";
                    if (dgv.Columns.Contains("full_name"))
                        dgv.Columns["full_name"].HeaderText = "Full Name";
                    if (dgv.Columns.Contains("action"))
                        dgv.Columns["action"].HeaderText = "Action";
                    if (dgv.Columns.Contains("timestamp"))
                        dgv.Columns["timestamp"].HeaderText = "Date & Time";
                    if (dgv.Columns.Contains("ip_address"))
                        dgv.Columns["ip_address"].HeaderText = "IP Address";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading activities: {ex.Message}");
            }
        }

        private void LoadAccountSummary()
        {
            try
            {
                DataTable dt = db.ExecuteQuery("SELECT role, status, COUNT(*) as count FROM users GROUP BY role, status");

                int activeCount = 0, inactiveCount = 0;
                int adminCount = 0, hrCount = 0, userCount = 0;

                foreach (DataRow row in dt.Rows)
                {
                    string role = row["role"].ToString();
                    string status = row["status"].ToString();
                    int count = Convert.ToInt32(row["count"]);

                    if (status == "Active")
                        activeCount += count;
                    else
                        inactiveCount += count;

                    if (role == "Admin") adminCount += count;
                    else if (role == "HR") hrCount += count;
                    else userCount += count;
                }

                if (lblActiveCount != null) lblActiveCount.Text = activeCount.ToString();
                if (lblInactiveCount != null) lblInactiveCount.Text = inactiveCount.ToString();
                if (lblTotalCount != null) lblTotalCount.Text = (activeCount + inactiveCount).ToString();
                if (lblAdminCount != null) lblAdminCount.Text = adminCount.ToString();
                if (lblHRCount != null) lblHRCount.Text = hrCount.ToString();
                if (lblUserCount != null) lblUserCount.Text = userCount.ToString();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading account summary: {ex.Message}");
            }
        }

        private void LoadSampleSurveyData(DataGridView dgv)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Employee", typeof(string));
            dt.Columns.Add("Department", typeof(string));
            dt.Columns.Add("Survey Status", typeof(string));
            dt.Columns.Add("Completion Date", typeof(string));
            dt.Columns.Add("Satisfaction Score", typeof(string));

            dt.Rows.Add("Harvey Belleza", "Human Resources", "Completed", "Jan 15, 2025", "92%");
            dt.Rows.Add("Jorge Licup", "Information Technology", "Completed", "Jan 14, 2025", "88%");
            dt.Rows.Add("Violet Reyes", "Finance", "Pending", "-", "-");
            dt.Rows.Add("Caitlyn Gonzales", "Marketing", "Completed", "Jan 13, 2025", "95%");
            dt.Rows.Add("Meredith Grey", "Operations", "Not Started", "-", "-");
            dt.Rows.Add("Rhona Mae Pancho", "Human Resources", "Completed", "Jan 15, 2025", "96%");

            dgv.DataSource = dt;
        }

        private void StartClockTimer()
        {
            clockTimer = new System.Windows.Forms.Timer();
            clockTimer.Interval = 1000;
            clockTimer.Tick += (s, e) => {
                foreach (Control control in this.Controls)
                {
                    if (control is Panel header && header.Dock == DockStyle.Top)
                    {
                        foreach (Control inner in header.Controls)
                        {
                            if (inner is Panel dtPanel && dtPanel.Controls.Count == 2)
                            {
                                if (dtPanel.Controls[0] is Label lblDate)
                                    lblDate.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy");
                                if (dtPanel.Controls[1] is Label lblTime)
                                    lblTime.Text = DateTime.Now.ToString("hh:mm:ss tt");
                            }
                        }
                    }
                }
            };
            clockTimer.Start();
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

        private void OpenReportGenerator()
        {
            // Pass current user information to Report Generator
            frmReportGenerator reportGen = new frmReportGenerator(currentUserId, currentUsername, currentUserRole, currentUserFullName);
            reportGen.ShowDialog();
        }
        private void OpenLeaveManagement()
        {
            frmLeaveManagement leaveMgmt = new frmLeaveManagement(currentUserId, currentUserRole);
            leaveMgmt.ShowDialog();
        }
        private void OpenUserManagement()
        {
            frmUserManagement userMgmt = new frmUserManagement(currentUserId, currentUserRole);
            userMgmt.ShowDialog();
            LoadAccountSummary();
            RefreshUserDashboardData();
        }

        private void RefreshUserDashboardData()
        {
            // Force refresh of user data if on user dashboard
            if (currentUserRole != "Admin" && currentUserRole != "HR")
            {
                // Refresh the dashboard by recreating the user panel
                foreach (Control control in this.Controls)
                {
                    if (control is TableLayoutPanel layout)
                    {
                        this.Controls.Remove(layout);
                        break;
                    }
                }
                Control newContent = CreateUserDashboard();
                this.Controls.Add(newContent);
            }
        }

        private void OpenAbout()
        {
            frmAbout about = new frmAbout();
            about.ShowDialog();
        }

        private void Logout()
        {
            db.LogActivity(currentUserId, "Logout", "User logged out");
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout",
                                                  MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                frmLogin login = new frmLogin();
                login.Show();
                this.Close();
            }
        }
    }
}