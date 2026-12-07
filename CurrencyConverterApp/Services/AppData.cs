using System.Collections.Generic;

namespace CurrencyConverterApp.Services
{
    // البيانات المشتركة بين كل الشاشات طول ما البرنامج شغال
    public static class AppData
    {
        private static readonly RatesArchive archive = new RatesArchive();
        private static readonly FavoritesManager favorites = new FavoritesManager();
        private static readonly ConversionService converter = new ConversionService();
        private static readonly RatesImporter importer = new RatesImporter(new JsonRatesReader());
        private static readonly List<string> startupErrors = new List<string>();

        public static RatesArchive Archive { get { return archive; } }
        public static FavoritesManager Favorites { get { return favorites; } }
        public static ConversionService Converter { get { return converter; } }
        public static RatesImporter Importer { get { return importer; } }
        public static List<string> StartupErrors { get { return startupErrors; } }

        // تحميل ملفات مجلد Data أول ما يشتغل البرنامج
        public static void LoadStartupFiles(string folder)
        {
            ImportResult result = importer.ImportFolder(folder, archive);
            startupErrors.AddRange(result.Errors);
        }
    }
}
