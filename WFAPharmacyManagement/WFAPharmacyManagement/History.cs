using System.Data;
using System.Windows.Forms;

namespace WFAPharmacyManagement
{
    public partial class History : UserControl
    {
        private Shop shop;
        private readonly DataGridView orders=Views.Grid(), report=Views.Grid();
        private readonly TextBox search=new TextBox();

        public History()
        {
            InitializeComponent();
            search.TextChanged += (s,e) => Views.Try(FindOrders);
        }

        internal void Open(Shop session)
        {
            shop=session;
            report.DataSource=shop.Report();
            FindOrders();
        }

        private void FindOrders()
        {
            if (shop!=null) orders.DataSource=shop.Orders(search.Text);
        }
    }
}
