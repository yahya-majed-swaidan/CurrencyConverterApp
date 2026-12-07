using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class RatesPage : BasePage
    {
        private bool loadingDates;

        public RatesPage()
        {
            InitializeComponent();
            gridRates.AutoGenerateColumns = false;   // الأعمدة الثلاثة بس، بدون أعمدة زيادة
            UiHelper.StyleGrid(gridRates);
            // ملاحظة: تنسيق عمود السعر "‎0.0000" (بالـ Designer)
            // الحرف ‎ (LRM) بيخلي الأرقام تنعرض 3.2839 مش ٣٫٢٨٣٩ لأن الجدول من اليمين لليسار
        }

        public override void RefreshPage()
        {
            DateTime? selected = null;
            if (cmbDate.SelectedItem is DateTime)
                selected = (DateTime)cmbDate.SelectedItem;

            LoadDates(selected);
        }

        // تعبئة قائمة التواريخ من الأرشيف. العناصر DateTime والعرض بالـ FormatString
        private void LoadDates(DateTime? dateToSelect)
        {
            loadingDates = true;
            cmbDate.Items.Clear();
            foreach (DateTime date in AppData.Archive.Dates)
            {
                cmbDate.Items.Add(date);
            }
            loadingDates = false;

            if (cmbDate.Items.Count == 0)
            {
                ShowRates(null);
                return;
            }

            int index = -1;
            if (dateToSelect.HasValue)
                index = cmbDate.Items.IndexOf(dateToSelect.Value);
            if (index < 0)
                index = cmbDate.Items.Count - 1;   // أحدث يوم

            cmbDate.SelectedIndex = index;
        }

        private void cmbDate_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loadingDates || !(cmbDate.SelectedItem is DateTime))
                return;

            ShowRates(AppData.Archive.GetByDate((DateTime)cmbDate.SelectedItem));
        }

        private void ShowRates(DailyRates day)
        {
            if (day == null || day.Count == 0)
            {
                gridRates.DataSource = null;
                lblCount.Text = "لا توجد أسعار لعرضها، استخدم زر استيراد JSON لإضافة ملفات";
                lblDataDate.Text = "";
                return;
            }

            List<RateRow> rows = new List<RateRow>();
            foreach (string code in day.Codes)
            {
                rows.Add(new RateRow(code, CurrencyNames.GetName(code), day.GetRate(code)));
            }

            gridRates.DataSource = rows;
            lblCount.Text = "عدد العملات: " + rows.Count;
            lblDataDate.Text = "تاريخ البيانات: " + day.Date.ToString("yyyy-MM-dd");
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "اختر ملفات الأسعار";
                dialog.Filter = "ملفات JSON (*.json)|*.json";
                dialog.Multiselect = true;

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                ImportResult result = AppData.Importer.Import(dialog.FileNames, AppData.Archive);
                LoadDates(result.LastDate);
                ShowImportMessage(result);
            }
        }

        private static void ShowImportMessage(ImportResult result)
        {
            StringBuilder message = new StringBuilder();
            message.AppendLine("تم استيراد " + result.LoadedCount + " ملف بنجاح.");

            if (result.ReplacedCount > 0)
                message.AppendLine("منها " + result.ReplacedCount + " يوم كان موجوداً وتم تحديث أسعاره.");

            if (result.Errors.Count > 0)
            {
                message.AppendLine();
                message.AppendLine("ملفات لم يتم استيرادها:");
                foreach (string error in result.Errors)
                    message.AppendLine("- " + error);

                UiHelper.ShowWarning(message.ToString());
            }
            else
            {
                UiHelper.ShowInfo(message.ToString());
            }
        }
    }
}
