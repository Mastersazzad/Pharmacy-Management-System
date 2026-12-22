using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace WFAPharmacyManagement
{
    public partial class Medicine : UserControl
    {
        public Medicine()
        {
            InitializeComponent();
            dgvMedicine.AutoGenerateColumns = false;
            ClearAll();
        }

        private void PopulateGridView()
        {
            dgvMedicine.DataSource = DataAccess.Search(DataAccess.Medicines, "medicineName", txtSearch.Text);
        }

        private void ClearAll()
        {
            txtMedicineId.Text = DataAccess.NextId(DataAccess.Medicines, "M");
            txtMedicineName.Clear();
            txtPricePerPiece.Clear();
            txtSearch.Clear();
            PopulateGridView();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            decimal price;
            string name = txtMedicineName.Text.Trim();
            if (name.Length == 0 || name.Length > 100 || !decimal.TryParse(txtPricePerPiece.Text, out price)
                || price <= 0 || price > 99999999 || decimal.Round(price, 2) != price)
            {
                MessageBox.Show("Enter a medicine name and a positive price with up to two decimal places.");
                return;
            }
            string id = txtMedicineId.Text;
            DataRow row = DataAccess.Medicines.Rows.Find(id);
            if (row == null)
                DataAccess.Medicines.Rows.Add(id, name, price);
            else
                row.ItemArray = new object[] { id, name, price };
            if (DataAccess.Save()) ClearAll();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMedicine.CurrentRow == null) return;
            DataRow row = ((DataRowView)dgvMedicine.CurrentRow.DataBoundItem).Row;
            if (MessageBox.Show("Delete " + row["medicineName"] + "?", "Medicine", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            row.Delete();
            if (DataAccess.Save()) ClearAll();
        }

        private void dgvMedicine_DoubleClick(object sender, EventArgs e)
        {
            if (dgvMedicine.CurrentRow == null) return;
            DataRow row = ((DataRowView)dgvMedicine.CurrentRow.DataBoundItem).Row;
            txtMedicineId.Text = row["medicineId"].ToString();
            txtMedicineName.Text = row["medicineName"].ToString();
            txtPricePerPiece.Text = row["pricePerPiece"].ToString();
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

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }
    }
}
