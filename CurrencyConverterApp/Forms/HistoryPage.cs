using System;
using System.Collections.Generic;
using System.Windows.Forms.DataVisualization.Charting;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class HistoryPage : BasePage
    {
        private bool datesSet;

        public HistoryPage()
        {
            InitializeComponent();
        }

        public override void RefreshPage()
        {
            string oldCode = cmbCurrency.SelectedItem as string;

            cmbCurrency.Items.Clear();
            foreach (string code in AppData.Archive.GetAllCurrencies())
            {
                if (code != "USD")
                    cmbCurrency.Items.Add(code);
            }

            int index = cmbCurrency.Items.IndexOf(oldCode ?? "ILS");
            if (index < 0 && cmbCurrency.Items.Count > 0)
                index = 0;
            cmbCurrency.SelectedIndex = index;

            // أول مرة: الفترة من أول يوم لآخر يوم بالأرشيف
            if (!datesSet && AppData.Archive.Count > 0)
            {
                dtpFrom.Value = AppData.Archive.Dates[0];
                dtpTo.Value = AppData.Archive.Dates[AppData.Archive.Count - 1];
                datesSet = true;
            }
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date;
            string code = cmbCurrency.SelectedItem as string;

            if (from > to)
            {
                UiHelper.ShowWarning("تاريخ البداية يجب أن يكون قبل تاريخ النهاية أو مساوياً له");
                return;
            }

            if (code == null)
            {
                UiHelper.ShowWarning("اختر العملة أولاً");
                return;
            }

            List<RatePoint> points = AppData.Archive.GetHistory(code, from, to);
            Series series = chartHistory.Series["Rates"];
            series.Points.Clear();

            if (points.Count == 0)
            {
                lblStats.Text = "لا توجد بيانات للفترة المحددة";
                UiHelper.ShowWarning("لا توجد أسعار للعملة " + code + " بين " +
                                     from.ToString("yyyy-MM-dd") + " و " + to.ToString("yyyy-MM-dd"));
                return;
            }

            // بس الأيام اللي إلها ملف، الأيام الناقصة ما بنعبيها بقيم من عنا
            foreach (RatePoint point in points)
            {
                int i = series.Points.AddY((double)point.Rate);
                series.Points[i].AxisLabel = point.Date.ToString("dd-MM");
                series.Points[i].ToolTip = point.Date.ToString("yyyy-MM-dd") + "\n" + point.Rate.ToString("0.0000");
            }

            chartHistory.ChartAreas[0].RecalculateAxesScale();

            RateStatistics stats = new RateStatistics(points);
            lblStats.Text = string.Format("عدد الأيام: {0}   |   أدنى: {1:0.0000}   |   أعلى: {2:0.0000}   |   المتوسط: {3:0.0000}",
                                          stats.Count, stats.Min, stats.Max, stats.Average);
        }
    }
}
