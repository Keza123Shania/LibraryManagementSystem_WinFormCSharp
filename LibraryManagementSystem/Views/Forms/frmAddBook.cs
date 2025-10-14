using System;
using System.Windows.Forms;
using LibraryManagementSystem.Controllers;

namespace LibraryManagementSystem.Views.Forms
{
    public partial class frmAddBook : Form // Changed from BaseContentForm to allow it to be a Dialog
    {
        private readonly BookController _bookController;
        // Event to notify the parent form to refresh its data
        public event EventHandler BookAdded;

        public frmAddBook()
        {
            InitializeComponent();
            _bookController = new BookController();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bool success = _bookController.AddBook(
                txtTitle.Text.Trim(),
                txtAuthor.Text.Trim(),
                txtISBN.Text.Trim(),
                dtpPublishedDate.Value,
                txtGenre.Text.Trim(),
                (int)nudQuantity.Value,
                out string message
            );

            MessageBox.Show(message, success ? "Success" : "Error", MessageBoxButtons.OK, success ? MessageBoxIcon.Information : MessageBoxIcon.Error);

            if (success)
            {
                // Trigger the event so the main grid refreshes
                BookAdded?.Invoke(this, EventArgs.Empty);
                this.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

