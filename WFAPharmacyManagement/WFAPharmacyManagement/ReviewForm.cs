using System;
using System.Data;
using System.Windows.Forms;

namespace WFAPharmacyManagement
{
    internal partial class ReviewForm : Form
    {
        private Shop shop;
        private string medicineId;
        private bool hasReview;

        internal ReviewForm(Shop session, DataTable medicines)
        {
            shop = session;
            InitializeComponent();
            cmbMedicine.DisplayMember = "Item";
            cmbMedicine.ValueMember = "ID";
            cmbMedicine.DataSource = medicines;
            cmbMedicine.Enabled = medicines.Rows.Count > 1;
        }

        private void ReviewForm_Load(object sender, EventArgs e)
        {
            cmbMedicine.SelectedIndexChanged += cmbMedicine_SelectedIndexChanged;
            Views.Try(LoadReviews);
        }

        private void cmbMedicine_SelectedIndexChanged(object sender, EventArgs e)
        {
            Views.Try(LoadReviews);
        }

        private void LoadReviews()
        {
            btnSave.Enabled = false;
            btnDelete.Enabled = false;
            txtReview.Clear();
            cmbRating.SelectedIndex = 0;
            dgvReviews.DataSource = null;
            lblAverage.Text = "";
            lblStatus.Text = "";
            hasReview = false;

            if (cmbMedicine.SelectedIndex < 0) return;

            medicineId = cmbMedicine.SelectedValue.ToString();
            DataTable reviews = shop.Feedback(medicineId);
            dgvReviews.DataSource = reviews;
            FormatGrid();

            // Add the ratings and find the current customer's review.
            int total = 0;
            foreach (DataRow row in reviews.Rows)
            {
                int stars = Convert.ToInt32(row["Rating"]);
                total += stars;

                if (row["Reviewer"].ToString() == "You")
                {
                    hasReview = true;
                    cmbRating.SelectedIndex = stars;
                    txtReview.Text = row["Review"].ToString();
                }
            }

            int count = reviews.Rows.Count;
            if (count == 0)
            {
                lblAverage.Text = "No reviews yet";
            }
            else
            {
                double average = (double)total / count;
                lblAverage.Text = average.ToString("0.0") + " / 5    |    Reviews: " + count;
            }

            if (!shop.Customer)
            {
                lblStatus.Text = "Customer reviews are read-only.";
                return;
            }

            bool purchased = shop.Bought(medicineId);
            cmbRating.Enabled = purchased;
            txtReview.Enabled = purchased;
            btnSave.Enabled = purchased;
            btnDelete.Enabled = hasReview;
            btnSave.Text = "Post review";
            lblStatus.Text = "You purchased this medicine. Share your experience.";

            if (hasReview)
            {
                btnSave.Text = "Update review";
                lblStatus.Text = "You can update or delete your review below.";
            }
            if (!purchased)
                lblStatus.Text = "You can review this medicine after purchasing it.";
        }

        private void SaveReview()
        {
            string message = "Your review was posted.";
            if (hasReview) message = "Your review was updated.";

            shop.SaveReview(medicineId, cmbRating.SelectedIndex, txtReview.Text, hasReview);
            LoadReviews();
            lblStatus.Text = message;
        }

        private void DeleteReview()
        {
            DialogResult answer = MessageBox.Show("Delete your review of this medicine?",
                "Delete review", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (answer != DialogResult.Yes) return;

            shop.DeleteReview(medicineId);
            LoadReviews();
            lblStatus.Text = "Your review was deleted.";
        }

        private void txtReview_TextChanged(object sender, EventArgs e)
        {
            lblCount.Text = txtReview.TextLength + " / 500";
        }
    }
}
