namespace CurrencyConverterApp.Models
{
    // صف في جدول الأسعار (الرمز - العملة - لكل دولار)
    public class RateRow
    {
        public RateRow(string code, string name, decimal rate)
        {
            Code = code;
            Name = name;
            Rate = rate;
        }

        public string Code { get; private set; }
        public string Name { get; private set; }
        public decimal Rate { get; private set; }
    }
}
