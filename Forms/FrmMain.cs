using System;
using System.Drawing;
using System.Windows.Forms;

namespace BookManagementSystem.Forms
{
    /// <summary>
    /// 主界面窗体
    /// 作用：作为系统导航页面，进入各个功能模块
    /// </summary>
    public class FrmMain : Form
    {
        private Panel pnlMenu;
        private Panel pnlContent;
        private Panel pnlWelcomeCard;
        private Label lblTitle;
        private Label lblWelcome;
        private Label lblFeature;
        private Button btnBookManage;
        private Button btnBorrowManage;
        private Button btnStatistics;
        private Button btnExit;

        public FrmMain()
        {
            InitializeComponent();
            RegisterEvents();
        }

        private void RegisterEvents()
        {
            btnBookManage.Click += btnBookManage_Click;
            btnBorrowManage.Click += btnBorrowManage_Click;
            btnStatistics.Click += btnStatistics_Click;
            btnExit.Click += btnExit_Click;
        }

        /// <summary>
        /// 初始化主界面控件
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlMenu = new Panel();
            this.pnlContent = new Panel();
            this.pnlWelcomeCard = new Panel();
            this.lblTitle = new Label();
            this.lblWelcome = new Label();
            this.lblFeature = new Label();
            this.btnBookManage = new Button();
            this.btnBorrowManage = new Button();
            this.btnStatistics = new Button();
            this.btnExit = new Button();

            this.SuspendLayout();

            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = UIStyle.LightBlue;
            this.ClientSize = new Size(1040, 660);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "图书信息管理系统 - 主界面";

            this.pnlMenu.BackColor = UIStyle.PrimaryBlue;
            this.pnlMenu.Location = new Point(0, 0);
            this.pnlMenu.Size = new Size(240, 660);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = UIStyle.TitleFont;
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(24, 36);
            this.lblTitle.Text = "图书信息管理系统";

            UIStyle.SetPrimaryButton(this.btnBookManage);
            this.btnBookManage.BackColor = Color.FromArgb(32, 124, 222);
            this.btnBookManage.Location = new Point(24, 130);
            this.btnBookManage.Size = new Size(190, 42);
            this.btnBookManage.Text = "图书管理";

            UIStyle.SetPrimaryButton(this.btnBorrowManage);
            this.btnBorrowManage.BackColor = Color.FromArgb(32, 124, 222);
            this.btnBorrowManage.Location = new Point(24, 186);
            this.btnBorrowManage.Size = new Size(190, 42);
            this.btnBorrowManage.Text = "借阅管理";

            UIStyle.SetPrimaryButton(this.btnStatistics);
            this.btnStatistics.BackColor = Color.FromArgb(32, 124, 222);
            this.btnStatistics.Location = new Point(24, 242);
            this.btnStatistics.Size = new Size(190, 42);
            this.btnStatistics.Text = "数据统计";

            UIStyle.SetSecondaryButton(this.btnExit);
            this.btnExit.Location = new Point(24, 564);
            this.btnExit.Size = new Size(190, 42);
            this.btnExit.Text = "退出系统";

            this.pnlContent.BackColor = UIStyle.LightBlue;
            this.pnlContent.Location = new Point(240, 0);
            this.pnlContent.Size = new Size(800, 660);

            UIStyle.SetPanel(this.pnlWelcomeCard);
            this.pnlWelcomeCard.Location = new Point(48, 78);
            this.pnlWelcomeCard.Size = new Size(700, 360);

            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new Font("微软雅黑", 22F, FontStyle.Bold);
            this.lblWelcome.ForeColor = UIStyle.PrimaryBlue;
            this.lblWelcome.Location = new Point(82, 78);
            this.lblWelcome.Text = "欢迎进入图书信息管理系统主界面";

            this.lblFeature.AutoSize = true;
            this.lblFeature.Font = UIStyle.NormalFont;
            this.lblFeature.ForeColor = Color.FromArgb(70, 90, 120);
            this.lblFeature.Location = new Point(86, 150);
            this.lblFeature.Text =
                "本系统当前包含以下模块：\r\n\r\n" +
                "1. 图书管理：实现图书新增、修改、删除和查询。\r\n" +
                "2. 借阅管理：实现图书借出和归还处理。\r\n" +
                "3. 数据统计：统计图书总数、已借出数量和未借出数量。\r\n\r\n" +
                "请点击左侧菜单进入对应功能。";

            this.pnlMenu.Controls.Add(this.lblTitle);
            this.pnlMenu.Controls.Add(this.btnBookManage);
            this.pnlMenu.Controls.Add(this.btnBorrowManage);
            this.pnlMenu.Controls.Add(this.btnStatistics);
            this.pnlMenu.Controls.Add(this.btnExit);

            this.pnlWelcomeCard.Controls.Add(this.lblWelcome);
            this.pnlWelcomeCard.Controls.Add(this.lblFeature);
            this.pnlContent.Controls.Add(this.pnlWelcomeCard);

            this.Controls.Add(this.pnlMenu);
            this.Controls.Add(this.pnlContent);

            this.ResumeLayout(false);
        }

        /// <summary>
        /// 打开图书管理窗体
        /// </summary>
        private void btnBookManage_Click(object sender, EventArgs e)
        {
            FrmBook frmBook = new FrmBook();
            frmBook.ShowDialog();
        }

        /// <summary>
        /// 打开借阅管理窗体
        /// </summary>
        private void btnBorrowManage_Click(object sender, EventArgs e)
        {
            FrmBorrow frmBorrow = new FrmBorrow();
            frmBorrow.ShowDialog();
        }

        /// <summary>
        /// 打开数据统计窗体
        /// </summary>
        private void btnStatistics_Click(object sender, EventArgs e)
        {
            FrmStatistics frmStatistics = new FrmStatistics();
            frmStatistics.ShowDialog();
        }

        /// <summary>
        /// 退出系统
        /// </summary>
        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定要退出系统吗？", "退出确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
