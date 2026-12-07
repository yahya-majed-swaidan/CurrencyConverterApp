using System;
using System.Collections.Generic;

namespace CurrencyConverterApp.Models
{
    // أسعار يوم واحد (كل ملف JSON = يوم)
    public class DailyRates
    {
        private readonly DateTime date;
        private readonly string baseCurrency;
        private readonly Dictionary<string, decimal> rates;

        public DailyRates(DateTime date, string baseCurrency, Dictionary<string, decimal> rates)
        {
            this.date = date.Date;
            this.baseCurrency = baseCurrency;
            // نسخة خاصة من القاموس عشان ما حدا يعدل عليه من برا الكلاس
            this.rates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            foreach (KeyValuePair<string, decimal> item in rates)
            {
                this.rates[item.Key.Trim().ToUpper()] = item.Value;
            }
        }

        public DateTime Date
        {
            get { return date; }
        }

        public string BaseCurrency
        {
            get { return baseCurrency; }
        }

        public int Count
        {
            get { return rates.Count; }
        }

        public IEnumerable<string> Codes
        {
            get { return rates.Keys; }
        }

        public bool HasCurrency(string code)
        {
            return code != null && rates.ContainsKey(code);
        }

        public decimal GetRate(string code)
        {
            decimal value;
            if (code == null || !rates.TryGetValue(code, out value))
            {
                throw new KeyNotFoundException("العملة " + code + " غير موجودة في أسعار يوم " + date.ToString("yyyy-MM-dd"));
            }
            return value;
        }
    }
}
