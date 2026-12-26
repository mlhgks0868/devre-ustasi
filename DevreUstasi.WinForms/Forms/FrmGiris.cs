using System;
using System.Drawing;
using System.Windows.Forms;
using DevreUstasi.Core.Interfaces;
using DevreUstasi.Core.Models;
using DevreUstasi.WinForms.Controls;

namespace DevreUstasi.WinForms.Forms
{
    public partial class FrmGiris : Form
    {
        private readonly IUserRepository _users;
        private TextBox _txtUser, _txtPass;

        // Formlar arası veri: giriş yapan kullanıcı
        public User LoggedInUser { get; private set; }

        public FrmGiris(IUserRepository users)
        {
            InitializeComponent();
            _users = users;
            BuildUi();
        }

        private void BuildUi()
        {
            const int w = 340;
            Text = "Devre Ustası - Giriş";
            ClientSize = new Size(420, 470);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Theme.Background;

            var layout = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(40, 30, 40, 20),
                BackColor = Theme.Background
            };

            var title = new Label
            {
                Text = "DEVRE USTASI",
                ForeColor = Theme.Accent,
                Font = Theme.MakeFont(26f, FontStyle.Bold),
                Width = w,
                Height = 54,
                TextAlign = ContentAlignment.MiddleCenter
            };
            var sub = new Label
            {
                Text = "Elektrik Devresi Bulmaca Oyunu",
                ForeColor = Theme.TextDim,
                Font = Theme.MakeFont(10f),
                Width = w,
                Height = 28,
                TextAlign = ContentAlignment.MiddleCenter
            };

            _txtUser = Theme.MakeTextBox(w);
            _txtPass = Theme.MakeTextBox(w);
            _txtPass.UseSystemPasswordChar = true;

            var btnLogin = Theme.MakeButton("GİRİŞ YAP", Theme.Accent);
            btnLogin.Width = w;
            btnLogin.Margin = new Padding(0, 22, 0, 10);

            var lnk = new LinkLabel
            {
                Text = "Hesabın yok mu? Kayıt ol",
                Width = w,
                Height = 30,
                TextAlign = ContentAlignment.MiddleCenter,
                LinkColor = Theme.Success,
                ActiveLinkColor = Theme.Accent,
                Font = Theme.MakeFont(10f)
            };

            layout.Controls.AddRange(new Control[] {
                title, sub,
                Theme.MakeCaption("Kullanıcı adı", w), _txtUser,
                Theme.MakeCaption("Şifre", w), _txtPass,
                btnLogin, lnk });
            Controls.Add(layout);

            AcceptButton = btnLogin; // Enter ile giriş
            btnLogin.Click += (s, e) => DoLogin();
            lnk.LinkClicked += (s, e) => OpenRegister();
        }

        private void DoLogin()
        {
            User user = _users.Login(_txtUser.Text, _txtPass.Text);
            if (user == null)
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı.", "Giriş",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtPass.Clear();
                _txtPass.Focus();
                return;
            }
            LoggedInUser = user;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void OpenRegister()
        {
            using (var frm = new FrmKayit(_users))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    _txtUser.Text = frm.RegisteredUsername; // Kayıt formundan gelen veri
                    _txtPass.Clear();
                    _txtPass.Focus();
                }
            }
        }
    }
}