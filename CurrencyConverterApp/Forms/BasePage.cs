using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    // الأب لكل الصفحات اللي بتنعرض داخل الـ Panel بالشاشة الرئيسية
    // الشاشة الرئيسية بتتعامل مع أي صفحة على إنها BasePage وبتنادي RefreshPage
    // وكل صفحة بتنفذها بطريقتها (Polymorphism)
    public class BasePage : Form
    {
        public virtual void RefreshPage()
        {
        }
    }
}
