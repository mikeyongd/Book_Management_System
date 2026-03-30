using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace BookManagementSystem.Forms
{
    /// <summary>
    /// 图书借阅窗体
    /// 作用：实现图书借阅与归还功能
    /// </summary>
    public class FrmBorrow : Form
    {
        private Panel pnlHeader;
        private Panel pnlContent;
        private ComboBox cboBook;
        private TextBox txtBorrowerName;
        private Button btnBorrow;
        private Button btnReturn;
        private Label lblTitle;
        private Label lblSubTitle;
        private Label lblBook;
        private Label lblBorrowerName;
        private Label lblStatusTitle;
        private Label lblStatusValue;
        private readonly string connStr = ConfigurationManager.ConnectionStrings["connStr"].ConnectionString;

        public FrmBorrow()
        {
            InitializeComponent();
            RegisterEvents();
        }

        /// <summary>
        /// 注册事件
        /// </summary>
        private void RegisterEvents()
        {
            this.Load += FrmBorrow_Load;
            cboBook.SelectedIndexChanged += cboBook_SelectedIndexChanged;
            btnBorrow.Click += btnBorrow_Click;
            btnReturn.Click += btnReturn_Click;
        }

        /// <summary>
        /// 初始化界面
        /// 说明：不依赖 Designer 文件，便于直接运行
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlHeader = new Panel();
            this.pnlContent = new Panel();
            this.cboBook = new ComboBox();
            this.txtBorrowerName = new TextBox();
            this.btnBorrow = new Button();
            this.btnReturn = new Button();
            this.lblTitle = new Label();
            this.lblSubTitle = new Label();
            this.lblBook = new Label();
            this.lblBorrowerName = new Label();
            this.lblStatusTitle = new Label();
            this.lblStatusValue = new Label();

            this.SuspendLayout();

            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = UIStyle.LightBlue;
            this.ClientSize = new Size(640, 360);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "图书借阅";

            this.pnlHeader.BackColor = UIStyle.PrimaryBlue;
            this.pnlHeader.Location = new Point(0, 0);
            this.pnlHeader.Size = new Size(640, 90);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = UIStyle.TitleFont;
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(28, 18);
            this.lblTitle.Text = "借阅管理";

            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.Font = new Font("微软雅黑", 9.5F);
            this.lblSubTitle.ForeColor = Color.FromArgb(230, 240, 255);
            this.lblSubTitle.Location = new Point(30, 51);
            this.lblSubTitle.Text = "请先选择图书，再输入借书人姓名进行借阅或归还操作。";

            UIStyle.SetPanel(this.pnlContent);
            this.pnlContent.Location = new Point(30, 112);
            this.pnlContent.Size = new Size(580, 215);

            this.lblBook.AutoSize = true;
            this.lblBook.Font = UIStyle.NormalFont;
            this.lblBook.Location = new Point(30, 32);
            this.lblBook.Text = "选择图书：";

            UIStyle.SetComboBox(this.cboBook);
            this.cboBook.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboBook.Location = new Point(120, 28);
            this.cboBook.Size = new Size(405, 28);
            this.cboBook.Name = "cboBook";

            this.lblStatusTitle.AutoSize = true;
            this.lblStatusTitle.Font = UIStyle.NormalFont;
            this.lblStatusTitle.Location = new Point(30, 78);
            this.lblStatusTitle.Text = "当前状态：";

            this.lblStatusValue.AutoSize = true;
            this.lblStatusValue.Font = new Font("微软雅黑", 10.5F, FontStyle.Bold);
            this.lblStatusValue.ForeColor = UIStyle.PrimaryBlue;
            this.lblStatusValue.Location = new Point(120, 78);
            this.lblStatusValue.Text = "无";

            this.lblBorrowerName.AutoSize = true;
            this.lblBorrowerName.Font = UIStyle.NormalFont;
            this.lblBorrowerName.Location = new Point(16, 124);
            this.lblBorrowerName.Text = "借书人姓名：";

            UIStyle.SetTextBox(this.txtBorrowerName);
            this.txtBorrowerName.Location = new Point(120, 120);
            this.txtBorrowerName.Size = new Size(405, 26);
            this.txtBorrowerName.Name = "txtBorrowerName";

            UIStyle.SetPrimaryButton(this.btnBorrow);
            this.btnBorrow.Location = new Point(120, 166);
            this.btnBorrow.Size = new Size(120, 36);
            this.btnBorrow.Text = "借书";

            UIStyle.SetSecondaryButton(this.btnReturn);
            this.btnReturn.Location = new Point(260, 166);
            this.btnReturn.Size = new Size(120, 36);
            this.btnReturn.Text = "归还";

            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubTitle);

            this.pnlContent.Controls.Add(this.lblBook);
            this.pnlContent.Controls.Add(this.cboBook);
            this.pnlContent.Controls.Add(this.lblStatusTitle);
            this.pnlContent.Controls.Add(this.lblStatusValue);
            this.pnlContent.Controls.Add(this.lblBorrowerName);
            this.pnlContent.Controls.Add(this.txtBorrowerName);
            this.pnlContent.Controls.Add(this.btnBorrow);
            this.pnlContent.Controls.Add(this.btnReturn);

            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlContent);

            this.ResumeLayout(false);
        }

        /// <summary>
        /// 窗体加载事件
        /// 作用：加载图书列表
        /// </summary>
        private void FrmBorrow_Load(object sender, EventArgs e)
        {
            LoadBookList();
        }

        /// <summary>
        /// 加载图书下拉框数据
        /// </summary>
        private void LoadBookList()
        {
            try
            {
                string sql = @"SELECT 
                                   BookId,
                                   BookName + N'【' + Status + N'】' AS DisplayText,
                                   Status
                               FROM Book
                               ORDER BY BookId";

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cboBook.DataSource = dt;
                        cboBook.DisplayMember = "DisplayText";
                        cboBook.ValueMember = "BookId";

                        UpdateBookStatusLabel();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载图书列表失败：" + ex.Message, "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 图书选择改变事件
        /// 作用：同步显示当前图书状态
        /// </summary>
        private void cboBook_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateBookStatusLabel();
        }

        /// <summary>
        /// 更新界面上的图书状态显示
        /// </summary>
        private void UpdateBookStatusLabel()
        {
            DataRowView rowView = cboBook.SelectedItem as DataRowView;

            if (rowView != null)
            {
                lblStatusValue.Text = rowView["Status"].ToString();
            }
            else
            {
                lblStatusValue.Text = "无";
            }
        }

        /// <summary>
        /// 借书按钮单击事件
        /// </summary>
        private void btnBorrow_Click(object sender, EventArgs e)
        {
            // 第一步：判断是否选择图书
            if (cboBook.SelectedValue == null)
            {
                MessageBox.Show("请选择要借阅的图书！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 第二步：判断借书人姓名是否为空
            string borrowerName = txtBorrowerName.Text.Trim();
            if (string.IsNullOrEmpty(borrowerName))
            {
                MessageBox.Show("请输入借书人姓名！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBorrowerName.Focus();
                return;
            }

            int bookId = Convert.ToInt32(cboBook.SelectedValue);

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // 使用事务保证“插入借阅记录”和“修改图书状态”同时成功
                    SqlTransaction trans = conn.BeginTransaction();

                    try
                    {
                        // 第三步：检查当前图书状态是否为“可借”
                        string checkBookSql = @"SELECT Status
                                                FROM Book
                                                WHERE BookId = @BookId";

                        string bookStatus;
                        using (SqlCommand cmdCheckBook = new SqlCommand(checkBookSql, conn, trans))
                        {
                            cmdCheckBook.Parameters.AddWithValue("@BookId", bookId);
                            object result = cmdCheckBook.ExecuteScalar();
                            bookStatus = result == null ? string.Empty : result.ToString();
                        }

                        if (bookStatus != "可借")
                        {
                            trans.Rollback();
                            MessageBox.Show("当前图书不是可借状态，不能重复借出！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // 第四步：再次检查是否存在未归还记录，避免重复借阅
                        string checkBorrowSql = @"SELECT COUNT(1)
                                                  FROM BorrowRecord
                                                  WHERE BookId = @BookId
                                                    AND IsReturned = 0";

                        int borrowCount;
                        using (SqlCommand cmdCheckBorrow = new SqlCommand(checkBorrowSql, conn, trans))
                        {
                            cmdCheckBorrow.Parameters.AddWithValue("@BookId", bookId);
                            borrowCount = Convert.ToInt32(cmdCheckBorrow.ExecuteScalar());
                        }

                        if (borrowCount > 0)
                        {
                            trans.Rollback();
                            MessageBox.Show("该图书当前已有未归还记录，不能再次借阅！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // 第五步：插入借阅记录
                        string insertSql = @"INSERT INTO BorrowRecord
                                             (
                                                 BookId,
                                                 BorrowUser,
                                                 BorrowTime,
                                                 IsReturned
                                             )
                                             VALUES
                                             (
                                                 @BookId,
                                                 @BorrowUser,
                                                 GETDATE(),
                                                 0
                                             )";

                        using (SqlCommand cmdInsert = new SqlCommand(insertSql, conn, trans))
                        {
                            cmdInsert.Parameters.AddWithValue("@BookId", bookId);
                            cmdInsert.Parameters.AddWithValue("@BorrowUser", borrowerName);
                            cmdInsert.ExecuteNonQuery();
                        }

                        // 第六步：将图书状态更新为“已借出”
                        string updateBookSql = @"UPDATE Book
                                                 SET Status = N'已借出'
                                                 WHERE BookId = @BookId";

                        using (SqlCommand cmdUpdateBook = new SqlCommand(updateBookSql, conn, trans))
                        {
                            cmdUpdateBook.Parameters.AddWithValue("@BookId", bookId);
                            cmdUpdateBook.ExecuteNonQuery();
                        }

                        // 第七步：提交事务
                        trans.Commit();
                    }
                    catch
                    {
                        // 如果中途出错，回滚事务，保证数据一致
                        trans.Rollback();
                        throw;
                    }
                }

                MessageBox.Show("借书成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtBorrowerName.Clear();
                LoadBookList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("借书时发生错误：" + ex.Message, "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 归还按钮单击事件
        /// </summary>
        private void btnReturn_Click(object sender, EventArgs e)
        {
            // 第一步：判断是否选择图书
            if (cboBook.SelectedValue == null)
            {
                MessageBox.Show("请选择要归还的图书！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 第二步：判断借书人姓名是否为空
            // 归还时要求输入借书人，便于准确更新对应借阅记录
            string borrowerName = txtBorrowerName.Text.Trim();
            if (string.IsNullOrEmpty(borrowerName))
            {
                MessageBox.Show("请输入借书人姓名后再归还图书！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBorrowerName.Focus();
                return;
            }

            int bookId = Convert.ToInt32(cboBook.SelectedValue);

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // 使用事务保证“更新借阅记录”和“修改图书状态”同步成功
                    SqlTransaction trans = conn.BeginTransaction();

                    try
                    {
                        // 第三步：检查图书当前状态是否为“已借出”
                        string checkBookSql = @"SELECT Status
                                                FROM Book
                                                WHERE BookId = @BookId";

                        string bookStatus;
                        using (SqlCommand cmdCheckBook = new SqlCommand(checkBookSql, conn, trans))
                        {
                            cmdCheckBook.Parameters.AddWithValue("@BookId", bookId);
                            object result = cmdCheckBook.ExecuteScalar();
                            bookStatus = result == null ? string.Empty : result.ToString();
                        }

                        if (bookStatus != "已借出")
                        {
                            trans.Rollback();
                            MessageBox.Show("当前图书不是已借出状态，无需归还！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // 第四步：查询该图书对应借书人的未归还记录
                        string getRecordSql = @"SELECT TOP 1 BorrowRecordId
                                                FROM BorrowRecord
                                                WHERE BookId = @BookId
                                                  AND BorrowUser = @BorrowUser
                                                  AND IsReturned = 0
                                                ORDER BY BorrowTime DESC";

                        object recordIdObj;
                        using (SqlCommand cmdGetRecord = new SqlCommand(getRecordSql, conn, trans))
                        {
                            cmdGetRecord.Parameters.AddWithValue("@BookId", bookId);
                            cmdGetRecord.Parameters.AddWithValue("@BorrowUser", borrowerName);
                            recordIdObj = cmdGetRecord.ExecuteScalar();
                        }

                        if (recordIdObj == null)
                        {
                            trans.Rollback();
                            MessageBox.Show("未找到该借书人的未归还记录，请检查图书和借书人姓名！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        int borrowRecordId = Convert.ToInt32(recordIdObj);

                        // 第五步：更新借阅记录，将是否归还改为已归还
                        string updateRecordSql = @"UPDATE BorrowRecord
                                                   SET IsReturned = 1
                                                   WHERE BorrowRecordId = @BorrowRecordId";

                        using (SqlCommand cmdUpdateRecord = new SqlCommand(updateRecordSql, conn, trans))
                        {
                            cmdUpdateRecord.Parameters.AddWithValue("@BorrowRecordId", borrowRecordId);
                            cmdUpdateRecord.ExecuteNonQuery();
                        }

                        // 第六步：更新图书状态为“可借”
                        string updateBookSql = @"UPDATE Book
                                                 SET Status = N'可借'
                                                 WHERE BookId = @BookId";

                        using (SqlCommand cmdUpdateBook = new SqlCommand(updateBookSql, conn, trans))
                        {
                            cmdUpdateBook.Parameters.AddWithValue("@BookId", bookId);
                            cmdUpdateBook.ExecuteNonQuery();
                        }

                        // 第七步：提交事务
                        trans.Commit();
                    }
                    catch
                    {
                        // 若发生异常，则回滚事务
                        trans.Rollback();
                        throw;
                    }
                }

                MessageBox.Show("归还成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtBorrowerName.Clear();
                LoadBookList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("归还图书时发生错误：" + ex.Message, "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
