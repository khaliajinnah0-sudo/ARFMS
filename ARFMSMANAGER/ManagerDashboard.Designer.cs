namespace ARFMSMANAGER
{
    partial class ManagerDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnManageUsers = new System.Windows.Forms.Button();
            this.btnManageFacilities = new System.Windows.Forms.Button();
            this.btnScheduleMaintenance = new System.Windows.Forms.Button();
            this.btnApproveRepairs = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnManageUsers
            // 
            this.btnManageUsers.Location = new System.Drawing.Point(314, 155);
            this.btnManageUsers.Name = "btnManageUsers";
            this.btnManageUsers.Size = new System.Drawing.Size(121, 23);
            this.btnManageUsers.TabIndex = 0;
            this.btnManageUsers.Text = "Manage Users";
            this.btnManageUsers.UseVisualStyleBackColor = true;
            this.btnManageUsers.Click += new System.EventHandler(this.ManageUsers_Click);
            // 
            // btnManageFacilities
            // 
            this.btnManageFacilities.Location = new System.Drawing.Point(314, 213);
            this.btnManageFacilities.Name = "btnManageFacilities";
            this.btnManageFacilities.Size = new System.Drawing.Size(132, 23);
            this.btnManageFacilities.TabIndex = 1;
            this.btnManageFacilities.Text = "Manage Facilities";
            this.btnManageFacilities.UseVisualStyleBackColor = true;
            this.btnManageFacilities.Click += new System.EventHandler(this.btnManageFacilities_Click);
            // 
            // btnScheduleMaintenance
            // 
            this.btnScheduleMaintenance.Location = new System.Drawing.Point(299, 262);
            this.btnScheduleMaintenance.Name = "btnScheduleMaintenance";
            this.btnScheduleMaintenance.Size = new System.Drawing.Size(158, 23);
            this.btnScheduleMaintenance.TabIndex = 2;
            this.btnScheduleMaintenance.Text = "Schedule Maintenance";
            this.btnScheduleMaintenance.UseVisualStyleBackColor = true;
            this.btnScheduleMaintenance.Click += new System.EventHandler(this.btnScheduleMaintenance_Click);
            // 
            // btnApproveRepairs
            // 
            this.btnApproveRepairs.Location = new System.Drawing.Point(314, 324);
            this.btnApproveRepairs.Name = "btnApproveRepairs";
            this.btnApproveRepairs.Size = new System.Drawing.Size(121, 23);
            this.btnApproveRepairs.TabIndex = 3;
            this.btnApproveRepairs.Text = "Approve Repairs";
            this.btnApproveRepairs.UseVisualStyleBackColor = true;
            this.btnApproveRepairs.Click += new System.EventHandler(this.btnApproveRepairs_Click);
            // 
            // ManagerDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnApproveRepairs);
            this.Controls.Add(this.btnScheduleMaintenance);
            this.Controls.Add(this.btnManageFacilities);
            this.Controls.Add(this.btnManageUsers);
            this.Name = "ManagerDashboard";
            this.Text = "ManagerDashboard";
            this.Load += new System.EventHandler(this.ManagerDashboard_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnManageUsers;
        private System.Windows.Forms.Button btnManageFacilities;
        private System.Windows.Forms.Button btnScheduleMaintenance;
        private System.Windows.Forms.Button btnApproveRepairs;
    }
}

