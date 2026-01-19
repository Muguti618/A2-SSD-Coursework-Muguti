using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace A2SSDCourswork_Muguti
{
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
        }
        private void Actionpnl_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;

            int borderThickness = 7; // adjust to taste

            using (Pen pen = new Pen(Color.White, borderThickness))
            {
                pen.Alignment = System.Drawing.Drawing2D.PenAlignment.Inset;

                e.Graphics.DrawRectangle(
                    pen,
                    0,
                    0,
                    panel.Width - 1,
                    panel.Height - 1
                );
            }
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            InitialAdmin IA = new InitialAdmin();   
            Mainpnl.Controls.Clear();     
            IA.Dock = DockStyle.Fill; 
            Mainpnl.Controls.Add(IA);

        }

        private void AllStafflbl_Click(object sender, EventArgs e)
        {
            Mainpnl.Controls.Clear();
            ViewStaff vs = new ViewStaff();
            Mainpnl.Controls.Add(vs);
            AllStafflbl.ForeColor = Color.Crimson;
        }

        private void Logoutlbl_MouseHover(object sender, EventArgs e)
        {
            Logoutlbl.ForeColor = Color.Red;
        }

        private void Mainpnl_MouseEnter(object sender, EventArgs e)
        {
            
        }

        private void Mainpnl_MouseLeave(object sender, EventArgs e)
        {
          
        }

        private void Logoutlbl_Click(object sender, EventArgs e)
        {
            this.Hide();
            LoginForm lf = new LoginForm();
            lf.Show();
        }

        private void Logoutlbl_MouseLeave(object sender, EventArgs e)
        {
            Logoutlbl.ForeColor = Color.Ivory;
        }

        private void AddStafflbl_Click(object sender, EventArgs e)
        {
            AddStaff AS = new AddStaff();
            Mainpnl.Controls.Clear();
            AS.Dock = DockStyle.Fill;
            Mainpnl.Controls.Add(AS);
        
            if (Mainpnl.Controls.Contains(AS))
            {
                AddStafflbl.ForeColor = Color.Crimson;
            }
            else
            {
                AddStafflbl.ForeColor = Color.Ivory;
            }
        }

        private void EditStafflbl_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void EditVhecilelbl_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
