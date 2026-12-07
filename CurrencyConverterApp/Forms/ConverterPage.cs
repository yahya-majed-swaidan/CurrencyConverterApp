using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class ConverterPage : BasePage
    {
        // وقت تعبئة القوائم ما بدنا الأحداث تحسب كل شوي
        private bool isLoading;

        public ConverterPage()
        {
            InitializeComponent();
        }

        // التحويل دايماً على أحدث ملف أسعار
        public override void RefreshPage()
        {
            DailyRates latest = AppData.Archive.Latest;
            string oldFrom = cmbFrom.SelectedItem as string;
            string oldTo = cmbTo.SelectedItem as string;

            isLoading = true;
            cmbFrom.Items.Clear();
            cmbTo.Items.Clear();

            if (latest == null)
            {
                lblLatest.Text = "لا توجد أسعار متاحة، قم باستيراد ملفات JSON أولاً";
                txtResult.Clear();
                lblRate.Text = "";
                EnableButtons(false);
                isLoading = false;
                return;
            }

            lblLatest.Text = "أحدث تاريخ للأسعار: " + latest.Date.ToString("yyyy-MM-dd");
            foreach (string code in latest.Codes)
            {
                cmbFrom.Items.Add(code);
                cmbTo.Items.Add(code);
            }

            SelectCode(cmbFrom, oldFrom ?? "USD");
            SelectCode(cmbTo, oldTo ?? "ILS");
            EnableButtons(true);
            isLoading = false;

            UpdateResult(false);
        }

        // بتنادى من شاشة المفضلة
        public void SetPair(string from, string to)
        {
            DailyRates latest = AppData.Archive.Latest;
            if (latest == null || !latest.HasCurrency(from) || !latest.HasCurrency(to))
            {
                UiHelper.ShowWarning("إحدى عملتي الزوج غير موجودة في أحدث ملف أسعار");
                return;
            }

            isLoading = true;
            SelectCode(cmbFrom, from);
            SelectCode(cmbTo, to);
            isLoading = false;

            UpdateResult(false);
        }

        private static void SelectCode(ComboBox combo, string code)
        {
            int index = combo.Items.IndexOf(code);
            if (index < 0 && combo.Items.Count > 0)
                index = 0;
            combo.SelectedIndex = index;
        }

        private void EnableButtons(bool enabled)
        {
            btnSwap.Enabled = enabled;
            btnConvert.Enabled = enabled;
            btnAddFavorite.Enabled = enabled;
        }

        private bool TryReadAmount(out decimal amount)
        {
            // إذا المستخدم كتب أرقام عربية (١٢٣) بنحولها لإنجليزية
            string text = txtAmount.Text.Trim().Replace('٫', '.');
            char[] chars = text.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                if (chars[i] >= '٠' && chars[i] <= '٩')
                    chars[i] = (char)('0' + (chars[i] - '٠'));
            }

            return decimal.TryParse(new string(chars), NumberStyles.Number, CultureInfo.InvariantCulture, out amount)
                   && amount >= 0;
        }

        // showMessages = true لما يضغط زر تحويل، false لما يتغير أي مدخل
        private void UpdateResult(bool showMessages)
        {
            errorProvider.SetError(txtAmount, "");
            DailyRates latest = AppData.Archive.Latest;
            string from = cmbFrom.SelectedItem as string;
            string to = cmbTo.SelectedItem as string;

            if (latest == null || from == null || to == null)
            {
                txtResult.Clear();
                lblRate.Text = "";
                if (showMessages)
                    UiHelper.ShowWarning("اختر العملتين أولاً");
                return;
            }

            try
            {
                decimal unitRate = AppData.Converter.GetRate(from, to, latest);
                lblRate.Text = "1 " + from + " = " + unitRate.ToString("0.000000") + " " + to;

                decimal amount;
                if (!TryReadAmount(out amount))
                {
                    txtResult.Clear();
                    if (txtAmount.Text.Trim().Length > 0 || showMessages)
                        errorProvider.SetError(txtAmount, "أدخل مبلغاً رقمياً أكبر من أو يساوي صفر");

                    if (showMessages)
                    {
                        UiHelper.ShowError("المبلغ غير صحيح، أدخل قيمة رقمية غير سالبة");
                        txtAmount.Focus();
                    }
                    return;
                }

                decimal result = AppData.Converter.Convert(amount, from, to, latest);
                txtResult.Text = result.ToString("0.0000") + " " + to;
            }
            catch (KeyNotFoundException ex)
            {
                txtResult.Clear();
                UiHelper.ShowError(ex.Message);
            }
            catch (OverflowException)
            {
                txtResult.Clear();
                UiHelper.ShowError("المبلغ كبير جداً");
            }
        }

        private void Inputs_Changed(object sender, EventArgs e)
        {
            if (!isLoading)
                UpdateResult(false);
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            UpdateResult(true);
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            isLoading = true;
            int fromIndex = cmbFrom.SelectedIndex;
            cmbFrom.SelectedIndex = cmbTo.SelectedIndex;
            cmbTo.SelectedIndex = fromIndex;
            isLoading = false;

            UpdateResult(false);
        }

        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            string from = cmbFrom.SelectedItem as string;
            string to = cmbTo.SelectedItem as string;

            if (from == null || to == null)
            {
                UiHelper.ShowWarning("اختر العملتين أولاً");
                return;
            }

            if (from == to)
            {
                UiHelper.ShowWarning("لا يمكن إضافة زوج من نفس العملة");
                return;
            }

            if (AppData.Favorites.Add(from, to))
                UiHelper.ShowInfo("تمت إضافة الزوج (" + from + " إلى " + to + ") للمفضلة");
            else
                UiHelper.ShowWarning("هذا الزوج موجود مسبقاً في المفضلة");
        }
    }
}
