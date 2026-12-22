namespace WFAPharmacyManagement
{
    partial class Cart
    {
        private void InitializeComponent()
        {
            Views.Layout(this,
                Views.Row(Views.Caption("Search"),Views.Caption("Shop"),Views.Caption("Category"),Views.Caption("Availability")),
                list.Filters,list.Grid,
                Views.Row(Views.Caption("Quantity"),quantity,Views.ActionButton("Add / update",Add),Views.ActionButton("Reviews",OpenReviews),
                    Views.ActionButton("Refresh",Reload)),
                Views.Caption("Cart   /   Select the same medicine above to replace its quantity."),
                cart, total,
                Views.Row(Views.ActionButton("Remove",()=>{lines.Rows.Remove(Views.Selected(cart)); UpdateTotal();}),
                    Views.ActionButton("Clear cart",()=>{lines.Clear(); UpdateTotal();}),
                    Views.ActionButton("Checkout",Confirm)));
        }
    }
}
