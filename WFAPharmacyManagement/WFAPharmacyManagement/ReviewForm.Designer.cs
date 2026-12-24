using System.Drawing;
using System.Windows.Forms;

namespace WFAPharmacyManagement
{
    partial class ReviewForm
    {
        private ComboBox cmbMedicine = new ComboBox();
        private ComboBox cmbRating = new ComboBox();
        private TextBox txtReview = new TextBox();
        private DataGridView dgvReviews = Views.Grid();
        private Label lblAverage = Views.Caption("");
        private Label lblStatus = Views.Caption("");
        private Label lblCount = Views.Caption("0 / 500");
        private Button btnSave;
        private Button btnDelete;

        private void InitializeComponent()
        {
            Text = "Medicine reviews";
            Font = Views.Body;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(740, 545);
            MinimumSize = new Size(580, 490);
            BackColor = Views.Page;

            Label title = Views.Caption("Medicine reviews");
            title.Font = new Font(Views.Family, 14, FontStyle.Bold);
            lblAverage.TextAlign = ContentAlignment.MiddleRight;
            title.BackColor = Views.Header;
            title.ForeColor = Views.Page;
            title.Padding = new Padding(10, 0, 0, 0);
            lblAverage.BackColor = Views.Header;
            lblAverage.ForeColor = Views.Page;
            lblAverage.Padding = new Padding(0, 0, 10, 0);
            title.Margin = lblAverage.Margin = Padding.Empty;
            lblAverage.Font = new Font(Font, FontStyle.Bold);
            lblCount.Font = Views.Body;
            lblCount.TextAlign = ContentAlignment.MiddleRight;

            cmbMedicine.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMedicine.AccessibleName = "Medicine";
            cmbRating.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRating.AccessibleName = "Your rating";
            cmbRating.Items.AddRange(new string[] { "Choose a rating", "1 star", "2 stars", "3 stars", "4 stars", "5 stars" });

            txtReview.Multiline = true;
            txtReview.MaxLength = 500;
            txtReview.AccessibleName = "Your review";
            txtReview.ScrollBars = ScrollBars.Vertical;
            txtReview.TextChanged += txtReview_TextChanged;

            btnSave = Views.ActionButton("Post review", SaveReview);
            btnDelete = Views.ActionButton("Delete my review", DeleteReview);
            Button btnClose = Views.ActionButton("Close", Close);
            CancelButton = btnClose;

            TableLayoutPanel panel = new TableLayoutPanel();
            panel.Dock = DockStyle.Fill;
            panel.Padding = new Padding(14);
            panel.ColumnCount = 1;
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            AddRow(panel, Views.Row(title, lblAverage), 44);
            AddRow(panel, cmbMedicine, 36);
            AddRow(panel, dgvReviews, 0);
            AddRow(panel, lblStatus, 32);
            if (shop.Customer)
            {
                AddRow(panel, Views.Row(Views.Caption("Your review"), cmbRating), 35);
                AddRow(panel, txtReview, 86);
                AddRow(panel, Views.Row(Views.Caption("Avoid sharing personal or medical details."), lblCount), 28);
                AddRow(panel, Views.Row(btnSave, btnDelete, btnClose), 42);
            }
            else
            {
                AddRow(panel, btnClose, 42);
            }

            Controls.Add(panel);
            Load += ReviewForm_Load;
        }

        private void AddRow(TableLayoutPanel panel, Control control, int height)
        {
            panel.RowCount++;
            // The grid fills the space left by the fixed-height rows.
            if (height == 0)
                panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            else
                panel.RowStyles.Add(new RowStyle(SizeType.Absolute, height));

            control.Dock = DockStyle.Fill;
            panel.Controls.Add(control);
        }

        private void FormatGrid()
        {
            dgvReviews.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReviews.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvReviews.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvReviews.DefaultCellStyle.Padding = new Padding(3);
            dgvReviews.Columns["Review"].FillWeight = 340;
            dgvReviews.Columns["Rating"].FillWeight = 65;
            dgvReviews.Columns["Rating"].DefaultCellStyle.Format = "0' / 5'";
            dgvReviews.Columns["Posted"].DefaultCellStyle.Format = "dd MMM yyyy";
            dgvReviews.Columns["Posted"].HeaderText = "Date (UTC)";
        }
    }
}
