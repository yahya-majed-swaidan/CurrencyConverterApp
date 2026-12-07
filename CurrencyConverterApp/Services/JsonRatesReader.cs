using System;
using System.Globalization;
using System.Web.Script.Serialization;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    // قراءة ملفات JSON باستخدام JavaScriptSerializer
    // (موجود جاهز بـ .NET Framework بمكتبة System.Web.Extensions، ما بيحتاج NuGet)
    public class JsonRatesReader : RatesReaderBase
    {
        private readonly JavaScriptSerializer serializer = new JavaScriptSerializer();

        protected override DailyRates Parse(string content, string filePath)
        {
            RateFile file;
            try
            {
                file = serializer.Deserialize<RateFile>(content);
            }
            catch (Exception)
            {
                throw new RatesFileException(filePath, "صيغة JSON غير صحيحة");
            }

            if (file == null)
            {
                throw new RatesFileException(filePath, "الملف لا يحتوي على بيانات");
            }

            DateTime date;
            if (!DateTime.TryParseExact(file.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out date))
            {
                throw new RatesFileException(filePath, "التاريخ غير صحيح، الصيغة المطلوبة yyyy-MM-dd");
            }

            if (file.Rates == null || file.Rates.Count == 0)
            {
                throw new RatesFileException(filePath, "لا توجد أسعار في الملف");
            }

            return new DailyRates(date, file.Base, file.Rates);
        }
    }
}
