namespace WFAPharmacyManagement
{
    partial class History1
    {
        private void InitializeComponent()
        {
            Views.Layout(this,Views.Caption("My orders"),orders,
                Views.Row(Views.ActionButton("Refresh",Reload),
                    Views.ActionButton("Review items",OpenReviews),
                    Views.ActionButton("Print invoice",()=>InvoicePreview.Show(shop,(string)Views.Selected(orders)["Order ID"]))));
        }
    }
}
