using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    // أشياء مشتركة بين الشاشات: الألوان، تنسيق الجداول، رسائل عربية من اليمين
    public static class UiHelper
    {
        public static readonly Color MenuColor = Color.FromArgb(28, 55, 90);
        public static readonly Color ActiveColor = Color.FromArgb(44, 98, 148);
        public static readonly Color LightRowColor = Color.FromArgb(240, 245, 251);

        private const MessageBoxOptions RtlOptions = MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign;

        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.GridColor = Color.FromArgb(222, 228, 236);
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = MenuColor;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = MenuColor;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(207, 224, 243);
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.AlternatingRowsDefaultCellStyle.BackColor = LightRowColor;

            foreach (DataGridViewColumn column in grid.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        public static void ShowInfo(string text)
        {
            MessageBox.Show(text, "معلومة", MessageBoxButtons.OK, MessageBoxIcon.Information,
                            MessageBoxDefaultButton.Button1, RtlOptions);
        }

        public static void ShowWarning(string text)
        {
            MessageBox.Show(text, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning,
                            MessageBoxDefaultButton.Button1, RtlOptions);
        }

        public static void ShowError(string text)
        {
            MessageBox.Show(text, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error,
                            MessageBoxDefaultButton.Button1, RtlOptions);
        }

        public static bool Confirm(string text)
        {
            return MessageBox.Show(text, "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                                   MessageBoxDefaultButton.Button2, RtlOptions) == DialogResult.Yes;
        }
    }
}
