using System;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    // منطق التحويل لحاله، مفصول عن الأزرار والشاشات
    public class ConversionService
    {
        // سعر وحدة وحدة من العملة المصدر بالعملة الهدف
        public decimal GetRate(string from, string to, DailyRates day)
        {
            if (day == null)
                throw new InvalidOperationException("لا توجد أسعار متاحة");

            decimal fromRate = day.GetRate(from);
            decimal toRate = day.GetRate(to);
            return toRate / fromRate;
        }

        // الناتج = المبلغ × (سعر العملة الهدف ÷ سعر العملة المصدر)
        public decimal Convert(decimal amount, string from, string to, DailyRates day)
        {
            if (amount < 0)
                throw new ArgumentException("المبلغ لا يمكن أن يكون سالباً");

            return amount * GetRate(from, to, day);
        }
    }
}
