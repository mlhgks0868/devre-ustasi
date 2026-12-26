using System;
using System.Drawing;
using System.Windows.Forms;
using DevreUstasi.Core.Interfaces;
using DevreUstasi.WinForms.Controls;

namespace DevreUstasi.WinForms.Forms
{
    public partial class FrmKayit : Form
    {
        private readonly IUserRepository _users;
        private TextBox _txtUser, _txtPass, _txtPass2;

        public string RegisteredUsername { get; private set; }

        public FrmKayit(IUserRepository users)
        {
            InitializeComponent();
            _users = users;
            BuildUi();
        }

        private void BuildUi()
        {
            const int w = 340;
            Text = "Devre Ustası - Kayıt";
            ClientSize = new Size(420, 500);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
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
                Text = "YENİ HESAP",
                ForeColor = Theme.Success,
                Font = Theme.MakeFont(22f, FontStyle.Bold),
                Width = w,
                Height = 50,
                TextAlign = ContentAlignment.MiddleCenter
            };

            _txtUser = Theme.MakeTextBox(w);
            _txtPass = Theme.MakeTextBox(w);
            _txtPass2 = Theme.MakeTextBox(w);
            _txtPass.UseSystemPasswordChar = _txtPass2.UseSystemPasswordChar = true;

            var btnRegister = Theme.MakeButton("KAYIT OL", Theme.Success);
            btnRegister.Width = w;
            btnRegister.Margin = new Padding(0, 22, 0, 8);
            var btnCancel = Theme.MakeButton("İPTAL", Theme.TextDim);
            btnCancel.Width = w;
            btnCancel.DialogResult = DialogResult.Cancel;

            layout.Controls.AddRange(new Control[] {
                title,
                Theme.MakeCaption("Kullanıcı adı (en az 3 karakter)", w), _txtUser,
                Theme.MakeCaption("Şifre (en az 4 karakter)", w), _txtPass,
                Theme.MakeCaption("Şifre tekrar", w), _txtPass2,
                btnRegister, btnCancel });
            Controls.Add(layout);

            AcceptButton = btnRegister;
            CancelButton = btnCancel;
            btnRegister.Click += (s, e) => DoRegister();
        }

        private void DoRegister()
        {
            if (_txtPass.Text != _txtPass2.Text)
            {
                MessageBox.Show("Şifreler eşleşmiyor.", "Kayıt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                var user = _users.Register(_txtUser.Text, _txtPass.Text);
                RegisteredUsername = user.Username;
                MessageBox.Show("Hesap oluşturuldu! Şimdi giriş yapabilirsin.", "Kayıt",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Kayıt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}