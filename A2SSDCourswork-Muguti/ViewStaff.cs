using System;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace A2SSDCourswork_Muguti
{
    public partial class ViewStaff : UserControl
    {
        public ViewStaff()
        {
            InitializeComponent();
        }

        private void ViewStaff_Load(object sender, EventArgs e)
        {
            LoadRolesFilter();
            LoadStaff();
        }

        // Load roles into the filter dropdown
        private void LoadRolesFilter()
        {
            string connStr = ConfigurationManager.ConnectionStrings["DohertyDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = "SELECT RoleID, RoleName FROM Role";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // Add placeholder
                DataRow placeholder = dt.NewRow();
                placeholder["RoleID"] = DBNull.Value;
                placeholder["RoleName"] = "All Roles";
                dt.Rows.InsertAt(placeholder, 0);

                roleFilterCB.DataSource = dt;
                roleFilterCB.DisplayMember = "RoleName";
                roleFilterCB.ValueMember = "RoleID";
                roleFilterCB.SelectedIndex = 0;
            }

            // Status filter
            statusFilterCB.Items.Clear();
            statusFilterCB.Items.Add("All Status");
            statusFilterCB.Items.Add("Active");
            statusFilterCB.Items.Add("Inactive");
            statusFilterCB.SelectedIndex = 0;
        }

        // Load staff with optional filters
        private void LoadStaff()
        {
            string connStr = ConfigurationManager.ConnectionStrings["DohertyDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = @"
                    SELECT s.StaffID, s.Username, s.FullName, r.RoleName, 
                           CASE WHEN s.IsActive = 1 THEN 'Active' ELSE 'Inactive' END AS Status
                    FROM Staff s
                    LEFT JOIN Role r ON s.RoleID = r.RoleID
                    WHERE (@RoleID IS NULL OR s.RoleID = @RoleID)
                      AND (@Status IS NULL OR 
                           (s.IsActive = 1 AND @Status = 'Active') OR 
                           (s.IsActive = 0 AND @Status = 'Inactive'))
                    ORDER BY s.StaffID";

                SqlCommand cmd = new SqlCommand(sql, conn);

                // Role filter
                if (roleFilterCB.SelectedValue == DBNull.Value || roleFilterCB.SelectedIndex == 0)
                    cmd.Parameters.AddWithValue("@RoleID", DBNull.Value);
                else
                    cmd.Parameters.AddWithValue("@RoleID", roleFilterCB.SelectedValue);

                // Status filter
                string status = statusFilterCB.SelectedItem.ToString();
                if (status == "All Status")
                    cmd.Parameters.AddWithValue("@Status", DBNull.Value);
                else
                    cmd.Parameters.AddWithValue("@Status", status);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                staffGridView.DataSource = dt;

                // Optional styling
                staffGridView.Columns["StaffID"].Visible = false;
                staffGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                staffGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                staffGridView.ReadOnly = true;
            }
        }

        // Refresh / Apply filter button
        private void filterBtn_Click(object sender, EventArgs e)
        {
            LoadStaff();
        }

        private void statusFilterCB_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void filterBtn_Click_1(object sender, EventArgs e)
        {
            LoadStaff();
        }

        private void staffGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
