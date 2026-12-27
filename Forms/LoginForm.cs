using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter.Forms
{
    public partial class LoginForm : Form
    {
        private const string ValidUser = "Admin";
        private const string ValidPass = "123";

        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnLogin;
        private Panel loginPanel;

        public LoginForm()
        {
            BuildUi();
        }

        private void BuildUi()
        {
            Text = "Currency Converter Application";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimumSize = new Size(700, 500);
            ClientSize = new Size(900, 600);

            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = false;

            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 11F);

            loginPanel = new Panel
            {
                Size = new Size(480, 300),
                BackColor = Color.White
            };
            loginPanel.Paint += (s, e) =>
                ControlPaint.DrawBorder(
                    e.Graphics,
                    loginPanel.ClientRectangle,
                    Color.FromArgb(220, 226, 236),
                    ButtonBorderStyle.Solid);

            Controls.Add(loginPanel);
            CenterLoginPanel();
            Resize += (s, e) => CenterLoginPanel();

            var lblTitle = new Label
            {
                Text = "نظام تحويل العملات",
                Font = new Font("Segoe UI", 18F),
                Location = new Point(20, 14),
                Size = new Size(440, 45),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblUser = MakeLabel("اسم المستخدم", 78);
            txtUser = MakeTextBox(80);

            var lblPass = MakeLabel("كلمة المرور", 130);
            txtPass = MakeTextBox(132);
            txtPass.UseSystemPasswordChar = true;

            btnLogin = new Button
            {
                Text = "تسجيل الدخول",
                Location = new Point(38, 188),
                Size = new Size(404, 34),
                BackColor = Color.FromArgb(31, 95, 155),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F)
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            loginPanel.Controls.Add(lblTitle);
            loginPanel.Controls.Add(lblUser);
            loginPanel.Controls.Add(txtUser);
            loginPanel.Controls.Add(lblPass);
            loginPanel.Controls.Add(txtPass);
            loginPanel.Controls.Add(btnLogin);

            AcceptButton = btnLogin;
        }

        private static Label MakeLabel(string text, int top)
        {
            return new Label
            {
                Text = text,
                Location = new Point(300, top),
                Size = new Size(130, 32),
                TextAlign = ContentAlignment.MiddleRight
            };
        }

        private static TextBox MakeTextBox(int top)
        {
            return new TextBox
            {
                Location = new Point(38, top),
                Width = 250,
                Font = new Font("Segoe UI", 13F),
                BorderStyle = BorderStyle.FixedSingle,
                RightToLeft = RightToLeft.No,
                TextAlign = HorizontalAlignment.Right
            };
        }

        private void CenterLoginPanel()
        {
            loginPanel.Location = new Point(
                (ClientSize.Width - loginPanel.Width) / 2,
                (ClientSize.Height - loginPanel.Height) / 2);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (txtUser.Text.Trim() == ValidUser && txtPass.Text == ValidPass)
            {
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            MessageBox.Show(
                "اسم المستخدم أو كلمة المرور غير صحيحة.",
                "فشل تسجيل الدخول",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button1,
                MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);

            txtPass.Clear();
            txtPass.Focus();
        }
    }
}