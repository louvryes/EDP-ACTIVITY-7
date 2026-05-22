using System;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Diagnostics;

namespace PayrollManagementSystem
{
    public partial class frmAbout : Form
    {
        public frmAbout()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = "About Payroll Management System";
            this.Size = new System.Drawing.Size(550, 430);  // Reduced height from 450 to 430
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = System.Drawing.Color.White;

            // Main Panel
            Panel mainPanel = new Panel()
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                BackColor = System.Drawing.Color.White
            };

            // Title - Payroll Management System
            Label lblTitle = new Label()
            {
                Text = "PAYROLL MANAGEMENT SYSTEM",
                Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(52, 73, 94),
                Location = new System.Drawing.Point(40, 15),
                Size = new System.Drawing.Size(450, 40),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };

            // Beta Version
            Label lblVersion = new Label()
            {
                Text = "beta version 1.1",
                Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Italic),
                ForeColor = System.Drawing.Color.FromArgb(52, 152, 219),
                Location = new System.Drawing.Point(40, 52),
                Size = new System.Drawing.Size(450, 25),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };

            // Separator Line 1
            Panel separator1 = new Panel()
            {
                BackColor = System.Drawing.Color.FromArgb(200, 200, 200),
                Location = new System.Drawing.Point(40, 85),
                Size = new System.Drawing.Size(450, 1)
            };

            // Developer Section
            Label lblDeveloperTitle = new Label()
            {
                Text = "DEVELOPER",
                Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(52, 73, 94),
                Location = new System.Drawing.Point(40, 98),
                Size = new System.Drawing.Size(450, 22),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };

            Label lblDeveloper = new Label()
            {
                Text = "Rhona Mae R. Pancho",
                Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular),
                ForeColor = System.Drawing.Color.FromArgb(52, 73, 94),
                Location = new System.Drawing.Point(40, 120),
                Size = new System.Drawing.Size(450, 22),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };

            Label lblCourse = new Label()
            {
                Text = "BS Information Technology 3B",
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular),
                ForeColor = System.Drawing.Color.FromArgb(100, 100, 100),
                Location = new System.Drawing.Point(40, 142),
                Size = new System.Drawing.Size(450, 22),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };

            // Separator Line 2
            Panel separator2 = new Panel()
            {
                BackColor = System.Drawing.Color.FromArgb(200, 200, 200),
                Location = new System.Drawing.Point(40, 172),
                Size = new System.Drawing.Size(450, 1)
            };

            // Contact Us Section
            Label lblContactTitle = new Label()
            {
                Text = "CONTACT US",
                Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold),
                ForeColor = System.Drawing.Color.FromArgb(52, 73, 94),
                Location = new System.Drawing.Point(40, 185),
                Size = new System.Drawing.Size(450, 22),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };

            // Email (clickable link)
            LinkLabel linkEmail = new LinkLabel()
            {
                Text = "rmpancho404@gmail.com",
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular),
                LinkColor = System.Drawing.Color.FromArgb(52, 152, 219),
                ActiveLinkColor = System.Drawing.Color.FromArgb(41, 128, 185),
                Location = new System.Drawing.Point(40, 207),
                Size = new System.Drawing.Size(450, 22),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };

            // Phone Number (no space between +63 and 9)
            Label lblPhone = new Label()
            {
                Text = "+639692450368",
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic),
                ForeColor = System.Drawing.Color.FromArgb(100, 100, 100),
                Location = new System.Drawing.Point(40, 229),
                Size = new System.Drawing.Size(450, 22),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };

            // Separator Line 3
            Panel separator3 = new Panel()
            {
                BackColor = System.Drawing.Color.FromArgb(200, 200, 200),
                Location = new System.Drawing.Point(40, 260),
                Size = new System.Drawing.Size(450, 1)
            };

            // Description (removed word "comprehensive")
            Label lblDescription = new Label()
            {
                Text = "A payroll management system for\n" +
                       "efficient employee payroll processing, report generation,\n" +
                       "and user account management.",
                Font = new System.Drawing.Font("Segoe UI", 9F),
                ForeColor = System.Drawing.Color.Gray,
                Location = new System.Drawing.Point(40, 274),
                Size = new System.Drawing.Size(450, 50),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };

            // Close Button - Moved higher, fully visible
            Button btnClose = new Button()
            {
                Text = "Close",
                BackColor = System.Drawing.Color.White,
                ForeColor = System.Drawing.Color.FromArgb(52, 152, 219),
                FlatStyle = FlatStyle.Flat,
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(215, 340),  // Moved up from 385 to 340
                Size = new System.Drawing.Size(100, 35),
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Create rounded corners for the button
            SetButtonRoundedCorners(btnClose, 15);

            // Light blue outline
            btnClose.FlatAppearance.BorderSize = 2;
            btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(52, 152, 219);

            // Hover effect - change background and text color on mouse hover
            btnClose.MouseEnter += (sender, e) => {
                btnClose.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
                btnClose.ForeColor = System.Drawing.Color.White;
            };

            btnClose.MouseLeave += (sender, e) => {
                btnClose.BackColor = System.Drawing.Color.White;
                btnClose.ForeColor = System.Drawing.Color.FromArgb(52, 152, 219);
            };

            // Copyright (moved down slightly since close button moved up)
            Label lblCopyright = new Label()
            {
                Text = $"© {DateTime.Now.Year} Payroll Management System. All rights reserved.",
                Font = new System.Drawing.Font("Segoe UI", 8F),
                ForeColor = System.Drawing.Color.Gray,
                Location = new System.Drawing.Point(40, 320),  // Moved up from 355 to 320
                Size = new System.Drawing.Size(450, 18),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };

            // Email click event
            linkEmail.LinkClicked += (s, e) => {
                try
                {
                    Process.Start("mailto:rmpancho404@gmail.com");
                }
                catch (Exception)
                {
                    MessageBox.Show("Unable to open email client. Please manually send email to: rmpancho404@gmail.com",
                                  "Email Client Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            // Close button click event
            btnClose.Click += (s, e) => {
                this.Close();
            };

            // Add all controls to main panel (reordered: copyright before close button for better layering)
            mainPanel.Controls.AddRange(new Control[] {
                lblTitle, lblVersion, separator1,
                lblDeveloperTitle, lblDeveloper, lblCourse,
                separator2,
                lblContactTitle, linkEmail, lblPhone,
                separator3,
                lblDescription, lblCopyright, btnClose
            });

            this.Controls.Add(mainPanel);

            // Center the form
            this.StartPosition = FormStartPosition.CenterParent;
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
    }
}