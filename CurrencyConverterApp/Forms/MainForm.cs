using System;
using System.Windows.Forms;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class MainForm : Form
    {
        private const int MenuOpenWidth = 190;
        private const int MenuClosedWidth = 55;
        private bool menuOpen = true;

        private HomePage homePage;
        private RatesPage ratesPage;
        private ConverterPage converterPage;
        private FavoritesPage favoritesPage;
        private HistoryPage historyPage;
        private BasePage currentPage;

        public MainForm()
        {
            InitializeComponent();
        }

        // Program.cs بيشيك عليها: إذا true بيرجع لشاشة الدخول
        public bool LoggedOut { get; private set; }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // الصفحات بتنعمل مرة وحدة وبنضل نستخدمها
            homePage = new HomePage();
            ratesPage = new RatesPage();
            converterPage = new ConverterPage();
            favoritesPage = new FavoritesPage();
            historyPage = new HistoryPage();
            favoritesPage.PairSelected += favoritesPage_PairSelected;

            ShowPage(homePage, btnHome);

            if (AppData.StartupErrors.Count > 0)
            {
                UiHelper.ShowWarning("بعض ملفات الأسعار لم يتم تحميلها:\n\n" + string.Join("\n", AppData.StartupErrors));
            }
            else if (AppData.Archive.Count == 0)
            {
                UiHelper.ShowWarning("لا توجد ملفات أسعار في مجلد Data.\nيمكنك استيراد الملفات من شاشة أسعار العملات.");
            }
        }

        // عرض Form داخل Panel: لازم TopLevel = false وبدون إطار
        private void ShowPage(BasePage page, Button menuButton)
        {
            if (currentPage != page)
            {
                panelContent.Controls.Clear();
                page.TopLevel = false;
                page.FormBorderStyle = FormBorderStyle.None;
                page.Dock = DockStyle.Fill;
                panelContent.Controls.Add(page);
                page.Show();
                currentPage = page;
            }

            page.RefreshPage();
            HighlightButton(menuButton);
        }

        private void HighlightButton(Button selected)
        {
            foreach (Control control in panelMenu.Controls)
            {
                if (control is Button && control != btnMenu)
                    control.BackColor = UiHelper.MenuColor;
            }
            selected.BackColor = UiHelper.ActiveColor;
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            menuOpen = !menuOpen;
            panelMenu.Width = menuOpen ? MenuOpenWidth : MenuClosedWidth;
            btnMenu.Text = menuOpen ? "القائمة" : "☰";

            foreach (Control control in panelMenu.Controls)
            {
                if (control != btnMenu)
                    control.Visible = menuOpen;
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            ShowPage(homePage, btnHome);
        }

        private void btnRates_Click(object sender, EventArgs e)
        {
            ShowPage(ratesPage, btnRates);
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            ShowPage(converterPage, btnConvert);
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            ShowPage(favoritesPage, btnFavorites);
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            ShowPage(historyPage, btnHistory);
        }

        private void favoritesPage_PairSelected(object sender, PairSelectedEventArgs e)
        {
            ShowPage(converterPage, btnConvert);
            converterPage.SetPair(e.FromCurrency, e.ToCurrency);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (!UiHelper.Confirm("هل تريد تسجيل الخروج؟ سيتم مسح قائمة المفضلة."))
                return;

            AppData.Favorites.Clear();
            LoggedOut = true;
            Close();
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            // الصفحات اللي مش معروضة ما بتنحذف لحالها مع الفورم
            homePage.Dispose();
            ratesPage.Dispose();
            converterPage.Dispose();
            favoritesPage.Dispose();
            historyPage.Dispose();
        }
    }
}
