using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WFAPharmacyManagement
{
    public partial class Main : Form
    {
        

        public Main()
        {
            InitializeComponent();
            panelSide.Height = btnEmployee.Height;
            panelSide.Top = btnEmployee.Top;
            employee1.BringToFront();
        }

        public Main(DataRow user) : this()
        {
            Text = btnOfficer.Text = user["type"].ToString();
            txtLoggedPerson.Text = "Welcome, " + user["staffName"];
            if (btnOfficer.Text == "Super Admin")
                employee1.LoadAccounts(user);
            else
            {
                btnEmployee.Visible = employee1.Visible = false;
                btnHistory.Top = btnMedicine.Top;
                btnMedicine.Top = btnEmployee.Top;
                btnMedicine_Click(this, EventArgs.Empty);
            }
        }

        private void btnEmployee_Click(object sender, EventArgs e)
        {
            panelSide.Height = btnEmployee.Height;
            panelSide.Top = btnEmployee.Top;
            employee1.BringToFront();
        }

        private void btnMedicine_Click(object sender, EventArgs e)
        {
            panelSide.Height = btnMedicine.Height;
            panelSide.Top = btnMedicine.Top;
            medicine1.BringToFront();
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            panelSide.Height = btnHistory.Height;
            panelSide.Top = btnHistory.Top;
            history1.BringToFront();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
