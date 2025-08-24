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
    public partial class MaintenanceScheduleForm : Form
    {
        public MaintenanceScheduleForm()
        {
            InitializeComponent();
        }

        private void MaintenanceScheduleForm_Load(object sender, EventArgs e)
        {
         
        
            dgvSchedule.ColumnCount = 4;
            dgvSchedule.Columns[0].Name = "Facility Name";
            dgvSchedule.Columns[1].Name = "Maintenance Staff";
            dgvSchedule.Columns[2].Name = "Date";
            dgvSchedule.Columns[3].Name = "Description";

            cboFacility.SelectedIndex = 0;
            cboStaff.SelectedIndex = 0;
        }

        private void ClearFields()
        {
            cboFacility.SelectedIndex = 0;
            cboStaff.SelectedIndex = 0;
            dtpDate.Value = DateTime.Now;
            txtDescription.Text = "";
        

    }

        private void btnEdit_Click(object sender, EventArgs e)
        {
          
        {
            if (dgvSchedule.CurrentRow != null && dgvSchedule.CurrentRow.Index >= 0)
            {
                dgvSchedule.CurrentRow.Cells[0].Value = cboFacility.SelectedItem?.ToString();
                dgvSchedule.CurrentRow.Cells[1].Value = cboStaff.SelectedItem?.ToString();
                dgvSchedule.CurrentRow.Cells[2].Value = dtpDate.Value.ToShortDateString();
                dgvSchedule.CurrentRow.Cells[3].Value = txtDescription.Text;

                ClearFields();
            }
        }

    }

        private void btnDelete_Click(object sender, EventArgs e)
        {
       
        {
            if (dgvSchedule.CurrentRow != null && dgvSchedule.CurrentRow.Index >= 0)
            {
                dgvSchedule.Rows.RemoveAt(dgvSchedule.CurrentRow.Index);
                ClearFields();
            }
        }

    }
}
}
