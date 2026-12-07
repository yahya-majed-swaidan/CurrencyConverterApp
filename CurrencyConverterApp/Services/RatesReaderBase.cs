using System;
using System.IO;
using System.Text;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    // كلاس مجرد (abstract): فيه الخطوات المشتركة لقراءة أي ملف أسعار
    // قراءة النص والتحقق من البيانات هون، أما تحويل النص لكائن (Parse)
    // فكل نوع ملف بيعمله بطريقته
    public abstract class RatesReaderBase : IRatesReader
    {
        public DailyRates Read(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new RatesFileException(filePath, "الملف غير موجود");
            }

            string content;
            try
            {
                content = File.ReadAllText(filePath, Encoding.UTF8);
            }
            catch (IOException ex)
            {
                throw new RatesFileException(filePath, "تعذرت قراءة الملف (" + ex.Message + ")");
            }
            catch (UnauthorizedAccessException)
            {
                throw new RatesFileException(filePath, "لا توجد صلاحية لقراءة الملف");
            }

            if (string.IsNullOrWhiteSpace(content))
            {
                throw new RatesFileException(filePath, "الملف فارغ");
            }

            DailyRates rates = Parse(content, filePath);
            Validate(rates, filePath);
            return rates;
        }

        protected abstract DailyRates Parse(string content, string filePath);

        protected virtual void Validate(DailyRates rates, string filePath)
        {
            if (!"USD".Equals(rates.BaseCurrency, StringComparison.OrdinalIgnoreCase))
            {
                throw new RatesFileException(filePath, "العملة المرجعية يجب أن تكون USD");
            }

            if (!rates.HasCurrency("USD") || rates.GetRate("USD") != 1m)
            {
                throw new RatesFileException(filePath, "سعر الدولار USD يجب أن يكون موجوداً ويساوي 1");
            }

            foreach (string code in rates.Codes)
            {
                if (rates.GetRate(code) <= 0)
                {
                    throw new RatesFileException(filePath, "سعر العملة " + code + " يجب أن يكون أكبر من صفر");
                }
            }
        }
    }
}
