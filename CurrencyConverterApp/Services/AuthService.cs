namespace CurrencyConverterApp.Services
{
    // بيانات الدخول ثابتة حسب وثيقة المشروع
    public class AuthService
    {
        private const string ValidUser = "Admin";
        private const string ValidPassword = "123";

        public bool Login(string userName, string password)
        {
            return userName == ValidUser && password == ValidPassword;
        }
    }
}
