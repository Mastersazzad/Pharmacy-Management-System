using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace WFAPharmacyManagement
{
    public partial class History1 : UserControl
    {
        private string customerId;

        public History1()
        {
            InitializeComponent();
            dgvStaffHistory.AutoGenerateColumns = false;
        }

        public void SetCustomer(DataRow user)
        {
            customerId = user["staffId"].ToString();
            txtLoggedIn.Text = user["staffName"].ToString();
            PopulateGridView();
        }

        private void PopulateGridView()
        {
            dgvStaffHistory.DataSource = DataAccess.Orders.AsEnumerable()
                .Where(row => row["staffId"].ToString() == customerId).AsDataView();
        }

        private void btnShowDetails_Click(object sender, EventArgs e)
        {
            PopulateGridView();
        }
    }
}
