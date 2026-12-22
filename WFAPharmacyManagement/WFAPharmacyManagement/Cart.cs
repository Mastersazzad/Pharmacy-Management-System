using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace WFAPharmacyManagement
{
    public partial class Cart : UserControl
    {
        private readonly DataTable cart = new DataTable();
        private DataRow customer;
        private DataRow medicine;

        public Cart()
        {
            InitializeComponent();
            dgvMedicine.AutoGenerateColumns = false;
            dgvCart.AutoGenerateColumns = false;
            cart.Columns.Add("medicineId");
            cart.Columns.Add("medicineName");
            cart.Columns.Add("pricePerPiece", typeof(decimal));
            cart.Columns.Add("quantity", typeof(int));
            cart.Columns.Add("totalPrice", typeof(decimal));
            cart.PrimaryKey = new[] { cart.Columns["medicineId"] };
            dgvCart.DataSource = cart;
            PopulateGridView();
            UpdateTotal();
        }

        public void SetCustomer(DataRow user)
        {
            customer = user;
            txtStaffName.Text = user["staffName"].ToString();
            txtOrderId.Text = DataAccess.NextId(DataAccess.Orders, "O");
        }

        private void PopulateGridView()
        {
            dgvMedicine.DataSource = DataAccess.Search(DataAccess.Medicines, "medicineName", txtSearch.Text);
        }

        private void ClearAll()
        {
            medicine = null;
            txtMedicineName.Clear();
            txtPricePerPiece.Clear();
            txtQuantity.Clear();
            txtTotalPrice.Clear();
            txtSearch.Clear();
            UpdateTotal();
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

        private void dgvMedicine_DoubleClick(object sender, EventArgs e)
        {
            if (dgvMedicine.CurrentRow == null) return;
            medicine = ((DataRowView)dgvMedicine.CurrentRow.DataBoundItem).Row;
            txtMedicineName.Text = medicine["medicineName"].ToString();
            txtPricePerPiece.Text = medicine["pricePerPiece"].ToString();
            txtQuantity.Text = "1";
            txtTotalPrice.Text = txtPricePerPiece.Text;
        }

        private bool Calculate(out int quantity)
        {
            if (!int.TryParse(txtQuantity.Text, out quantity) || quantity <= 0 || medicine == null)
            {
                MessageBox.Show("Double-click a medicine and enter a positive whole quantity.");
                return false;
            }
            txtTotalPrice.Text = ((decimal)medicine["pricePerPiece"] * quantity).ToString("0.00");
            return true;
        }

        private void btnCaculate_Click(object sender, EventArgs e)
        {
            int quantity;
            Calculate(out quantity);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int quantity;
            if (!Calculate(out quantity)) return;
            decimal price = (decimal)medicine["pricePerPiece"];
            DataRow row = cart.Rows.Find(medicine["medicineId"]);
            if (row == null)
                cart.Rows.Add(medicine["medicineId"], medicine["medicineName"], price, quantity, price * quantity);
            else
            {
                row["quantity"] = quantity;
                row["totalPrice"] = price * quantity;
            }
            ClearAll();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow == null) return;
            cart.Rows.Remove(((DataRowView)dgvCart.CurrentRow.DataBoundItem).Row);
            ClearAll();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void btnShowDetails1_Click(object sender, EventArgs e)
        {
            dgvCart.Refresh();
            UpdateTotal();
        }

        private decimal UpdateTotal()
        {
            decimal total = cart.AsEnumerable().Sum(row => (decimal)row["totalPrice"]);
            txtGrandTotal.Text = total.ToString("0.00");
            return total;
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (cart.Rows.Count == 0)
            {
                MessageBox.Show("Add a medicine before confirming.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to confirm this order?",
                "Order Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes) return;

            DataAccess.Orders.Rows.Add(txtOrderId.Text, customer["staffId"], customer["staffName"], UpdateTotal());
            if (!DataAccess.Save()) return;
            cart.Clear();
            ClearAll();
            MessageBox.Show("Order " + txtOrderId.Text + " confirmed.");
            txtOrderId.Text = DataAccess.NextId(DataAccess.Orders, "O");
        }
    }
}
