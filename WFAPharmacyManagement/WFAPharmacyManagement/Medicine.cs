using System;
using System.Data;
using System.Windows.Forms;

namespace WFAPharmacyManagement
{
    public partial class Medicine : UserControl
    {
        private Shop shop;
        private DataRow editing;
        private readonly CatalogueView list = new CatalogueView();
        private readonly TextBox name = new TextBox { MaxLength=100 }, category = new TextBox { MaxLength=50 },
            price = new TextBox(), stock = new TextBox(), minimum = new TextBox();
        private readonly ComboBox owner = new ComboBox { DropDownStyle=ComboBoxStyle.DropDownList };
        private readonly Label notice = Views.Caption("");
        private readonly Label heading = Views.Caption("Add medicine");

        public Medicine()
        {
            InitializeComponent();
            list.Grid.CellDoubleClick += (s,e) => { if (e.RowIndex>=0) Views.Try(Edit); };
        }

        internal void Open(Shop session)
        {
            shop = session;
            owner.Items.Clear();
            owner.Enabled = shop.Super;
            if (shop.Super)
            {
                foreach (DataRow r in shop.Owners().Rows) owner.Items.Add(r[0]);
            }
            else owner.Items.Add(shop.Id);
            ClearAll();
            Reload();
        }

        private void Reload()
        {
            int count = list.Load(shop);
            notice.ForeColor = count>0 ? System.Drawing.Color.Firebrick : System.Drawing.Color.DarkGreen;
            notice.Text = count>0 ? "Low stock: " + count + " below minimum. Select Low stock to review." :
                "No medicines below minimum.";
        }

        private void ClearAll()
        {
            editing=null;
            heading.Text="New medicine";
            owner.SelectedIndex = owner.Items.Count==1 ? 0 : -1;
            name.Clear();
            category.Text="General";
            price.Clear();
            stock.Text="0";
            minimum.Text="5";
        }

        private void OpenReviews()
        {
            list.OpenReviews(shop);
        }

        private void Edit()
        {
            editing=Views.Selected(list.Grid);
            heading.Text="Editing " + editing["ID"];
            name.Text=editing["Medicine"].ToString();
            category.Text=editing["Category"].ToString();
            price.Text=editing["Price"].ToString();
            stock.Text=editing["Stock"].ToString();
            minimum.Text=editing["Minimum"].ToString();
            owner.SelectedIndex=owner.Items.IndexOf(editing["Shop"].ToString());
        }

        private void SaveMedicine()
        {
            int units, limit;
            decimal cost;
            if (owner.SelectedIndex<0) throw new InvalidOperationException("Select an Admin shop. Create one in Accounts first if needed.");
            if (name.Text.Trim().Length==0 || category.Text.Trim().Length==0)
                throw new InvalidOperationException("Enter a medicine name and category.");
            if (!decimal.TryParse(price.Text,out cost) || cost<=0 || cost>99999999 || decimal.Round(cost,2)!=cost)
                throw new InvalidOperationException("Enter a positive price up to 99999999 with at most two decimal places.");
            if (!int.TryParse(stock.Text,out units) || !int.TryParse(minimum.Text,out limit) || units<0 || limit<0)
                throw new InvalidOperationException("Stock and minimum must be non-negative whole numbers.");
            shop.SaveProduct(editing,owner.Text,name.Text.Trim(),category.Text.Trim(),cost,units,limit);
            ClearAll();
            Reload();
            if (units<limit) MessageBox.Show("Stock is below the minimum.", "Low stock", MessageBoxButtons.OK,MessageBoxIcon.Warning);
        }

        private void DeleteMedicine()
        {
            var row = Views.Selected(list.Grid);
            if (MessageBox.Show("Remove " + row["Medicine"] + " from this shop?","Medicine",
                MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes) return;
            shop.Archive(row);
            ClearAll();
            Reload();
        }
    }
}
