using System;
using System.Collections.Generic;

namespace CurrencyConverterApp.Services
{
    // المفضلة بالذاكرة بس (ما في ملف)، كل زوج Tuple<من, إلى>
    public class FavoritesManager
    {
        private readonly List<Tuple<string, string>> pairs = new List<Tuple<string, string>>();

        public IList<Tuple<string, string>> Pairs
        {
            get { return pairs.AsReadOnly(); }
        }

        public int Count
        {
            get { return pairs.Count; }
        }

        public bool Contains(string from, string to)
        {
            // Tuple بيقارن القيم مش المرجع، فـ Contains بتشتغل مباشرة
            return pairs.Contains(Tuple.Create(from, to));
        }

        // false إذا الزوج موجود من قبل
        public bool Add(string from, string to)
        {
            if (Contains(from, to))
                return false;

            pairs.Add(Tuple.Create(from, to));
            return true;
        }

        public bool Remove(Tuple<string, string> pair)
        {
            return pairs.Remove(pair);
        }

        public void Clear()
        {
            pairs.Clear();
        }
    }
}
