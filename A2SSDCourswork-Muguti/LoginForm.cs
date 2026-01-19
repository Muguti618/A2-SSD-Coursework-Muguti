using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace A2SSDCourswork_Muguti
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            this.AcceptButton = loginbtn; 
        }


        private byte[] HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                return sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            string username = Usernametxt.Text.Trim();
            string password = Passwordtxt.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter both username and password");
                return;
            }

            string connStr =
                ConfigurationManager.ConnectionStrings["DohertyDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = @"
            SELECT StaffID, RoleID
            FROM Staff
            WHERE Username = @username
              AND PasswordHash = @password
              AND IsActive = 1";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", HashPassword(password));

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    int roleID = reader.GetInt32(1);

                    MessageBox.Show("Login successful");

                    if (roleID == 1)
                    {
                        new AdminDashboard().Show();
                    }
                    else
                    {
                        new StaffDashboard().Show();
                    }

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or password");
                }
            }
        }

        private void viewPasswordCB_CheckedChanged(object sender, EventArgs e)
        {
            
        }
    }
}
