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
    public partial class FacilityManagementForm : Form
    {
        public FacilityManagementForm()
        {
            InitializeComponent();
        }

        private void FacilityManagementForm_Load(object sender, EventArgs e)
        {
             
        
            dgvFacilities.ColumnCount = 3;
            dgvFacilities.Columns[0].Name = "Facility Name";
            dgvFacilities.Columns[1].Name = "Type";
            dgvFacilities.Columns[2].Name = "Description";
            cboFacilityType.SelectedIndex = 0;
        }

        private void ClearFields()
        {
            txtFacilityName.Text = "";
            cboFacilityType.SelectedIndex = 0;
            txtDescription.Text = "";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtFacilityName.Text == "" || cboFacilityType.Text == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            dgvFacilities.Rows.Add(txtFacilityName.Text, cboFacilityType.Text, txtDescription.Text);
            ClearFields();

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvFacilities.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvFacilities.SelectedRows[0];
                row.Cells[0].Value = txtFacilityName.Text;
                row.Cells[1].Value = cboFacilityType.Text;
                row.Cells[2].Value = txtDescription.Text;
                ClearFields();
            }
            else
            {
                MessageBox.Show("Please select a row to edit.");
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvFacilities.SelectedRows.Count > 0)
            {
                dgvFacilities.Rows.RemoveAt(dgvFacilities.SelectedRows[0].Index);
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

        private void dgvFacilities_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvFacilities.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvFacilities.SelectedRows[0];
                txtFacilityName.Text = row.Cells[0].Value?.ToString();
                cboFacilityType.Text = row.Cells[1].Value?.ToString();
                txtDescription.Text = row.Cells[2].Value?.ToString();
            }

        }
    }

}
    

