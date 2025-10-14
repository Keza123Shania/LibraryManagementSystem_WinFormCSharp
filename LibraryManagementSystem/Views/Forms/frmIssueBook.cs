using System;
using System.Windows.Forms;
using LibraryManagementSystem.Controllers;

namespace LibraryManagementSystem.Views.Forms
{
    public partial class frmIssueBook : BaseContentForm
    {
        private readonly BookController _bookController;
        private readonly StudentController _studentController;
        private readonly BorrowingController _borrowingController;

        public frmIssueBook()
        {
            InitializeComponent();
            _bookController = new BookController();
            _studentController = new StudentController();
            _borrowingController = new BorrowingController();
            this.Load += new System.EventHandler(this.frmIssueBook_Load);
        }

        private void frmIssueBook_Load(object sender, EventArgs e)
        {
            LoadBooks();
            LoadStudents();
            this.btnIssue.Click += new System.EventHandler(this.btnIssue_Click);
            // Set default due date to two weeks from today
            dtpDueDate.Value = DateTime.Now.AddDays(14);
        }

        private void LoadBooks()
        {
            try
            {
                cmbBook.DataSource = _bookController.GetAllBooks();
                cmbBook.DisplayMember = "Title"; // Show the book title
                cmbBook.ValueMember = "BookID";   // Use the BookID as the actual value
                cmbBook.SelectedIndex = -1; // No book selected by default
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load books: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStudents()
        {
            try
            {
                cmbStudent.DataSource = _studentController.GetAllStudents();
                cmbStudent.DisplayMember = "FullName"; // Show the student's name
                cmbStudent.ValueMember = "UserID";     // Use the UserID as the actual value
                cmbStudent.SelectedIndex = -1; // No student selected by default
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load students: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            if (cmbBook.SelectedValue == null || cmbStudent.SelectedValue == null)
            {
                MessageBox.Show("Please select both a book and a student.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int bookId = (int)cmbBook.SelectedValue;
            int studentId = (int)cmbStudent.SelectedValue;
            DateTime dueDate = dtpDueDate.Value;

            bool success = _borrowingController.IssueBook(bookId, studentId, dueDate, out string message);

            MessageBox.Show(message, success ? "Success" : "Error", MessageBoxButtons.OK, success ? MessageBoxIcon.Information : MessageBoxIcon.Error);

            if (success)
            {
                // Clear selections after successful issue
                cmbBook.SelectedIndex = -1;
                cmbStudent.SelectedIndex = -1;
                dtpDueDate.Value = DateTime.Now.AddDays(14);
            }
        }
    }
}

