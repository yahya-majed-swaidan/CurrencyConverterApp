using System.Collections.Generic;

namespace CurrencyConverterApp.Models
{
    // نفس شكل ملف الـ JSON بالضبط، بنستخدمه بس وقت القراءة
    // بعدها بنحوله لـ DailyRates
    public class RateFile
    {
        public string Date { get; set; }
        public string Base { get; set; }
        public Dictionary<string, decimal> Rates { get; set; }
    }
}
