using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class FavoritesPage : BasePage
    {
        // الشاشة الرئيسية بتسمع لهاد الحدث وبتفتح شاشة التحويل
        public event EventHandler<PairSelectedEventArgs> PairSelected;

        public FavoritesPage()
        {
            InitializeComponent();
            gridFavorites.AutoGenerateColumns = false;
            UiHelper.StyleGrid(gridFavorites);
        }

        public override void RefreshPage()
        {
            // لازم null أول عشان الجدول يعيد قراءة القائمة
            gridFavorites.DataSource = null;
            gridFavorites.DataSource = new List<Tuple<string, string>>(AppData.Favorites.Pairs);

            bool hasItems = AppData.Favorites.Count > 0;
            btnUse.Enabled = hasItems;
            btnDelete.Enabled = hasItems;
            lblHint.Text = hasItems
                ? "انقر نقراً مزدوجاً على الصف لاستخدام الزوج"
                : "لا توجد أزواج مفضلة حالياً، يمكنك إضافتها من شاشة تحويل العملات";
        }

        private Tuple<string, string> GetSelectedPair()
        {
            if (gridFavorites.CurrentRow == null)
                return null;
            return gridFavorites.CurrentRow.DataBoundItem as Tuple<string, string>;
        }

        private void UsePair(Tuple<string, string> pair)
        {
            if (pair == null)
            {
                UiHelper.ShowWarning("اختر زوجاً من الجدول أولاً");
                return;
            }

            if (PairSelected != null)
                PairSelected(this, new PairSelectedEventArgs(pair.Item1, pair.Item2));
        }

        private void btnUse_Click(object sender, EventArgs e)
        {
            UsePair(GetSelectedPair());
        }

        private void gridFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // RowIndex = -1 يعني النقر على رأس العمود
            if (e.RowIndex < 0)
                return;

            UsePair(gridFavorites.Rows[e.RowIndex].DataBoundItem as Tuple<string, string>);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Tuple<string, string> pair = GetSelectedPair();
            if (pair == null)
            {
                UiHelper.ShowWarning("اختر زوجاً من الجدول أولاً");
                return;
            }

            AppData.Favorites.Remove(pair);
            RefreshPage();
        }
    }
}
