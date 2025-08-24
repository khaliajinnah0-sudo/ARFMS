using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ARFMSMANAGER
{
    public partial class UserManagementForm : Form
    {
        public UserManagementForm()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void UserManagementForm_Load(object sender, EventArgs e)
        {
            dgvUsers.ColumnCount = 4;
            dgvUsers.Columns[0].Name = "Full Name";
            dgvUsers.Columns[1].Name = "Email";
            dgvUsers.Columns[2].Name = "Password";
            dgvUsers.Columns[3].Name = "Role";
            cboRole.SelectedIndex = 0;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtFullName.Text == "" || txtEmail.Text == "" || txtPassword.Text == "" || cboRole.Text == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            dgvUsers.Rows.Add(txtFullName.Text, txtEmail.Text, txtPassword.Text, cboRole.Text);
            ClearFields();
        }
        private void ClearFields()
        {
            txtFullName.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";
            cboRole.SelectedIndex = 0;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvUsers.SelectedRows[0];
                row.Cells[0].Value = txtFullName.Text;
                row.Cells[1].Value = txtEmail.Text;
                row.Cells[2].Value = txtPassword.Text;
                row.Cells[3].Value = cboRole.Text;
                ClearFields();
            }
            else
            {
                MessageBox.Show("Please select a row to edit.");
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count > 0)
            {
                dgvUsers.Rows.RemoveAt(dgvUsers.SelectedRows[0].Index);
                ClearFields();
            }
            else
            {
                MessageBox.Show("Please select a row to delete.");
            }

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();

        }

        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count > 0)
{
    DataGridViewRow row = dgvUsers.SelectedRows[0];
    txtFullName.Text = row.Cells[0].Value?.ToString();
    txtEmail.Text = row.Cells[1].Value?.ToString();
    txtPassword.Text = row.Cells[2].Value?.ToString();
    cboRole.Text = row.Cells[3].Value?.ToString();
}
        }
    }
}
