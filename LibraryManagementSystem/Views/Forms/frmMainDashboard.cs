using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryManagementSystem.Views.Forms;

// Note: The namespace is corrected to 'Views' to match the project's MVC structure.
namespace LibraryManagementSystem
{
    public partial class frmMainDashboard : Form
    {
        private Button _currentButton;
        private Form _activeForm;
        private readonly int _currentUserId;
        private readonly int _currentUserRoleId;

        public frmMainDashboard(int userId, int roleId)
        {
            InitializeComponent();
            _currentUserId = userId;
            _currentUserRoleId = roleId;
            CustomizeDesign();
            ApplyRoleBasedAccess();
            this.Text = string.Empty;
            this.ControlBox = false;
        }

        private void CustomizeDesign()
        {
            pnlBooksSubMenu.Visible = false;
            pnlStudentsSubMenu.Visible = false;
            pnlBorrowingSubMenu.Visible = false;
            pnlReportingSubMenu.Visible = false;
        }

        private void ApplyRoleBasedAccess()
        {
            // Hide all functional buttons by default
            btnBooks.Visible = false;
            btnStudents.Visible = false;
            btnBorrowing.Visible = false;
            btnReporting.Visible = false;
            btnSystemAdmin.Visible = false;

            // Configure UI based on the user's role
            if (_currentUserRoleId == 1) // Admin
            {
                btnBooks.Visible = true;
                btnStudents.Visible = true;
                btnBorrowing.Visible = true;
                btnReporting.Visible = true;
                btnSystemAdmin.Visible = true;
                btnRegisterStudent.Visible = true;
            }
            else if (_currentUserRoleId == 2) // Librarian
            {
                btnBooks.Visible = true;
                btnStudents.Visible = true;
                btnBorrowing.Visible = true;
                btnReporting.Visible = true;
                btnRegisterStudent.Visible = false; // This is now an Admin task
            }
            else if (_currentUserRoleId == 3) // Student
            {
                btnBooks.Visible = true;
                btnViewBooks.Text = "Search Books";
                btnAddBook.Visible = false;

                // Dynamically create and add the "My Borrows" button for the student
                Button btnMyBorrows = new Button
                {
                    Dock = DockStyle.Top,
                    FlatAppearance = { BorderSize = 0 },
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = Color.Gainsboro,
                    Image = btnBorrowing.Image, // Reuse icon
                    ImageAlign = ContentAlignment.MiddleLeft,
                    Name = "btnMyBorrows",
                    Padding = new Padding(10, 0, 0, 0),
                    Size = new Size(250, 45),
                    Text = @"  My Borrowed Books",
                    TextAlign = ContentAlignment.MiddleLeft,
                    TextImageRelation = TextImageRelation.ImageBeforeText,
                    UseVisualStyleBackColor = true
                };
                btnMyBorrows.Click += (sender, e) => {
                    OpenChildForm(new frmMyBorrowedBooks(_currentUserId));
                    ActivateButton(sender as Button);
                };
                pnlSideMenu.Controls.Add(btnMyBorrows);
                btnMyBorrows.BringToFront();
            }
        }

        private void ActivateButton(Button senderBtn)
        {
            if (senderBtn != null)
            {
                if (_currentButton != senderBtn)
                {
                    DisableButton();
                    Color color = Color.FromArgb(51, 51, 76); // Default highlight
                    _currentButton = senderBtn;
                    _currentButton.BackColor = color;
                    _currentButton.ForeColor = Color.White;
                    _currentButton.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
                }
            }
        }

        private void DisableButton()
        {
            foreach (Control previousBtn in pnlSideMenu.Controls)
            {
                if (previousBtn.GetType() == typeof(Button))
                {
                    previousBtn.BackColor = Color.FromArgb(29, 41, 81);
                    previousBtn.ForeColor = Color.Gainsboro;
                    previousBtn.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
                }
            }
        }

        private void ToggleSubMenu(Panel subMenu)
        {
            if (subMenu.Visible == false)
            {
                // Hide any other open submenus first
                HideSubMenu();
                subMenu.Visible = true;
            }
            else
            {
                subMenu.Visible = false;
            }
        }

        private void HideSubMenu()
        {
            if (pnlBooksSubMenu.Visible) pnlBooksSubMenu.Visible = false;
            if (pnlStudentsSubMenu.Visible) pnlStudentsSubMenu.Visible = false;
            if (pnlBorrowingSubMenu.Visible) pnlBorrowingSubMenu.Visible = false;
            if (pnlReportingSubMenu.Visible) pnlReportingSubMenu.Visible = false;
        }

        private void OpenChildForm(Form childForm)
        {
            _activeForm?.Close();
            _activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(childForm);
            pnlContent.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
            lblCurrentFormTitle.Text = childForm.Text.ToUpper();
        }

        // --- Event Handlers for Parent Menu Buttons ---
        private void btnBooks_Click(object sender, EventArgs e)
        {
            ToggleSubMenu(pnlBooksSubMenu);
            ActivateButton(sender as Button);
        }

        private void btnStudents_Click(object sender, EventArgs e)
        {
            ToggleSubMenu(pnlStudentsSubMenu);
            ActivateButton(sender as Button);
        }

        private void btnBorrowing_Click(object sender, EventArgs e)
        {
            ToggleSubMenu(pnlBorrowingSubMenu);
            ActivateButton(sender as Button);
        }

        private void btnReporting_Click(object sender, EventArgs e)
        {
            ToggleSubMenu(pnlReportingSubMenu);
            ActivateButton(sender as Button);
        }

        private void btnSystemAdmin_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmManageUsers());
            ActivateButton(sender as Button);
            HideSubMenu();
        }

        // --- Event Handlers for Sub-Menu Buttons ---
        private void btnAddBook_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmAddBook());
            // No need to call ActivateButton here, parent is already active
        }

        private void btnViewBooks_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmViewBooks());
        }

        private void btnRegisterStudent_Click(object sender, EventArgs e)
        {
            // This button is now only for Admins to access the main user management panel
            OpenChildForm(new frmManageUsers());
        }

        private void btnViewStudents_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmViewStudents());
        }

        private void btnIssueBook_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmIssueBook());
        }

        private void btnReturnBook_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmReturnBook());
        }

        private void btnOverdueBooks_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This reporting feature is not yet implemented.", "Under Construction", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnMostBorrowed_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This reporting feature is not yet implemented.", "Under Construction", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // --- Event Handlers for Title Bar ---
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

