using System;
using System.Windows.Forms;
using LibraryManagementSystem.Controllers;

namespace LibraryManagementSystem.Views.Forms
{
    public partial class frmMyBorrowedBooks : BaseContentForm
    {
        private readonly BorrowingController _borrowingController;
        private readonly int _studentId;

        public frmMyBorrowedBooks(int studentId)
        {
            InitializeComponent();
            _borrowingController = new BorrowingController();
            _studentId = studentId; // Store the logged-in student's ID
            this.Load += new System.EventHandler(this.frmMyBorrowedBooks_Load);
        }

        private void frmMyBorrowedBooks_Load(object sender, EventArgs e)
        {
            try
            {
                // Call the controller to get this specific student's history
                dgvMyBorrows.DataSource = _borrowingController.GetStudentBorrowingHistory(_studentId);
                if (dgvMyBorrows.Columns.Contains("BorrowID"))
                {
                    dgvMyBorrows.Columns["BorrowID"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load your borrowing history: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
