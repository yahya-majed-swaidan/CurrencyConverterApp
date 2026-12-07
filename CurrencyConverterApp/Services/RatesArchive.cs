using System;
using System.Collections.Generic;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    // أرشيف الأيام: SortedList مرتبة حسب التاريخ تلقائياً
    // فأحدث يوم دايماً آخر عنصر، والتحليل التاريخي بيطلع مرتب بدون Sort
    public class RatesArchive
    {
        private readonly SortedList<DateTime, DailyRates> days = new SortedList<DateTime, DailyRates>();

        public int Count
        {
            get { return days.Count; }
        }

        public IList<DateTime> Dates
        {
            get { return days.Keys; }
        }

        public DailyRates Latest
        {
            get
            {
                if (days.Count == 0)
                    return null;
                return days.Values[days.Count - 1];
            }
        }

        // بترجع true إذا اليوم كان موجود وانستبدل
        public bool AddOrReplace(DailyRates day)
        {
            bool exists = days.ContainsKey(day.Date);
            days[day.Date] = day;
            return exists;
        }

        public DailyRates GetByDate(DateTime date)
        {
            DailyRates day;
            days.TryGetValue(date.Date, out day);
            return day;
        }

        // أسعار عملة معينة بين تاريخين (بس الأيام الموجودة فعلاً، ما منخترع أيام ناقصة)
        public List<RatePoint> GetHistory(string code, DateTime from, DateTime to)
        {
            List<RatePoint> points = new List<RatePoint>();
            foreach (KeyValuePair<DateTime, DailyRates> item in days)
            {
                if (item.Key < from.Date || item.Key > to.Date)
                    continue;

                if (item.Value.HasCurrency(code))
                {
                    points.Add(new RatePoint(item.Key, item.Value.GetRate(code)));
                }
            }
            return points;
        }

        // كل العملات الموجودة بالأرشيف بدون تكرار
        public List<string> GetAllCurrencies()
        {
            List<string> codes = new List<string>();
            foreach (DailyRates day in days.Values)
            {
                foreach (string code in day.Codes)
                {
                    if (!codes.Contains(code))
                        codes.Add(code);
                }
            }
            return codes;
        }
    }
}
