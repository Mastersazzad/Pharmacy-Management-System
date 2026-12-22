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
    public partial class Main1 : Form
    {
        

        public Main1()
        {
            InitializeComponent();
            panelSide.Height = btnCart.Height;
            panelSide.Top = btnCart.Top;
            cart2.BringToFront();
        }

        public Main1(DataRow user) : this()
        {
            Text = btnStaff.Text = "Customer";
            txtLoggedPerson.Text = "Welcome, " + user["staffName"];
            cart2.SetCustomer(user);
            history13.SetCustomer(user);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMedicine_Click(object sender, EventArgs e)
        {
            panelSide.Height = btnCart.Height;
            panelSide.Top = btnCart.Top;
            cart2.BringToFront();
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            panelSide.Height = btnHistory.Height;
            panelSide.Top = btnHistory.Top;
            history13.BringToFront();
        }

        private void btnCart_Click(object sender, EventArgs e)
        {
            panelSide.Height = btnCart.Height;
            panelSide.Top = btnCart.Top;
            cart2.BringToFront();
        }

    }
}
