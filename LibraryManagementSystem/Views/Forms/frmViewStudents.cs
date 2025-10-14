using System;
using System.Data;
using System.Windows.Forms;
using LibraryManagementSystem.Controllers;

namespace LibraryManagementSystem.Views.Forms
{
    public partial class frmViewStudents : BaseContentForm
    {
        private readonly StudentController _studentController;
        private int? _selectedUserId = null;

        public frmViewStudents()
        {
            InitializeComponent();
            _studentController = new StudentController();
            this.Load += new System.EventHandler(this.frmViewStudents_Load);
        }

        private void frmViewStudents_Load(object sender, EventArgs e)
        {
            // We wrap the data loading in a try-catch block to show any potential errors.
            try
            {
                LoadStudents();
                // Manually attach event handlers to match your designer file
                this.btnSaveChanges.Click += new System.EventHandler(this.btnSaveChanges_Click);
                this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
                this.dgvStudents.SelectionChanged += new System.EventHandler(this.dgvStudents_SelectionChanged);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load student data. Please check your database connection.\n\nError: {ex.Message}", "Data Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStudents()
        {
            dgvStudents.DataSource = _studentController.GetAllStudents();
            if (dgvStudents.Columns.Contains("UserID"))
            {
                dgvStudents.Columns["UserID"].Visible = false; // Hide ID
            }
            ClearForm();
        }

        private void dgvStudents_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvStudents.SelectedRows[0];
                _selectedUserId = Convert.ToInt32(selectedRow.Cells["UserID"].Value);
                txtUsername.Text = selectedRow.Cells["Username"].Value.ToString();
                txtFullName.Text = selectedRow.Cells["FullName"].Value.ToString();
                txtEmail.Text = selectedRow.Cells["Email"].Value.ToString();
            }
        }

        // Renamed from btnUpdate_Click to match your designer
        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            if (_selectedUserId == null)
            {
                MessageBox.Show("Please select a student to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool success = _studentController.UpdateStudent(
                _selectedUserId.Value,
                txtUsername.Text.Trim(),
                txtFullName.Text.Trim(),
                txtEmail.Text.Trim(),
                out string message
            );

            MessageBox.Show(message, success ? "Success" : "Error", MessageBoxButtons.OK, success ? MessageBoxIcon.Information : MessageBoxIcon.Error);

            if (success)
            {
                LoadStudents();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedUserId == null)
            {
                MessageBox.Show("Please select a student to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show("Are you sure you want to delete this student?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmResult == DialogResult.Yes)
            {
                bool success = _studentController.DeleteStudent(_selectedUserId.Value, out string message);
                MessageBox.Show(message, success ? "Success" : "Error", MessageBoxButtons.OK, success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                if (success)
                {
                    LoadStudents();
                }
            }
        }

        // This method is now implicitly used. If you add a "Clear" button, you can wire it up.
        private void ClearForm()
        {
            _selectedUserId = null;
            txtUsername.Clear();
            txtFullName.Clear();
            txtEmail.Clear();
            dgvStudents.ClearSelection();
        }
    }
}

