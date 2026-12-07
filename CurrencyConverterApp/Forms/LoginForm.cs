using System;
using System.Windows.Forms;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AuthService auth = new AuthService();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();
            string password = txtPassword.Text;

            if (user.Length == 0 || password.Length == 0)
            {
                UiHelper.ShowWarning("الرجاء إدخال اسم المستخدم وكلمة المرور");
                return;
            }

            if (auth.Login(user, password))
            {
                DialogResult = DialogResult.OK;   // Program.cs بيفتح الشاشة الرئيسية
                Close();
            }
            else
            {
                UiHelper.ShowError("اسم المستخدم أو كلمة المرور غير صحيحة");
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
    }
}
