using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace A2SSDCourswork_Muguti
{
    public partial class AddStaff : UserControl
    {
        public AddStaff()
        {
            InitializeComponent();
        }

        private byte[] HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                return sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            }
        }

        private void AddStaff_Load(object sender, EventArgs e)
        {
            LoadRoles();
            ResetLabelColours();
            feedbacklbl.Visible = false;
        }

        private void LoadRoles()
        {
            string connStr = ConfigurationManager.ConnectionStrings["DohertyDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = "SELECT RoleID, RoleName FROM Role";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // Insert placeholder row
                DataRow placeholder = dt.NewRow();
                placeholder["RoleID"] = DBNull.Value;
                placeholder["RoleName"] = "Roles";
                dt.Rows.InsertAt(placeholder, 0);

                RolesCB.DataSource = dt;
                RolesCB.DisplayMember = "RoleName";
                RolesCB.ValueMember = "RoleID";
                RolesCB.SelectedIndex = 0;
            }
        }

        private void AddStafflbl_Click(object sender, EventArgs e)
        {
            ResetLabelColours();
            feedbacklbl.Visible = false;
            bool hasError = false;

            // Validation
            if (string.IsNullOrWhiteSpace(usernametxt.Text))
            {
                usernamelbl.ForeColor = Color.Red;
                hasError = true;
            }

            if (string.IsNullOrWhiteSpace(fullNametxt.Text))
            {
                Fullnamelbl.ForeColor = Color.Red;
                hasError = true;
            }

            if (string.IsNullOrWhiteSpace(Passwordtxt.Text))
            {
                passwordlbl.ForeColor = Color.Red;
                hasError = true;
            }

            if (string.IsNullOrWhiteSpace(ConfrimPasswordtxt.Text))
            {
                ConfrimPasswordlbl.ForeColor = Color.Red;
                hasError = true;
            }

            if (RolesCB.SelectedIndex == 0)
            {
                RoleSelectlbl.ForeColor = Color.Red;
                hasError = true;
            }

            // Password mismatch check
            if (!string.IsNullOrWhiteSpace(Passwordtxt.Text) &&
                !string.IsNullOrWhiteSpace(ConfrimPasswordtxt.Text) &&
                Passwordtxt.Text != ConfrimPasswordtxt.Text)
            {
                passwordlbl.ForeColor = Color.Red;
                ConfrimPasswordlbl.ForeColor = Color.Red;
                hasError = true;
                feedbacklbl.ForeColor = Color.Red;
                feedbacklbl.Visible = true;
                feedbacklbl.Text = "THE PASSWORDS DO NOT MATCH";
            }

            if (hasError)
                return;

            // Add staff to database
            string connStr = ConfigurationManager.ConnectionStrings["DohertyDB"].ConnectionString;

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = @"
                        INSERT INTO Staff (Username, PasswordHash, FullName, RoleID, IsActive)
                        VALUES (@username, @password, @fullname, @roleid, 1)";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@username", usernametxt.Text.Trim());
                    cmd.Parameters.AddWithValue("@password", HashPassword(Passwordtxt.Text));
                    cmd.Parameters.AddWithValue("@fullname", fullNametxt.Text.Trim());
                    cmd.Parameters.AddWithValue("@roleid", RolesCB.SelectedValue);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                // Show success feedback
                feedbacklbl.ForeColor = Color.LimeGreen;
                feedbacklbl.Text = $"Staff member {fullNametxt.Text.Trim()} has been added ✅";
                feedbacklbl.Visible = true;

                // Clear input fields but keep feedback visible
                ClearForm();
            }
            catch (Exception ex)
            {
                feedbacklbl.ForeColor = Color.Red;
                feedbacklbl.Text = $"Error adding staff: {ex.Message}";
                feedbacklbl.Visible = true;
            }
        }

        private void ResetLabelColours()
        {
            Color normal = Color.White;
            usernamelbl.ForeColor = normal;
            passwordlbl.ForeColor = normal;
            ConfrimPasswordlbl.ForeColor = normal;
            Fullnamelbl.ForeColor = normal;
            RoleSelectlbl.ForeColor = normal;
        }

        private void ClearForm()
        {
            usernametxt.Clear();
            Passwordtxt.Clear();
            ConfrimPasswordtxt.Clear();
            fullNametxt.Clear();
            RolesCB.SelectedIndex = 0;
            ResetLabelColours();
            // Do NOT hide feedbacklbl here so success message stays visible
        }
    }
}
