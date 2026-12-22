using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace WFAPharmacyManagement
{
    public partial class Cart : UserControl
    {
        private Shop shop;
        private readonly CatalogueView list = new CatalogueView();
        private readonly DataTable lines = new DataTable();
        private readonly DataGridView cart = Views.Grid();
        private readonly NumericUpDown quantity = new NumericUpDown { Minimum=1, Maximum=1000000, Value=1 };
        private readonly Label total = Views.Caption("Total: 0.00");

        public Cart()
        {
            InitializeComponent();
            lines.Columns.Add("ID");
            lines.Columns.Add("Medicine");
            lines.Columns.Add("Shop");
            lines.Columns.Add("Price",typeof(decimal));
            lines.Columns.Add("Quantity",typeof(int));
            lines.Columns.Add("Subtotal",typeof(decimal),"Price * Quantity");
            lines.PrimaryKey = new[] { lines.Columns["ID"] };
            cart.DataSource=lines;
        }

        public void SetCustomer(DataRow user)
        {
            shop=new Shop(user);
            Reload();
        }

        internal void Reload() { if (shop!=null) list.Load(shop); }

        private void Add()
        {
            DataRow item=Views.Selected(list.Grid);
            int qty=(int)quantity.Value;
            if (qty>(int)item["Stock"]) throw new InvalidOperationException("Only " + item["Stock"] + " in stock.");
            if (lines.Rows.Count>0 && !lines.Rows[0]["Shop"].Equals(item["Shop"]))
                throw new InvalidOperationException("Finish or clear the current shop's order first.");
            var row=lines.Rows.Find(item["ID"]);
            bool insert=row==null;
            if (insert) row=lines.NewRow();
            foreach (var key in new[] {"ID","Medicine","Shop","Price"}) row[key]=item[key];
            row["Quantity"]=qty;
            if (insert) lines.Rows.Add(row);
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            total.Text="Total: " + lines.AsEnumerable().Sum(r=>(decimal)r["Subtotal"]).ToString("N2");
        }

        private void Confirm()
        {
            if (lines.Rows.Count==0) throw new InvalidOperationException("Add a medicine before confirming.");
            if (MessageBox.Show("Confirm order from " + lines.Rows[0]["Shop"] + "?\n" + total.Text,
                "Order Confirmation",MessageBoxButtons.YesNo,MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2)!=DialogResult.Yes) return;
            List<string> alerts;
            string order=shop.Checkout(lines,out alerts);
            lines.Clear();
            UpdateTotal();
            quantity.Value=1;
            if (alerts.Count>0) MessageBox.Show(string.Join("\n",alerts),"Low stock",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            Reload();
            InvoicePreview.Show(shop,order);
        }

        private void OpenReviews()
        {
            DataRow medicine = Views.Selected(list.Grid);
            DataTable items = new DataTable();
            items.Columns.Add("ID");
            items.Columns.Add("Item");
            items.Rows.Add(medicine["ID"], medicine["Medicine"] + " / " + medicine["Shop"]);

            using (ReviewForm form = new ReviewForm(shop, items))
            {
                form.ShowDialog(FindForm());
            }
        }
    }
}
