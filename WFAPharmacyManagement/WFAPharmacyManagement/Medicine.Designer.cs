namespace WFAPharmacyManagement
{
    partial class Medicine
    {
        private void InitializeComponent()
        {
            Views.Layout(this, heading,
                Views.Row(Views.Caption("Shop"), Views.Caption("Medicine"), Views.Caption("Category")),
                Views.Row(owner,name,category),
                Views.Row(Views.Caption("Unit price"), Views.Caption("Stock"), Views.Caption("Minimum")),
                Views.Row(price,stock,minimum),
                Views.Row(Views.ActionButton("Save",SaveMedicine),Views.ActionButton("New",ClearAll),
                    Views.ActionButton("Edit selected",Edit),Views.ActionButton("Delete",DeleteMedicine),
                    Views.ActionButton("Reviews",OpenReviews)),
                notice, Views.Row(Views.Caption("Search"),Views.Caption("Shop"),Views.Caption("Category"),Views.Caption("Availability")),
                list.Filters,list.Grid);
        }
    }
}
