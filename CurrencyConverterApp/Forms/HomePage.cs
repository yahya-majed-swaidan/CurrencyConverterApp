using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class HomePage : BasePage
    {
        public HomePage()
        {
            InitializeComponent();
        }

        public override void RefreshPage()
        {
            RatesArchive archive = AppData.Archive;
            if (archive.Count == 0)
            {
                lblArchive.Text = "لا توجد أسعار محمّلة حالياً";
                return;
            }

            lblArchive.Text = string.Format("الأيام المتوفرة: {0}  (من {1} إلى {2})",
                archive.Count,
                archive.Dates[0].ToString("yyyy-MM-dd"),
                archive.Dates[archive.Count - 1].ToString("yyyy-MM-dd"));
        }
    }
}
