using System;
using System.Data;
using System.Windows.Forms;
using LibraryManagementSystem.Controllers;

namespace LibraryManagementSystem.Views.Forms
{
    public partial class frmManageUsers : BaseContentForm
    {
        private readonly AdminController _adminController;
        private int? _selectedUserId = null;

        public frmManageUsers()
        {
            InitializeComponent();
            _adminController = new AdminController();
            this.Load += new System.EventHandler(this.frmManageUsers_Load);
        }

        private void frmManageUsers_Load(object sender, EventArgs e)
        {
            LoadRoles();
            LoadStaffUsers();
            SetupDataGridView();
            WireUpEvents();
            ClearForm(); // Start with a clean slate
        }

        private void LoadRoles()
        {
            DataTable rolesTable = _adminController.GetAllRoles();
            // Optional: Filter out the 'Student' role for this form
            DataView dv = new DataView(rolesTable)
            {
                RowFilter = "RoleName <> 'Student'"
            };
            cmbRole.DataSource = dv;
            cmbRole.DisplayMember = "RoleName";
            cmbRole.ValueMember = "RoleID";
        }

        private void LoadStaffUsers()
        {
            dgvUsers.DataSource = _adminController.GetStaffUsers();
        }

        private void SetupDataGridView()
        {
            dgvUsers.ReadOnly = true;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (dgvUsers.Columns["UserID"] != null) dgvUsers.Columns["UserID"].Visible = false;
            if (dgvUsers.Columns["RoleID"] != null) dgvUsers.Columns["RoleID"].Visible = false;
        }

        private void WireUpEvents()
        {
            this.dgvUsers.SelectionChanged += new System.EventHandler(this.dgvUsers_SelectionChanged);
            this.btnAddNew.Click += new System.EventHandler(this.btnAddNew_Click);
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
        }

        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvUsers.SelectedRows[0];
                _selectedUserId = Convert.ToInt32(selectedRow.Cells["UserID"].Value);

                txtUsername.Text = selectedRow.Cells["Username"].Value.ToString();
                txtFullName.Text = selectedRow.Cells["FullName"].Value.ToString();
                txtEmail.Text = selectedRow.Cells["Email"].Value.ToString();
                cmbRole.SelectedValue = selectedRow.Cells["RoleID"].Value;

                txtPassword.Clear();
                lblPasswordInfo.Visible = true; // Show "leave blank" message
                btnAddNew.Enabled = false; // Cannot add when one is selected
            }
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            if (cmbRole.SelectedValue == null)
            {
                MessageBox.Show("Please select a role for the new user.", "Role Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("A password is required to create a new user.", "Password Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int roleId = (int)cmbRole.SelectedValue;

            var (isSuccess, message) = _adminController.CreateStaffUser(
                txtUsername.Text.Trim(),
                txtPassword.Text,
                txtFullName.Text.Trim(),
                txtEmail.Text.Trim(),
                roleId
            );

            MessageBox.Show(message, isSuccess ? "Success" : "Error", MessageBoxButtons.OK, isSuccess ? MessageBoxIcon.Information : MessageBoxIcon.Error);

            if (isSuccess)
            {
                LoadStaffUsers();
                ClearForm();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedUserId == null)
            {
                MessageBox.Show("Please select a user from the list to update.", "No User Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbRole.SelectedValue == null)
            {
                MessageBox.Show("Please select a role.", "Role Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int roleId = (int)cmbRole.SelectedValue;

            var (isSuccess, message) = _adminController.UpdateUser(
                _selectedUserId.Value,
                txtUsername.Text.Trim(),
                txtFullName.Text.Trim(),
                txtEmail.Text.Trim(),
                roleId,
                txtPassword.Text // Pass the password field (can be empty)
            );
            MessageBox.Show(message, isSuccess ? "Success" : "Error", MessageBoxButtons.OK, isSuccess ? MessageBoxIcon.Information : MessageBoxIcon.Error);

            if (isSuccess)
            {
                LoadStaffUsers();
                ClearForm();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedUserId == null)
            {
                MessageBox.Show("Please select a user from the list to delete.", "No User Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show("Are you sure you want to delete this staff account? This action cannot be undone.", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmResult == DialogResult.Yes)
            {
                var (isSuccess, message) = _adminController.DeleteUser(_selectedUserId.Value);
                MessageBox.Show(message, isSuccess ? "Success" : "Error", MessageBoxButtons.OK, isSuccess ? MessageBoxIcon.Information : MessageBoxIcon.Error);

                if (isSuccess)
                {
                    LoadStaffUsers();
                    ClearForm();
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            dgvUsers.ClearSelection();
            txtUsername.Clear();
            txtPassword.Clear();
            txtFullName.Clear();
            txtEmail.Clear();
            cmbRole.SelectedIndex = -1;
            _selectedUserId = null;
            lblPasswordInfo.Visible = false; // Hide "leave blank" message
            btnAddNew.Enabled = true; // Re-enable add button
        }
    }
}

