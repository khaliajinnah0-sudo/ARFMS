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
    public partial class ManagerDashboard : Form
    {
        public ManagerDashboard()
        {
            InitializeComponent();
        }

        private void ManagerDashboard_Load(object sender, EventArgs e)
        {
            Session.UserRole = "Manager";

        }

        private void ManageUsers_Click(object sender, EventArgs e)
        {
            UserManagementForm umf = new UserManagementForm();
            umf.Show();
        }

        private void btnManageFacilities_Click(object sender, EventArgs e)
        {
            FacilityManagementForm fmForm = new FacilityManagementForm();
            fmForm.Show();

        }

        private void btnScheduleMaintenance_Click(object sender, EventArgs e)
        {
            MaintenanceScheduleForm scheduleForm = new MaintenanceScheduleForm();
            scheduleForm.Show();

        }

        private void btnApproveRepairs_Click(object sender, EventArgs e)
        {
            RepairApprovalForm requestForm = new RepairApprovalForm();
            requestForm.Show();

        }
    }
}
