using System;
using System.Collections.Generic;
using System.IO;

namespace CurrencyConverterApp.Services
{
    public class ImportResult
    {
        public ImportResult()
        {
            Errors = new List<string>();
        }

        public int LoadedCount { get; set; }
        public int ReplacedCount { get; set; }
        public DateTime? LastDate { get; set; }
        public List<string> Errors { get; private set; }
    }

    // بيستورد مجموعة ملفات للأرشيف. الملف الغلط ما بيوقف الباقي، بس بنسجل الخطأ
    public class RatesImporter
    {
        private readonly IRatesReader reader;

        public RatesImporter(IRatesReader reader)
        {
            this.reader = reader;
        }

        public ImportResult Import(IEnumerable<string> files, RatesArchive archive)
        {
            ImportResult result = new ImportResult();

            foreach (string file in files)
            {
                try
                {
                    Models.DailyRates day = reader.Read(file);
                    if (archive.AddOrReplace(day))
                        result.ReplacedCount++;

                    result.LoadedCount++;
                    result.LastDate = day.Date;
                }
                catch (RatesFileException ex)
                {
                    result.Errors.Add(ex.Message);
                }
            }

            return result;
        }

        public ImportResult ImportFolder(string folder, RatesArchive archive)
        {
            if (!Directory.Exists(folder))
            {
                ImportResult empty = new ImportResult();
                empty.Errors.Add("مجلد البيانات غير موجود: " + folder);
                return empty;
            }

            return Import(Directory.GetFiles(folder, "*.json"), archive);
        }
    }
}
