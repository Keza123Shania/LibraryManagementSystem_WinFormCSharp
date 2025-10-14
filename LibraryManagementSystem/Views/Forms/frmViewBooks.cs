using System;
using System.Windows.Forms;
using LibraryManagementSystem.Controllers;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Views.Forms
{
    public partial class frmViewBooks : BaseContentForm
    {
        private readonly BookController _bookController;
        // Store the full selected book object to preserve data from fields not on the form
        private Book _selectedBook = null;

        public frmViewBooks()
        {
            InitializeComponent();
            _bookController = new BookController();
            this.Load += new System.EventHandler(this.frmViewBooks_Load);
        }

        private void frmViewBooks_Load(object sender, EventArgs e)
        {
            // Wrapping in a try-catch provides better error feedback if the database is unavailable.
            try
            {
                LoadBooks();
                // Attach event handlers to match your designer file
                this.btnSaveChanges.Click += new System.EventHandler(this.btnSaveChanges_Click);
                this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
                this.dgvBooks.SelectionChanged += new System.EventHandler(this.dgvBooks_SelectionChanged);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load book data. Please check your database connection.\n\nError: {ex.Message}", "Data Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadBooks()
        {
            dgvBooks.DataSource = _bookController.GetAllBooks();
            dgvBooks.Columns["BookID"].Visible = false;
            dgvBooks.Columns["ISBN"].Visible = false;
            dgvBooks.Columns["PublishedDate"].Visible = false;
            ClearForm();
        }

        private void dgvBooks_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvBooks.SelectedRows[0];
                // Store the entire book object
                _selectedBook = (Book)selectedRow.DataBoundItem;

                // Populate the textboxes using the correct names from your designer
                txtBookTitle.Text = _selectedBook.Title;
                txtAuthor.Text = _selectedBook.Author;
                txtISBN.Text = _selectedBook.ISBN;
                txtGenre.Text = _selectedBook.Genre;
                // Your designer uses a TextBox, so we convert the number to a string
                txtAvailableCopies.Text = _selectedBook.AvailableQuantity.ToString();
            }
        }

        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            if (_selectedBook == null)
            {
                MessageBox.Show("Please select a book to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate that the available copies is a valid number
            if (!int.TryParse(txtAvailableCopies.Text, out int availableQuantity))
            {
                MessageBox.Show("Available Copies must be a valid number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool success = _bookController.UpdateBook(
                _selectedBook.BookID,
                txtBookTitle.Text.Trim(),
                txtAuthor.Text.Trim(),
                txtISBN.Text.Trim(),
                _selectedBook.PublishedDate, // Use the original date since there's no editor for it
                txtGenre.Text.Trim(),
                _selectedBook.Quantity,      // Use the original total quantity
                availableQuantity,
                out string message
            );

            MessageBox.Show(message, success ? "Success" : "Error", MessageBoxButtons.OK, success ? MessageBoxIcon.Information : MessageBoxIcon.Error);

            if (success)
            {
                LoadBooks();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedBook == null)
            {
                MessageBox.Show("Please select a book to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show("Are you sure you want to delete this book?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmResult == DialogResult.Yes)
            {
                bool success = _bookController.DeleteBook(_selectedBook.BookID, out string message);
                MessageBox.Show(message, success ? "Success" : "Error", MessageBoxButtons.OK, success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                if (success)
                {
                    LoadBooks();
                }
            }
        }

        private void ClearForm()
        {
            _selectedBook = null;
            txtBookTitle.Clear();
            txtAuthor.Clear();
            txtISBN.Clear();
            txtGenre.Clear();
            txtAvailableCopies.Clear();
            dgvBooks.ClearSelection();
        }
    }
}

