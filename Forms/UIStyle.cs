using System.Drawing;
using System.Windows.Forms;

namespace BookManagementSystem.Forms
{
    /// <summary>
    /// 统一界面样式帮助类
    /// 作用：统一颜色、字体、按钮和表格风格
    /// </summary>
    public static class UIStyle
    {
        public static readonly Color PrimaryBlue = Color.FromArgb(0, 102, 204);
        public static readonly Color LightBlue = Color.FromArgb(245, 249, 255);
        public static readonly Font TitleFont = new Font("微软雅黑", 16F, FontStyle.Bold);
        public static readonly Font NormalFont = new Font("微软雅黑", 10.5F, FontStyle.Regular);
        public static readonly Font ValueFont = new Font("微软雅黑", 22F, FontStyle.Bold);

        public static void SetPrimaryButton(Button button)
        {
            button.BackColor = PrimaryBlue;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = NormalFont;
            button.Cursor = Cursors.Hand;
        }

        public static void SetSecondaryButton(Button button)
        {
            button.BackColor = Color.White;
            button.ForeColor = PrimaryBlue;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = PrimaryBlue;
            button.Font = NormalFont;
            button.Cursor = Cursors.Hand;
        }

        public static void SetTextBox(TextBox textBox)
        {
            textBox.Font = NormalFont;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.BackColor = Color.White;
        }

        public static void SetComboBox(ComboBox comboBox)
        {
            comboBox.Font = NormalFont;
            comboBox.FlatStyle = FlatStyle.Flat;
            comboBox.BackColor = Color.White;
        }

        public static void SetPanel(Panel panel)
        {
            panel.BackColor = Color.White;
            panel.BorderStyle = BorderStyle.FixedSingle;
        }

        public static void SetGrid(DataGridView dgv)
        {
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.ReadOnly = true;
            dgv.MultiSelect = false;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersHeight = 36;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = PrimaryBlue;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersDefaultCellStyle.Font = NormalFont;
            dgv.DefaultCellStyle.Font = NormalFont;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(225, 238, 255);
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgv.RowTemplate.Height = 30;
        }
    }
}
