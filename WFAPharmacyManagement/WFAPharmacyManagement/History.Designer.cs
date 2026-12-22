namespace WFAPharmacyManagement
{
    partial class History
    {
        private void InitializeComponent()
        {
            Views.Layout(this, Views.Caption("Sales report   /   All confirmed orders by shop"),
                report,Views.Caption("Order history   /   Search by customer or order ID"),
                Views.Row(search,Views.ActionButton("Refresh",()=>Open(shop)),
                    Views.ActionButton("Print invoice",()=>InvoicePreview.Show(shop,(string)Views.Selected(orders)["Order ID"]))),
                orders);
        }
    }
}
