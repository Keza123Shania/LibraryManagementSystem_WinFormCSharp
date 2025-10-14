using System;
using System.Windows.Forms;
using LibraryManagementSystem.Controllers;

namespace LibraryManagementSystem.Views.Forms
{
    public partial class frmReturnBook : BaseContentForm
    {
        private readonly BorrowingController _borrowingController;
        private int? _selectedBorrowId = null;

        public frmReturnBook()
        {
            InitializeComponent();
            _borrowingController = new BorrowingController();
            this.Load += new System.EventHandler(this.frmReturnBook_Load);
        }

        private void frmReturnBook_Load(object sender, EventArgs e)
        {
            LoadActiveBorrows();
            this.dgvActiveBorrows.SelectionChanged += new System.EventHandler(this.dgvActiveBorrows_SelectionChanged);
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);
        }

        private void LoadActiveBorrows()
        {
            try
            {
                dgvActiveBorrows.DataSource = _borrowingController.GetAllActiveBorrows();
                if (dgvActiveBorrows.Columns.Contains("BorrowID"))
                {
                    dgvActiveBorrows.Columns["BorrowID"].Visible = false;
                }
                dgvActiveBorrows.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load borrowing records: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvActiveBorrows_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvActiveBorrows.SelectedRows.Count > 0)
            {
                _selectedBorrowId = Convert.ToInt32(dgvActiveBorrows.SelectedRows[0].Cells["RecordID"].Value);
                string bookTitle = dgvActiveBorrows.SelectedRows[0].Cells["BookTitle"].Value.ToString();
                lblSelectedInfo.Text = $"Selected: {bookTitle}";
                btnReturn.Enabled = true;
            }
            else
            {
                _selectedBorrowId = null;
                lblSelectedInfo.Text = "Please select a record to return.";
                btnReturn.Enabled = false;
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (_selectedBorrowId == null)
            {
                MessageBox.Show("No record selected.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show("Are you sure you want to mark this book as returned?", "Confirm Return", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmResult == DialogResult.Yes)
            {
                bool success = _borrowingController.ReturnBook(_selectedBorrowId.Value, out string message);
                MessageBox.Show(message, success ? "Success" : "Error", MessageBoxButtons.OK, success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                if (success)
                {
                    LoadActiveBorrows(); // Refresh the list
                }
            }
        }
    }
}
