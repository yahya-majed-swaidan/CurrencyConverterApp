using System;
using System.IO;

namespace CurrencyConverterApp.Services
{
    // استثناء خاص بأخطاء ملفات الأسعار، بيحمل اسم الملف مع سبب الخطأ
    public class RatesFileException : Exception
    {
        public RatesFileException(string filePath, string reason)
            : base(Path.GetFileName(filePath) + ": " + reason)
        {
            FilePath = filePath;
        }

        public string FilePath { get; private set; }
    }
}
