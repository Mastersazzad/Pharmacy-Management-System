using System;
using System.Data;
using System.Windows.Forms;

namespace WFAPharmacyManagement
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            BackColor = Views.Page;
            panel1.BackColor = Views.Page;
            txtLoginInterface.BackColor = Views.Page;
            Views.StyleButton(btnLogin);
            Views.StyleButton(btnRegister);
            AcceptButton = btnLogin;
            if (DataAccess.Users.Rows.Count == 0)
            {
                btnRegister.Text = "Set up Super Admin";
                btnLogin.Enabled = false;
                Shown += (sender, e) => btnRegister.PerformClick();
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            using (var form = new Registration())
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                txtEmployeeId.Text = form.UserId;
                txtPassword.Clear();
                btnRegister.Text = "Register";
                btnLogin.Enabled = true;
                txtPassword.Focus();
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmployeeId.Text) || txtPassword.Text.Length == 0)
{
    MessageBox.Show("Enter both your user ID and password.");

    if (string.IsNullOrWhiteSpace(txtEmployeeId.Text))
        txtEmployeeId.Focus();
    else
        txtPassword.Focus();

    return;
}
            DataRow user = DataAccess.Login(txtEmployeeId.Text, txtPassword.Text);
            txtPassword.Clear();
            if (user == null)
            {
                MessageBox.Show("Incorrect user ID or password.");
                return;
            }

            Form dashboard;
            string role = user["type"].ToString();
            if (role == "Customer")
                dashboard = new Main1(user);
            else if (role == "Super Admin" || role == "Admin")
                dashboard = new Main(user);
            else
                return;

            Hide();
            dashboard.FormClosed += (s, args) => Show();
            dashboard.Show();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
