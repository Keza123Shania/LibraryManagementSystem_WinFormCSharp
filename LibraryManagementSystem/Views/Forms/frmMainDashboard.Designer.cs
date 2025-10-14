using System;

namespace LibraryManagementSystem
{
    partial class frmMainDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlSideMenu = new System.Windows.Forms.Panel();
            this.pnlSystemAdminSubMenu = new System.Windows.Forms.Panel();
            this.btnManageUsers = new System.Windows.Forms.Button();
            this.btnSystemAdmin = new System.Windows.Forms.Button();
            this.pnlReportingSubMenu = new System.Windows.Forms.Panel();
            this.btnMostBorrowed = new System.Windows.Forms.Button();
            this.btnOverdueBooks = new System.Windows.Forms.Button();
            this.btnReporting = new System.Windows.Forms.Button();
            this.pnlBorrowingSubMenu = new System.Windows.Forms.Panel();
            this.btnReturnBook = new System.Windows.Forms.Button();
            this.btnIssueBook = new System.Windows.Forms.Button();
            this.btnBorrowing = new System.Windows.Forms.Button();
            this.pnlStudentsSubMenu = new System.Windows.Forms.Panel();
            this.btnViewStudents = new System.Windows.Forms.Button();
            this.btnRegisterStudent = new System.Windows.Forms.Button();
            this.btnStudents = new System.Windows.Forms.Button();
            this.pnlBooksSubMenu = new System.Windows.Forms.Panel();
            this.btnViewBooks = new System.Windows.Forms.Button();
            this.btnAddBook = new System.Windows.Forms.Button();
            this.btnBooks = new System.Windows.Forms.Button();
            this.pnlLogo = new System.Windows.Forms.Panel();
            this.lblAppName = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlTitleBar = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblCurrentFormTitle = new System.Windows.Forms.Label();
            this.pnlSideMenu.SuspendLayout();
            this.pnlSystemAdminSubMenu.SuspendLayout();
            this.pnlReportingSubMenu.SuspendLayout();
            this.pnlBorrowingSubMenu.SuspendLayout();
            this.pnlStudentsSubMenu.SuspendLayout();
            this.pnlBooksSubMenu.SuspendLayout();
            this.pnlLogo.SuspendLayout();
            this.pnlTitleBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSideMenu
            // 
            this.pnlSideMenu.AutoScroll = true;
            this.pnlSideMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(41)))), ((int)(((byte)(81)))));
            this.pnlSideMenu.Controls.Add(this.pnlSystemAdminSubMenu);
            this.pnlSideMenu.Controls.Add(this.btnSystemAdmin);
            this.pnlSideMenu.Controls.Add(this.pnlReportingSubMenu);
            this.pnlSideMenu.Controls.Add(this.btnReporting);
            this.pnlSideMenu.Controls.Add(this.pnlBorrowingSubMenu);
            this.pnlSideMenu.Controls.Add(this.btnBorrowing);
            this.pnlSideMenu.Controls.Add(this.pnlStudentsSubMenu);
            this.pnlSideMenu.Controls.Add(this.btnStudents);
            this.pnlSideMenu.Controls.Add(this.pnlBooksSubMenu);
            this.pnlSideMenu.Controls.Add(this.btnBooks);
            this.pnlSideMenu.Controls.Add(this.pnlLogo);
            this.pnlSideMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSideMenu.Location = new System.Drawing.Point(0, 0);
            this.pnlSideMenu.Name = "pnlSideMenu";
            this.pnlSideMenu.Size = new System.Drawing.Size(250, 768);
            this.pnlSideMenu.TabIndex = 0;
            // 
            // pnlSystemAdminSubMenu
            // 
            this.pnlSystemAdminSubMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(60)))), ((int)(((byte)(97)))));
            this.pnlSystemAdminSubMenu.Controls.Add(this.btnManageUsers);
            this.pnlSystemAdminSubMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSystemAdminSubMenu.Location = new System.Drawing.Point(0, 680);
            this.pnlSystemAdminSubMenu.Name = "pnlSystemAdminSubMenu";
            this.pnlSystemAdminSubMenu.Size = new System.Drawing.Size(250, 45);
            this.pnlSystemAdminSubMenu.TabIndex = 11;
            this.pnlSystemAdminSubMenu.Visible = false;
            // 
            // btnManageUsers
            // 
            this.btnManageUsers.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnManageUsers.FlatAppearance.BorderSize = 0;
            this.btnManageUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageUsers.ForeColor = System.Drawing.Color.LightGray;
            this.btnManageUsers.Location = new System.Drawing.Point(0, 0);
            this.btnManageUsers.Name = "btnManageUsers";
            this.btnManageUsers.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
            this.btnManageUsers.Size = new System.Drawing.Size(250, 40);
            this.btnManageUsers.TabIndex = 0;
            this.btnManageUsers.Text = "Manage Users";
            this.btnManageUsers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnManageUsers.UseVisualStyleBackColor = true;
           
            // 
            // btnSystemAdmin
            // 
            this.btnSystemAdmin.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSystemAdmin.FlatAppearance.BorderSize = 0;
            this.btnSystemAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSystemAdmin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSystemAdmin.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnSystemAdmin.Image = global::LibraryManagementSystem.Properties.Resources.btnSystemAdmin_Image;
            this.btnSystemAdmin.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSystemAdmin.Location = new System.Drawing.Point(0, 635);
            this.btnSystemAdmin.Name = "btnSystemAdmin";
            this.btnSystemAdmin.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnSystemAdmin.Size = new System.Drawing.Size(250, 45);
            this.btnSystemAdmin.TabIndex = 10;
            this.btnSystemAdmin.Text = "  System Admin";
            this.btnSystemAdmin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSystemAdmin.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSystemAdmin.UseVisualStyleBackColor = true;
            this.btnSystemAdmin.Click += new System.EventHandler(this.btnSystemAdmin_Click);
            // 
            // pnlReportingSubMenu
            // 
            this.pnlReportingSubMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(60)))), ((int)(((byte)(97)))));
            this.pnlReportingSubMenu.Controls.Add(this.btnMostBorrowed);
            this.pnlReportingSubMenu.Controls.Add(this.btnOverdueBooks);
            this.pnlReportingSubMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlReportingSubMenu.Location = new System.Drawing.Point(0, 545);
            this.pnlReportingSubMenu.Name = "pnlReportingSubMenu";
            this.pnlReportingSubMenu.Size = new System.Drawing.Size(250, 90);
            this.pnlReportingSubMenu.TabIndex = 9;
            this.pnlReportingSubMenu.Visible = false;
            // 
            // btnMostBorrowed
            // 
            this.btnMostBorrowed.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMostBorrowed.FlatAppearance.BorderSize = 0;
            this.btnMostBorrowed.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMostBorrowed.ForeColor = System.Drawing.Color.LightGray;
            this.btnMostBorrowed.Location = new System.Drawing.Point(0, 40);
            this.btnMostBorrowed.Name = "btnMostBorrowed";
            this.btnMostBorrowed.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
            this.btnMostBorrowed.Size = new System.Drawing.Size(250, 40);
            this.btnMostBorrowed.TabIndex = 1;
            this.btnMostBorrowed.Text = "Most Borrowed Books";
            this.btnMostBorrowed.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMostBorrowed.UseVisualStyleBackColor = true;
            this.btnMostBorrowed.Click += new System.EventHandler(this.btnMostBorrowed_Click);
            // 
            // btnOverdueBooks
            // 
            this.btnOverdueBooks.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnOverdueBooks.FlatAppearance.BorderSize = 0;
            this.btnOverdueBooks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOverdueBooks.ForeColor = System.Drawing.Color.LightGray;
            this.btnOverdueBooks.Location = new System.Drawing.Point(0, 0);
            this.btnOverdueBooks.Name = "btnOverdueBooks";
            this.btnOverdueBooks.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
            this.btnOverdueBooks.Size = new System.Drawing.Size(250, 40);
            this.btnOverdueBooks.TabIndex = 0;
            this.btnOverdueBooks.Text = "Overdue Books";
            this.btnOverdueBooks.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOverdueBooks.UseVisualStyleBackColor = true;
            this.btnOverdueBooks.Click += new System.EventHandler(this.btnOverdueBooks_Click);
            // 
            // btnReporting
            // 
            this.btnReporting.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnReporting.FlatAppearance.BorderSize = 0;
            this.btnReporting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReporting.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReporting.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnReporting.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReporting.Location = new System.Drawing.Point(0, 500);
            this.btnReporting.Name = "btnReporting";
            this.btnReporting.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnReporting.Size = new System.Drawing.Size(250, 45);
            this.btnReporting.TabIndex = 8;
            this.btnReporting.Text = "  Reporting";
            this.btnReporting.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReporting.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnReporting.UseVisualStyleBackColor = true;
            this.btnReporting.Click += new System.EventHandler(this.btnReporting_Click);
            // 
            // pnlBorrowingSubMenu
            // 
            this.pnlBorrowingSubMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(60)))), ((int)(((byte)(97)))));
            this.pnlBorrowingSubMenu.Controls.Add(this.btnReturnBook);
            this.pnlBorrowingSubMenu.Controls.Add(this.btnIssueBook);
            this.pnlBorrowingSubMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBorrowingSubMenu.Location = new System.Drawing.Point(0, 410);
            this.pnlBorrowingSubMenu.Name = "pnlBorrowingSubMenu";
            this.pnlBorrowingSubMenu.Size = new System.Drawing.Size(250, 90);
            this.pnlBorrowingSubMenu.TabIndex = 7;
            this.pnlBorrowingSubMenu.Visible = false;
            // 
            // btnReturnBook
            // 
            this.btnReturnBook.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnReturnBook.FlatAppearance.BorderSize = 0;
            this.btnReturnBook.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReturnBook.ForeColor = System.Drawing.Color.LightGray;
            this.btnReturnBook.Location = new System.Drawing.Point(0, 40);
            this.btnReturnBook.Name = "btnReturnBook";
            this.btnReturnBook.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
            this.btnReturnBook.Size = new System.Drawing.Size(250, 40);
            this.btnReturnBook.TabIndex = 1;
            this.btnReturnBook.Text = "Return Book";
            this.btnReturnBook.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReturnBook.UseVisualStyleBackColor = true;
            this.btnReturnBook.Click += new System.EventHandler(this.btnReturnBook_Click);
            // 
            // btnIssueBook
            // 
            this.btnIssueBook.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnIssueBook.FlatAppearance.BorderSize = 0;
            this.btnIssueBook.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIssueBook.ForeColor = System.Drawing.Color.LightGray;
            this.btnIssueBook.Location = new System.Drawing.Point(0, 0);
            this.btnIssueBook.Name = "btnIssueBook";
            this.btnIssueBook.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
            this.btnIssueBook.Size = new System.Drawing.Size(250, 40);
            this.btnIssueBook.TabIndex = 0;
            this.btnIssueBook.Text = "Issue Book";
            this.btnIssueBook.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnIssueBook.UseVisualStyleBackColor = true;
            this.btnIssueBook.Click += new System.EventHandler(this.btnIssueBook_Click);
            // 
            // btnBorrowing
            // 
            this.btnBorrowing.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnBorrowing.FlatAppearance.BorderSize = 0;
            this.btnBorrowing.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBorrowing.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBorrowing.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnBorrowing.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBorrowing.Location = new System.Drawing.Point(0, 365);
            this.btnBorrowing.Name = "btnBorrowing";
            this.btnBorrowing.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnBorrowing.Size = new System.Drawing.Size(250, 45);
            this.btnBorrowing.TabIndex = 6;
            this.btnBorrowing.Text = "  Borrowing";
            this.btnBorrowing.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBorrowing.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnBorrowing.UseVisualStyleBackColor = true;
            this.btnBorrowing.Click += new System.EventHandler(this.btnBorrowing_Click);
            // 
            // pnlStudentsSubMenu
            // 
            this.pnlStudentsSubMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(60)))), ((int)(((byte)(97)))));
            this.pnlStudentsSubMenu.Controls.Add(this.btnViewStudents);
            this.pnlStudentsSubMenu.Controls.Add(this.btnRegisterStudent);
            this.pnlStudentsSubMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStudentsSubMenu.Location = new System.Drawing.Point(0, 275);
            this.pnlStudentsSubMenu.Name = "pnlStudentsSubMenu";
            this.pnlStudentsSubMenu.Size = new System.Drawing.Size(250, 90);
            this.pnlStudentsSubMenu.TabIndex = 5;
            this.pnlStudentsSubMenu.Visible = false;
            // 
            // btnViewStudents
            // 
            this.btnViewStudents.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnViewStudents.FlatAppearance.BorderSize = 0;
            this.btnViewStudents.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewStudents.ForeColor = System.Drawing.Color.LightGray;
            this.btnViewStudents.Location = new System.Drawing.Point(0, 40);
            this.btnViewStudents.Name = "btnViewStudents";
            this.btnViewStudents.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
            this.btnViewStudents.Size = new System.Drawing.Size(250, 40);
            this.btnViewStudents.TabIndex = 1;
            this.btnViewStudents.Text = "View Students";
            this.btnViewStudents.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnViewStudents.UseVisualStyleBackColor = true;
            this.btnViewStudents.Click += new System.EventHandler(this.btnViewStudents_Click);
            // 
            // btnRegisterStudent
            // 
            this.btnRegisterStudent.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnRegisterStudent.FlatAppearance.BorderSize = 0;
            this.btnRegisterStudent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegisterStudent.ForeColor = System.Drawing.Color.LightGray;
            this.btnRegisterStudent.Location = new System.Drawing.Point(0, 0);
            this.btnRegisterStudent.Name = "btnRegisterStudent";
            this.btnRegisterStudent.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
            this.btnRegisterStudent.Size = new System.Drawing.Size(250, 40);
            this.btnRegisterStudent.TabIndex = 0;
            this.btnRegisterStudent.Text = "Register Student";
            this.btnRegisterStudent.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRegisterStudent.UseVisualStyleBackColor = true;
            this.btnRegisterStudent.Click += new System.EventHandler(this.btnRegisterStudent_Click);
            // 
            // btnStudents
            // 
            this.btnStudents.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnStudents.FlatAppearance.BorderSize = 0;
            this.btnStudents.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStudents.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStudents.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnStudents.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStudents.Location = new System.Drawing.Point(0, 230);
            this.btnStudents.Name = "btnStudents";
            this.btnStudents.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnStudents.Size = new System.Drawing.Size(250, 45);
            this.btnStudents.TabIndex = 4;
            this.btnStudents.Text = "  Students";
            this.btnStudents.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStudents.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnStudents.UseVisualStyleBackColor = true;
            this.btnStudents.Click += new System.EventHandler(this.btnStudents_Click);
            // 
            // pnlBooksSubMenu
            // 
            this.pnlBooksSubMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(60)))), ((int)(((byte)(97)))));
            this.pnlBooksSubMenu.Controls.Add(this.btnViewBooks);
            this.pnlBooksSubMenu.Controls.Add(this.btnAddBook);
            this.pnlBooksSubMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBooksSubMenu.Location = new System.Drawing.Point(0, 140);
            this.pnlBooksSubMenu.Name = "pnlBooksSubMenu";
            this.pnlBooksSubMenu.Size = new System.Drawing.Size(250, 90);
            this.pnlBooksSubMenu.TabIndex = 3;
            this.pnlBooksSubMenu.Visible = false;
            // 
            // btnViewBooks
            // 
            this.btnViewBooks.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnViewBooks.FlatAppearance.BorderSize = 0;
            this.btnViewBooks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewBooks.ForeColor = System.Drawing.Color.LightGray;
            this.btnViewBooks.Location = new System.Drawing.Point(0, 40);
            this.btnViewBooks.Name = "btnViewBooks";
            this.btnViewBooks.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
            this.btnViewBooks.Size = new System.Drawing.Size(250, 40);
            this.btnViewBooks.TabIndex = 1;
            this.btnViewBooks.Text = "View Books";
            this.btnViewBooks.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnViewBooks.UseVisualStyleBackColor = true;
            this.btnViewBooks.Click += new System.EventHandler(this.btnViewBooks_Click);
            // 
            // btnAddBook
            // 
            this.btnAddBook.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAddBook.FlatAppearance.BorderSize = 0;
            this.btnAddBook.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddBook.ForeColor = System.Drawing.Color.LightGray;
            this.btnAddBook.Location = new System.Drawing.Point(0, 0);
            this.btnAddBook.Name = "btnAddBook";
            this.btnAddBook.Padding = new System.Windows.Forms.Padding(35, 0, 0, 0);
            this.btnAddBook.Size = new System.Drawing.Size(250, 40);
            this.btnAddBook.TabIndex = 0;
            this.btnAddBook.Text = "Add New Book";
            this.btnAddBook.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAddBook.UseVisualStyleBackColor = true;
            this.btnAddBook.Click += new System.EventHandler(this.btnAddBook_Click);
            // 
            // btnBooks
            // 
            this.btnBooks.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnBooks.FlatAppearance.BorderSize = 0;
            this.btnBooks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBooks.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBooks.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnBooks.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBooks.Location = new System.Drawing.Point(0, 95);
            this.btnBooks.Name = "btnBooks";
            this.btnBooks.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnBooks.Size = new System.Drawing.Size(250, 45);
            this.btnBooks.TabIndex = 2;
            this.btnBooks.Text = "  Books";
            this.btnBooks.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBooks.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnBooks.UseVisualStyleBackColor = true;
            this.btnBooks.Click += new System.EventHandler(this.btnBooks_Click);
            // 
            // pnlLogo
            // 
            this.pnlLogo.Controls.Add(this.lblAppName);
            this.pnlLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLogo.Location = new System.Drawing.Point(0, 0);
            this.pnlLogo.Name = "pnlLogo";
            this.pnlLogo.Size = new System.Drawing.Size(250, 95);
            this.pnlLogo.TabIndex = 1;
            // 
            // lblAppName
            // 
            this.lblAppName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAppName.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAppName.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblAppName.Location = new System.Drawing.Point(0, 0);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Size = new System.Drawing.Size(250, 95);
            this.lblAppName.TabIndex = 0;
            this.lblAppName.Text = "Library System";
            this.lblAppName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(250, 40);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1000, 728);
            this.pnlContent.TabIndex = 2;
            // 
            // pnlTitleBar
            // 
            this.pnlTitleBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(35)))), ((int)(((byte)(70)))));
            this.pnlTitleBar.Controls.Add(this.btnClose);
            this.pnlTitleBar.Controls.Add(this.lblCurrentFormTitle);
            this.pnlTitleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitleBar.Location = new System.Drawing.Point(250, 0);
            this.pnlTitleBar.Name = "pnlTitleBar";
            this.pnlTitleBar.Size = new System.Drawing.Size(1000, 40);
            this.pnlTitleBar.TabIndex = 1;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(960, 0);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(40, 40);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "X";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblCurrentFormTitle
            // 
            this.lblCurrentFormTitle.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblCurrentFormTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentFormTitle.ForeColor = System.Drawing.Color.White;
            this.lblCurrentFormTitle.Location = new System.Drawing.Point(0, 0);
            this.lblCurrentFormTitle.Name = "lblCurrentFormTitle";
            this.lblCurrentFormTitle.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblCurrentFormTitle.Size = new System.Drawing.Size(300, 40);
            this.lblCurrentFormTitle.TabIndex = 0;
            this.lblCurrentFormTitle.Text = "HOME";
            this.lblCurrentFormTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // frmMainDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1250, 768);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlTitleBar);
            this.Controls.Add(this.pnlSideMenu);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MinimumSize = new System.Drawing.Size(800, 600);
            this.Name = "frmMainDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmMainDashboard";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            
            this.pnlSideMenu.ResumeLayout(false);
            this.pnlSystemAdminSubMenu.ResumeLayout(false);
            this.pnlReportingSubMenu.ResumeLayout(false);
            this.pnlBorrowingSubMenu.ResumeLayout(false);
            this.pnlStudentsSubMenu.ResumeLayout(false);
            this.pnlBooksSubMenu.ResumeLayout(false);
            this.pnlLogo.ResumeLayout(false);
            this.pnlTitleBar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

    

        #endregion

        private System.Windows.Forms.Panel pnlSideMenu;
        private System.Windows.Forms.Panel pnlLogo;
        private System.Windows.Forms.Button btnBooks;
        private System.Windows.Forms.Panel pnlBooksSubMenu;
        private System.Windows.Forms.Button btnViewBooks;
        private System.Windows.Forms.Button btnAddBook;
        private System.Windows.Forms.Panel pnlSystemAdminSubMenu;
        private System.Windows.Forms.Button btnManageUsers;
        private System.Windows.Forms.Button btnSystemAdmin;
        private System.Windows.Forms.Panel pnlReportingSubMenu;
        private System.Windows.Forms.Button btnMostBorrowed;
        private System.Windows.Forms.Button btnOverdueBooks;
        private System.Windows.Forms.Button btnReporting;
        private System.Windows.Forms.Panel pnlBorrowingSubMenu;
        private System.Windows.Forms.Button btnReturnBook;
        private System.Windows.Forms.Button btnIssueBook;
        private System.Windows.Forms.Button btnBorrowing;
        private System.Windows.Forms.Panel pnlStudentsSubMenu;
        private System.Windows.Forms.Button btnViewStudents;
        private System.Windows.Forms.Button btnRegisterStudent;
        private System.Windows.Forms.Button btnStudents;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.Panel pnlTitleBar;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblCurrentFormTitle;
    }
}
