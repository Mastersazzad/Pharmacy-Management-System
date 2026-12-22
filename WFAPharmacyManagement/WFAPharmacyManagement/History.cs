using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace WFAPharmacyManagement
{
    public partial class History : UserControl
    {
        public History()
        {
            InitializeComponent();
            dgvHistory.AutoGenerateColumns = false;
            PopulateGridView();
        }

        private void PopulateGridView()
        {
            dgvHistory.DataSource = DataAccess.Search(DataAccess.Orders, "staffName", txtSearch.Text);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            PopulateGridView();
        }

        private void btnShowDetails_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            PopulateGridView();
        }
    }
}
