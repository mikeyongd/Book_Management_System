using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using BookManagementSystem.DAL;

namespace BookManagementSystem.Forms
{
    /// <summary>
    /// 登录窗体
    /// 作用：完成管理员账号登录验证
    /// </summary>
    public class FrmLogin : Form
    {
        private Panel pnlHeader;
        private Panel pnlContent;
        private TextBox txtUserName;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnExit;
        private Label lblTitle;
        private Label lblSubTitle;
        private Label lblUserName;
        private Label lblPassword;

        public FrmLogin()
        {
            InitializeComponent();
            RegisterEvents();
        }

        private void RegisterEvents()
        {
            btnLogin.Click += btnLogin_Click;
            btnExit.Click += btnExit_Click;
        }

        /// <summary>
        /// 初始化窗体控件
        /// 说明：为了方便直接运行，这里不依赖 Designer 文件
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlHeader = new Panel();
            this.pnlContent = new Panel();
            this.txtUserName = new TextBox();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();
            this.btnExit = new Button();
            this.lblTitle = new Label();
            this.lblSubTitle = new Label();
            this.lblUserName = new Label();
            this.lblPassword = new Label();

            this.SuspendLayout();

            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = UIStyle.LightBlue;
            this.ClientSize = new Size(520, 350);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "图书信息管理系统 - 管理员登录";
            this.AcceptButton = this.btnLogin;

            this.pnlHeader.BackColor = UIStyle.PrimaryBlue;
            this.pnlHeader.Location = new Point(0, 0);
            this.pnlHeader.Size = new Size(520, 95);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = UIStyle.TitleFont;
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(30, 20);
            this.lblTitle.Text = "图书信息管理系统登录";

            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.Font = new Font("微软雅黑", 9.5F);
            this.lblSubTitle.ForeColor = Color.FromArgb(230, 240, 255);
            this.lblSubTitle.Location = new Point(32, 55);
            this.lblSubTitle.Text = "请输入管理员账号和密码进入系统";

            UIStyle.SetPanel(this.pnlContent);
            this.pnlContent.Location = new Point(50, 120);
            this.pnlContent.Size = new Size(420, 190);

            this.lblUserName.AutoSize = true;
            this.lblUserName.Font = UIStyle.NormalFont;
            this.lblUserName.Location = new Point(42, 42);
            this.lblUserName.Text = "用户名：";

            UIStyle.SetTextBox(this.txtUserName);
            this.txtUserName.Location = new Point(118, 38);
            this.txtUserName.Size = new Size(240, 26);
            this.txtUserName.Name = "txtUserName";

            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = UIStyle.NormalFont;
            this.lblPassword.Location = new Point(56, 86);
            this.lblPassword.Text = "密码：";

            UIStyle.SetTextBox(this.txtPassword);
            this.txtPassword.Location = new Point(118, 82);
            this.txtPassword.Size = new Size(240, 26);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';

            UIStyle.SetPrimaryButton(this.btnLogin);
            this.btnLogin.Location = new Point(118, 128);
            this.btnLogin.Size = new Size(110, 36);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Text = "登录";

            UIStyle.SetSecondaryButton(this.btnExit);
            this.btnExit.Location = new Point(248, 128);
            this.btnExit.Size = new Size(110, 36);
            this.btnExit.Name = "btnExit";
            this.btnExit.Text = "退出";

            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubTitle);

            this.pnlContent.Controls.Add(this.lblUserName);
            this.pnlContent.Controls.Add(this.txtUserName);
            this.pnlContent.Controls.Add(this.lblPassword);
            this.pnlContent.Controls.Add(this.txtPassword);
            this.pnlContent.Controls.Add(this.btnLogin);
            this.pnlContent.Controls.Add(this.btnExit);

            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlContent);

            this.ResumeLayout(false);
        }

        /// <summary>
        /// 登录按钮单击事件
        /// </summary>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            // 获取输入的用户名和密码，并去除首尾空格
            string userName = txtUserName.Text.Trim();
            string password = txtPassword.Text.Trim();

            // 第一步：判断输入是否为空
            if (string.IsNullOrEmpty(userName))
            {
                MessageBox.Show("请输入用户名！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUserName.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("请输入密码！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            try
            {
                // 第二步：编写参数化查询语句，防止 SQL 注入
                string sql = "SELECT COUNT(1) FROM Admin WHERE UserName = @UserName AND UserPwd = @UserPwd";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@UserName", userName),
                    new SqlParameter("@UserPwd", password)
                };

                // 第三步：执行查询，判断账号密码是否正确
                object result = DBHelper.ExecuteScalar(sql, parameters);
                int count = Convert.ToInt32(result);

                if (count > 0)
                {
                    // 登录成功提示
                    MessageBox.Show("登录成功，欢迎进入系统！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 打开主界面
                    FrmMain frmMain = new FrmMain();

                    // 先隐藏当前登录窗体，再以对话框形式打开主界面
                    // 主界面关闭后，当前登录窗体也随之关闭，程序可正常退出
                    this.Hide();
                    frmMain.ShowDialog();
                    this.Close();
                }
                else
                {
                    // 登录失败提示
                    MessageBox.Show("用户名或密码错误，请重新输入！", "登录失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                // 数据库连接异常或其他错误统一提示
                MessageBox.Show("登录时发生错误：" + ex.Message, "系统错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 退出按钮单击事件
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
