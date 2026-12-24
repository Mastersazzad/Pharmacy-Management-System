using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace WFAPharmacyManagement
{
    internal static class Views
    {
        // Shared colours and type from the original dashboard and login screen.
        internal static readonly Color Header = Color.FromArgb(41, 39, 40);
        internal static readonly Color Page = Color.PapayaWhip;
        internal const string Family = "Century Gothic";
        internal static readonly Font Body = new Font(Family, 10F);
        internal static readonly Font Bold = new Font(Family, 10.2F, FontStyle.Bold);
        internal static readonly Font GridFont = new Font(Family, 9F);

        internal static void StyleButton(Button button)
        {
            button.Font = Bold;
            button.ForeColor = Color.Black;
            button.FlatStyle = FlatStyle.Standard;
            button.UseVisualStyleBackColor = true;
        }

        internal static void StyleGrid(DataGridView grid)
        {
            grid.ForeColor = Color.Black;
            grid.DefaultCellStyle.ForeColor = Color.Black;
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.Font = GridFont;
            grid.DefaultCellStyle.Font = GridFont;
            grid.ColumnHeadersDefaultCellStyle.Font = GridFont;
            grid.EnableHeadersVisualStyles = true;
            grid.BackgroundColor = SystemColors.AppWorkspace;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.DefaultCellStyle.SelectionBackColor = SystemColors.Highlight;
            grid.DefaultCellStyle.SelectionForeColor = SystemColors.HighlightText;
        }

        internal static void Try(Action work)
        {
            try { work(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Pharmacy", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        internal static Button ActionButton(string text, Action action)
        {
            var button = new Button { Text = text };
            StyleButton(button);
            button.Click += (s,e) => Try(action);
            return button;
        }

        internal static Label Caption(string text)
        {
            return new Label { Text = text, ForeColor = Color.Black, Font = Bold, AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft };
        }

        internal static TableLayoutPanel Row(params Control[] controls)
        {
            var p = new TableLayoutPanel { ColumnCount = controls.Length, RowCount = 1, Margin = Padding.Empty };
            foreach (Control c in controls)
            {
                p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f/controls.Length));
                c.Dock = DockStyle.Fill;
                p.Controls.Add(c);
            }
            return p;
        }

        internal static void Layout(Control host, params Control[] rows)
        {
            host.Font = Body;
            var page = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = rows.Length,
                BackColor = Page, Padding = new Padding(6) };
            foreach (Control row in rows)
            {
                bool grid = row is DataGridView;
                page.RowStyles.Add(grid ? new RowStyle(SizeType.Percent, 100) :
                    new RowStyle(SizeType.Absolute, host.Font.Height + (row is Label ? 12 : 21)));
                row.Dock = DockStyle.Fill;
                page.Controls.Add(row);
            }
            host.Controls.Add(page);
        }

        internal static DataGridView Grid()
        {
            var grid = new DataGridView { AllowUserToAddRows=false, AllowUserToDeleteRows=false,
                ReadOnly=true, MultiSelect=false, RowHeadersVisible=false,
                SelectionMode=DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill };
            StyleGrid(grid);
            grid.DataBindingComplete += (s,e) => {
                foreach (DataGridViewColumn col in grid.Columns)
                {
                    if (col.Name == "Revision" || col.Name == "ID") col.Visible=false;
                    if (col.ValueType == typeof(decimal)) col.DefaultCellStyle.Format = "N2";
                    if (col.Name == "Medicine" || col.Name == "Date UTC") col.FillWeight = 150;
                }
            };
            return grid;
        }

        internal static DataRow Selected(DataGridView grid)
        {
            var view = grid.CurrentRow == null ? null : grid.CurrentRow.DataBoundItem as DataRowView;
            if (view == null) throw new InvalidOperationException("Select a row first.");
            return view.Row;
        }
    }

    internal sealed class CatalogueView
    {
        internal readonly DataGridView Grid = Views.Grid();
        internal readonly TextBox Search = new TextBox();
        internal readonly ComboBox Shops = Filter(), Categories = Filter(), Availability = Filter();
        internal readonly Control Filters;
        private DataTable items;
        private bool loading;

        private static ComboBox Filter()
        {
            return new ComboBox { DropDownStyle=ComboBoxStyle.DropDownList, IntegralHeight=false };
        }

        internal CatalogueView()
        {
            Availability.Items.AddRange(new[] {"All stock","In stock","Low stock","Out of stock"});
            Availability.SelectedIndex = 0;
            Filters = Views.Row(Search, Shops, Categories, Availability);
            Search.TextChanged += (s,e) => Apply();
            foreach (var box in new[] {Shops,Categories,Availability})
                box.SelectedIndexChanged += (s,e) => Apply();
            Grid.RowPrePaint += (s,e) => {
                var row = Grid.Rows[e.RowIndex];
                var data = row.DataBoundItem as DataRowView;
                if (data != null) row.DefaultCellStyle.ForeColor = Low(data.Row) ? Color.Firebrick : Color.Black;
            };
        }

        internal static bool Low(DataRow row) { return (int)row["Stock"] < (int)row["Minimum"]; }

        private void Choices(ComboBox box, string title, string field)
        {
            string previous = box.SelectedIndex > 0 ? box.Text : null;
            box.Items.Clear();
            box.Items.Add(title);
            box.Items.AddRange(items.AsEnumerable().Select(r => r[field].ToString())
                .Where(v => v.Length > 0).Distinct().OrderBy(v => v).ToArray());
            box.SelectedIndex = previous == null ? 0 : Math.Max(0,box.Items.IndexOf(previous));
        }

        internal void OpenReviews(Shop shop)
        {
            DataRow medicine = Views.Selected(Grid);
            DataTable items = new DataTable();
            items.Columns.Add("ID");
            items.Columns.Add("Item");
            items.Rows.Add(medicine["ID"], medicine["Medicine"] + " / " + medicine["Shop"]);

            using (ReviewForm form = new ReviewForm(shop, items))
            {
                form.ShowDialog(Grid.FindForm());
            }
        }

        internal int Load(Shop shop)
        {
            items = shop.Catalogue();
            loading = true;
            Choices(Shops,"All shops","Shop");
            Choices(Categories,"All categories","Category");
            loading = false;
            Apply();
            return items.AsEnumerable().Count(Low);
        }

        private void Apply()
        {
            if (loading || items == null) return;
            string search = Search.Text.Trim(), owner = Shops.Text, category = Categories.Text;
            bool anyShop = Shops.SelectedIndex == 0, anyCategory = Categories.SelectedIndex == 0;
            int stock = Availability.SelectedIndex;
            Grid.DataSource = items.AsEnumerable().Where(r =>
                r["Medicine"].ToString().IndexOf(search,StringComparison.OrdinalIgnoreCase)>=0 &&
                (anyShop || r["Shop"].ToString()==owner) && (anyCategory || r["Category"].ToString()==category) &&
                (stock==0 || (stock==1 && (int)r["Stock"]>0) || (stock==2 && Low(r)) ||
                (stock==3 && (int)r["Stock"]==0))).AsDataView();
        }
    }
}
