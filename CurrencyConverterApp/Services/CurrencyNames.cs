using System.Collections.Generic;

namespace CurrencyConverterApp.Services
{
    // أسماء العملات بالعربي لعرضها بالجدول
    public static class CurrencyNames
    {
        private static readonly Dictionary<string, string> names = new Dictionary<string, string>
        {
            { "USD", "دولار أمريكي" },
            { "ILS", "شيكل" },
            { "JOD", "دينار أردني" },
            { "EGP", "جنيه مصري" },
            { "SAR", "ريال سعودي" },
            { "AED", "درهم إماراتي" },
            { "KWD", "دينار كويتي" },
            { "QAR", "ريال قطري" },
            { "BHD", "دينار بحريني" },
            { "OMR", "ريال عماني" },
            { "TRY", "ليرة تركية" }
        };

        public static string GetName(string code)
        {
            string name;
            if (names.TryGetValue(code, out name))
                return name;
            return code; // عملة مش معروفة: بنعرض الرمز
        }
    }
}
