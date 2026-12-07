using System;

namespace CurrencyConverterApp.Forms
{
    // بيانات الحدث لما المستخدم يختار زوج من المفضلة
    public class PairSelectedEventArgs : EventArgs
    {
        public PairSelectedEventArgs(string fromCurrency, string toCurrency)
        {
            FromCurrency = fromCurrency;
            ToCurrency = toCurrency;
        }

        public string FromCurrency { get; private set; }
        public string ToCurrency { get; private set; }
    }
}
