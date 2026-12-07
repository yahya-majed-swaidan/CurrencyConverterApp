using System;
using System.Collections.Generic;
using System.Linq;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    // إحصاءات فترة التحليل: عدد الأيام، أدنى، أعلى، المتوسط
    public class RateStatistics
    {
        public RateStatistics(List<RatePoint> points)
        {
            if (points == null || points.Count == 0)
                throw new ArgumentException("لا توجد نقاط لحساب الإحصاءات");

            Count = points.Count;
            Min = points.Min(p => p.Rate);
            Max = points.Max(p => p.Rate);
            Average = points.Average(p => p.Rate);
        }

        public int Count { get; private set; }
        public decimal Min { get; private set; }
        public decimal Max { get; private set; }
        public decimal Average { get; private set; }
    }
}
