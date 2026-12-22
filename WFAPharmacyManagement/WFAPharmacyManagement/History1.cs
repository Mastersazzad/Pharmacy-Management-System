using System.Data;
using System.Windows.Forms;

namespace WFAPharmacyManagement
{
    public partial class History1 : UserControl
    {
        private Shop shop;
        private readonly DataGridView orders=Views.Grid();

        public History1() { InitializeComponent(); }

        public void SetCustomer(DataRow user)
        {
            shop=new Shop(user);
            Reload();
        }

        internal void Reload()
        {
            if (shop!=null) orders.DataSource=shop.Orders("");
        }

        private void OpenReviews()
        {
            DataRow order = Views.Selected(orders);
            DataTable items = shop.PurchasedItems(order["Order ID"].ToString());
            if (items.Rows.Count == 0)
            {
                MessageBox.Show("No medicine details were saved for this order.");
                return;
            }

            using (ReviewForm form = new ReviewForm(shop, items))
            {
                form.ShowDialog(FindForm());
            }
        }
    }
}
