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
    public partial class RepairApprovalForm : Form
    {
        public RepairApprovalForm()
        {
            InitializeComponent();
        }

        private void RepairApprovalForm_Load(object sender, EventArgs e)
        {
            dgvRequests.ColumnCount = 3;
            dgvRequests.Columns[0].Name = "Request ID";
            dgvRequests.Columns[1].Name = "Facility";
            dgvRequests.Columns[2].Name = "Issue";

            dgvRequests.Rows.Add("REQ001", "Library", "Air conditioner not working");
            dgvRequests.Rows.Add("REQ002", "Sports Hall", "Broken lights");

            cboStatus.Items.AddRange(new string[] { "Pending", "Approved", "Rejected" });
            cboStatus.SelectedIndex = 0;

        }

        private void dgvRequests_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvRequests.Rows[e.RowIndex];
                txtRequestID.Text = row.Cells[0].Value.ToString();
                txtFacility.Text = row.Cells[1].Value.ToString();
                txtIssue.Text = row.Cells[2].Value.ToString();
            }

        }

        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            dgvRequests.ColumnCount = 3;
            dgvRequests.Columns[0].Name = "Request ID";
            dgvRequests.Columns[1].Name = "Facility";
            dgvRequests.Columns[2].Name = "Issue";

            dgvRequests.Rows.Add("REQ001", "Library", "Air conditioner not working");
            dgvRequests.Rows.Add("REQ002", "Sports Hall", "Broken lights");

            cboStatus.Items.AddRange(new string[] { "Pending", "Approved", "Rejected" });
            cboStatus.SelectedIndex = 0;
        }
private void ClearFields()
        {
            txtRequestID.Text = "";
            txtFacility.Text = "";
            txtIssue.Text = "";
            cboStatus.SelectedIndex = 0;
        }

    }
}

