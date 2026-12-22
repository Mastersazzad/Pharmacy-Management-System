using System;
using System.Drawing;
using System.Windows.Forms;

namespace WFAPharmacyManagement
{
    public class Registration : Form
    {
        private TextBox txtId, txtName, txtPassword, txtConfirm;
        public string UserId { get { return txtId.Text.Trim(); } }

        public Registration()
        {
            Text = "Registration";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            Font = Views.Body;
            BackColor = Views.Page;
            ClientSize = new Size(400, 325);

            Label title = new Label();
            title.Text = DataAccess.Users.Rows.Count == 0 ? "Set up Super Admin" : "Register as Customer";
            title.BackColor = Views.Header;
            title.ForeColor = Color.White;
            title.TextAlign = ContentAlignment.MiddleCenter;
            title.Font = new Font(Font.FontFamily, 14, FontStyle.Bold);
            title.SetBounds(0, 0, 400, 55);
            Controls.Add(title);

            txtId = AddField("User ID", 75);
            txtName = AddField("Full name", 118);
            txtPassword = AddField("Password", 161);
            txtConfirm = AddField("Confirm password", 204);
            txtPassword.UseSystemPasswordChar = txtConfirm.UseSystemPasswordChar = true;

            Button cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel };
            cancel.SetBounds(155, 265, 100, 36);
            Button register = new Button { Text = "Register" };
            register.SetBounds(265, 265, 110, 36);
            register.Click += btnRegister_Click;
            Views.StyleButton(cancel);
            Views.StyleButton(register);
            Controls.Add(cancel);
            Controls.Add(register);
            AcceptButton = register;
            CancelButton = cancel;
        }

        private TextBox AddField(string caption, int top)
        {
            Label label = new Label { Text = caption, Font = Views.Bold, AutoSize = true };
            label.Location = new Point(15, top + 3);
            TextBox input = new TextBox();
            input.SetBounds(180, top, 195, 28);
            Controls.Add(label);
            Controls.Add(input);
            return input;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (!DataAccess.ValidAccount(UserId, name, txtPassword.Text)) return;
            if (txtPassword.Text != txtConfirm.Text)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }
            if (DataAccess.Users.Rows.Contains(UserId))
            {
                MessageBox.Show("That user ID is already taken.");
                return;
            }

            string role = DataAccess.Users.Rows.Count == 0 ? "Super Admin" : "Customer";
            DataAccess.Users.Rows.Add(UserId, name, DataAccess.HashPassword(txtPassword.Text), "", role, "");
            if (DataAccess.Save()) DialogResult = DialogResult.OK;
        }
    }
}
