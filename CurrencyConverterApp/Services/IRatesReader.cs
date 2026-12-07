using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    // أي كلاس بيقرأ ملف أسعار لازم يطبق هاي الواجهة
    // (اليوم JSON، وممكن بعدين نضيف CSV أو XML بدون ما نغير باقي البرنامج)
    public interface IRatesReader
    {
        DailyRates Read(string filePath);
    }
}
