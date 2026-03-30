using System;
using System.Drawing;
using System.Windows.Forms;
using BookManagementSystem.DAL;

namespace BookManagementSystem.Forms
{
    /// <summary>
    /// 数据统计窗体
    /// 作用：统计图书总数、已借出数量、未借出数量
    /// </summary>
    public class FrmStatistics : Form
    {
        private Panel pnlHeader;
        private Panel pnlContent;
        private Panel pnlTotalCard;
        private Panel pnlBorrowedCard;
        private Panel pnlAvailableCard;
        private Label lblTitle;
        private Label lblSubTitle;
        private Label lblTotalTitle;
        private Label lblTotalValue;
        private Label lblBorrowedTitle;
        private Label lblBorrowedValue;
        private Label lblAvailableTitle;
        private Label lblAvailableValue;

        public FrmStatistics()
        {
            InitializeComponent();
            RegisterEvents();
        }

        /// <summary>
        /// 注册事件
        /// </summary>
        private void RegisterEvents()
        {
            this.Load += FrmStatistics_Load;
        }

        /// <summary>
        /// 初始化界面
        /// 说明：不依赖 Designer，便于直接运行
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlHeader = new Panel();
            this.pnlContent = new Panel();
            this.pnlTotalCard = new Panel();
            this.pnlBorrowedCard = new Panel();
            this.pnlAvailableCard = new Panel();
            this.lblTitle = new Label();
            this.lblSubTitle = new Label();
            this.lblTotalTitle = new Label();
            this.lblTotalValue = new Label();
            this.lblBorrowedTitle = new Label();
            this.lblBorrowedValue = new Label();
            this.lblAvailableTitle = new Label();
            this.lblAvailableValue = new Label();

            this.SuspendLayout();

            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = UIStyle.LightBlue;
            this.ClientSize = new Size(760, 340);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "数据统计";

            this.pnlHeader.BackColor = UIStyle.PrimaryBlue;
            this.pnlHeader.Location = new Point(0, 0);
            this.pnlHeader.Size = new Size(760, 88);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = UIStyle.TitleFont;
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(28, 18);
            this.lblTitle.Text = "数据统计";

            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.Font = new Font("微软雅黑", 9.5F);
            this.lblSubTitle.ForeColor = Color.FromArgb(230, 240, 255);
            this.lblSubTitle.Location = new Point(30, 50);
            this.lblSubTitle.Text = "通过 SQL 统计当前图书借阅情况。";

            this.pnlContent.BackColor = Color.Transparent;
            this.pnlContent.Location = new Point(24, 112);
            this.pnlContent.Size = new Size(712, 190);

            UIStyle.SetPanel(this.pnlTotalCard);
            this.pnlTotalCard.Location = new Point(0, 0);
            this.pnlTotalCard.Size = new Size(220, 170);

            this.lblTotalTitle.AutoSize = true;
            this.lblTotalTitle.Font = new Font("微软雅黑", 12F, FontStyle.Bold);
            this.lblTotalTitle.ForeColor = Color.FromArgb(80, 95, 120);
            this.lblTotalTitle.Location = new Point(34, 32);
            this.lblTotalTitle.Text = "图书总数";

            this.lblTotalValue.AutoSize = true;
            this.lblTotalValue.Font = UIStyle.ValueFont;
            this.lblTotalValue.ForeColor = UIStyle.PrimaryBlue;
            this.lblTotalValue.Location = new Point(34, 82);
            this.lblTotalValue.Text = "0";

            UIStyle.SetPanel(this.pnlBorrowedCard);
            this.pnlBorrowedCard.Location = new Point(246, 0);
            this.pnlBorrowedCard.Size = new Size(220, 170);

            this.lblBorrowedTitle.AutoSize = true;
            this.lblBorrowedTitle.Font = new Font("微软雅黑", 12F, FontStyle.Bold);
            this.lblBorrowedTitle.ForeColor = Color.FromArgb(80, 95, 120);
            this.lblBorrowedTitle.Location = new Point(34, 32);
            this.lblBorrowedTitle.Text = "已借出数量";

            this.lblBorrowedValue.AutoSize = true;
            this.lblBorrowedValue.Font = UIStyle.ValueFont;
            this.lblBorrowedValue.ForeColor = UIStyle.PrimaryBlue;
            this.lblBorrowedValue.Location = new Point(34, 82);
            this.lblBorrowedValue.Text = "0";

            UIStyle.SetPanel(this.pnlAvailableCard);
            this.pnlAvailableCard.Location = new Point(492, 0);
            this.pnlAvailableCard.Size = new Size(220, 170);

            this.lblAvailableTitle.AutoSize = true;
            this.lblAvailableTitle.Font = new Font("微软雅黑", 12F, FontStyle.Bold);
            this.lblAvailableTitle.ForeColor = Color.FromArgb(80, 95, 120);
            this.lblAvailableTitle.Location = new Point(34, 32);
            this.lblAvailableTitle.Text = "未借出数量";

            this.lblAvailableValue.AutoSize = true;
            this.lblAvailableValue.Font = UIStyle.ValueFont;
            this.lblAvailableValue.ForeColor = UIStyle.PrimaryBlue;
            this.lblAvailableValue.Location = new Point(34, 82);
            this.lblAvailableValue.Text = "0";

            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubTitle);

            this.pnlTotalCard.Controls.Add(this.lblTotalTitle);
            this.pnlTotalCard.Controls.Add(this.lblTotalValue);

            this.pnlBorrowedCard.Controls.Add(this.lblBorrowedTitle);
            this.pnlBorrowedCard.Controls.Add(this.lblBorrowedValue);

            this.pnlAvailableCard.Controls.Add(this.lblAvailableTitle);
            this.pnlAvailableCard.Controls.Add(this.lblAvailableValue);

            this.pnlContent.Controls.Add(this.pnlTotalCard);
            this.pnlContent.Controls.Add(this.pnlBorrowedCard);
            this.pnlContent.Controls.Add(this.pnlAvailableCard);

            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlContent);

            this.ResumeLayout(false);
        }

        /// <summary>
        /// 窗体加载事件
        /// 作用：页面打开时加载统计数据
        /// </summary>
        private void FrmStatistics_Load(object sender, EventArgs e)
        {
            LoadStatistics();
        }

        /// <summary>
        /// 加载统计数据
        /// </summary>
        private void LoadStatistics()
        {
            try
            {
                // 1. 统计图书总数
                string totalSql = "SELECT COUNT(1) FROM Book";

                // 2. 统计已借出数量
                string borrowedSql = "SELECT COUNT(1) FROM Book WHERE Status = N'已借出'";

                // 3. 统计未借出数量
                string availableSql = "SELECT COUNT(1) FROM Book WHERE Status = N'可借'";

                // 执行统计 SQL
                int totalCount = Convert.ToInt32(DBHelper.ExecuteScalar(totalSql));
                int borrowedCount = Convert.ToInt32(DBHelper.ExecuteScalar(borrowedSql));
                int availableCount = Convert.ToInt32(DBHelper.ExecuteScalar(availableSql));

                // 将统计结果显示到界面标签上
                lblTotalValue.Text = totalCount.ToString();
                lblBorrowedValue.Text = borrowedCount.ToString();
                lblAvailableValue.Text = availableCount.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载统计数据失败：" + ex.Message, "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
