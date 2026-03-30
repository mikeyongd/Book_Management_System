using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using BookManagementSystem.DAL;

namespace BookManagementSystem.Forms
{
    /// <summary>
    /// 图书管理窗体
    /// 作用：实现图书的增删改查功能
    /// </summary>
    public class FrmBook : Form
    {
        private Panel pnlHeader;
        private Panel pnlInput;
        private Panel pnlButton;
        private Panel pnlGrid;
        private TextBox txtBookNo;
        private TextBox txtBookName;
        private TextBox txtAuthor;
        private TextBox txtCategory;
        private TextBox txtPrice;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnSearch;
        private DataGridView dgvBook;
        private Label lblTitle;
        private Label lblHint;
        private Label lblBookNo;
        private Label lblBookName;
        private Label lblAuthor;
        private Label lblCategory;
        private Label lblPrice;

        public FrmBook()
        {
            InitializeComponent();
            RegisterEvents();
        }

        /// <summary>
        /// 注册窗体事件
        /// </summary>
        private void RegisterEvents()
        {
            this.Load += FrmBook_Load;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnSearch.Click += btnSearch_Click;
            dgvBook.CellClick += dgvBook_CellClick;
        }

        /// <summary>
        /// 初始化窗体界面
        /// 说明：为了便于直接运行，这里统一手写控件
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlHeader = new Panel();
            this.pnlInput = new Panel();
            this.pnlButton = new Panel();
            this.pnlGrid = new Panel();
            this.txtBookNo = new TextBox();
            this.txtBookName = new TextBox();
            this.txtAuthor = new TextBox();
            this.txtCategory = new TextBox();
            this.txtPrice = new TextBox();
            this.btnAdd = new Button();
            this.btnUpdate = new Button();
            this.btnDelete = new Button();
            this.btnClear = new Button();
            this.btnSearch = new Button();
            this.dgvBook = new DataGridView();
            this.lblTitle = new Label();
            this.lblHint = new Label();
            this.lblBookNo = new Label();
            this.lblBookName = new Label();
            this.lblAuthor = new Label();
            this.lblCategory = new Label();
            this.lblPrice = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvBook)).BeginInit();
            this.SuspendLayout();

            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = UIStyle.LightBlue;
            this.ClientSize = new Size(1020, 690);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "图书管理";

            this.pnlHeader.BackColor = UIStyle.PrimaryBlue;
            this.pnlHeader.Location = new Point(0, 0);
            this.pnlHeader.Size = new Size(1020, 88);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = UIStyle.TitleFont;
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(28, 18);
            this.lblTitle.Text = "图书管理";

            this.lblHint.AutoSize = true;
            this.lblHint.Font = new Font("微软雅黑", 9.5F);
            this.lblHint.ForeColor = Color.FromArgb(230, 240, 255);
            this.lblHint.Location = new Point(30, 50);
            this.lblHint.Text = "支持图书新增、修改、删除与查询，点击表格可回填数据。";

            UIStyle.SetPanel(this.pnlInput);
            this.pnlInput.Location = new Point(26, 108);
            this.pnlInput.Size = new Size(968, 120);

            this.lblBookNo.AutoSize = true;
            this.lblBookNo.Font = UIStyle.NormalFont;
            this.lblBookNo.Location = new Point(28, 26);
            this.lblBookNo.Text = "编号：";

            UIStyle.SetTextBox(this.txtBookNo);
            this.txtBookNo.Location = new Point(84, 22);
            this.txtBookNo.Size = new Size(180, 26);
            this.txtBookNo.ReadOnly = true;
            this.txtBookNo.Name = "txtBookNo";

            this.lblBookName.AutoSize = true;
            this.lblBookName.Font = UIStyle.NormalFont;
            this.lblBookName.Location = new Point(300, 26);
            this.lblBookName.Text = "图书名称：";

            UIStyle.SetTextBox(this.txtBookName);
            this.txtBookName.Location = new Point(384, 22);
            this.txtBookName.Size = new Size(220, 26);
            this.txtBookName.Name = "txtBookName";

            this.lblAuthor.AutoSize = true;
            this.lblAuthor.Font = UIStyle.NormalFont;
            this.lblAuthor.Location = new Point(648, 26);
            this.lblAuthor.Text = "作者：";

            UIStyle.SetTextBox(this.txtAuthor);
            this.txtAuthor.Location = new Point(704, 22);
            this.txtAuthor.Size = new Size(210, 26);
            this.txtAuthor.Name = "txtAuthor";

            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = UIStyle.NormalFont;
            this.lblCategory.Location = new Point(28, 72);
            this.lblCategory.Text = "分类：";

            UIStyle.SetTextBox(this.txtCategory);
            this.txtCategory.Location = new Point(84, 68);
            this.txtCategory.Size = new Size(180, 26);
            this.txtCategory.Name = "txtCategory";

            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = UIStyle.NormalFont;
            this.lblPrice.Location = new Point(328, 72);
            this.lblPrice.Text = "价格：";

            UIStyle.SetTextBox(this.txtPrice);
            this.txtPrice.Location = new Point(384, 68);
            this.txtPrice.Size = new Size(220, 26);
            this.txtPrice.Name = "txtPrice";

            this.pnlButton.BackColor = Color.Transparent;
            this.pnlButton.Location = new Point(26, 242);
            this.pnlButton.Size = new Size(968, 50);

            UIStyle.SetPrimaryButton(this.btnAdd);
            this.btnAdd.Location = new Point(0, 7);
            this.btnAdd.Size = new Size(100, 36);
            this.btnAdd.Text = "添加";

            UIStyle.SetPrimaryButton(this.btnUpdate);
            this.btnUpdate.Location = new Point(120, 7);
            this.btnUpdate.Size = new Size(100, 36);
            this.btnUpdate.Text = "修改";

            UIStyle.SetPrimaryButton(this.btnDelete);
            this.btnDelete.Location = new Point(240, 7);
            this.btnDelete.Size = new Size(100, 36);
            this.btnDelete.Text = "删除";

            UIStyle.SetSecondaryButton(this.btnClear);
            this.btnClear.Location = new Point(360, 7);
            this.btnClear.Size = new Size(100, 36);
            this.btnClear.Text = "清空";

            UIStyle.SetPrimaryButton(this.btnSearch);
            this.btnSearch.Location = new Point(480, 7);
            this.btnSearch.Size = new Size(100, 36);
            this.btnSearch.Text = "查询";

            UIStyle.SetPanel(this.pnlGrid);
            this.pnlGrid.Location = new Point(26, 306);
            this.pnlGrid.Size = new Size(968, 360);

            UIStyle.SetGrid(this.dgvBook);
            this.dgvBook.Location = new Point(16, 16);
            this.dgvBook.Size = new Size(934, 326);
            this.dgvBook.Name = "dgvBook";

            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblHint);

            this.pnlInput.Controls.Add(this.lblBookNo);
            this.pnlInput.Controls.Add(this.txtBookNo);
            this.pnlInput.Controls.Add(this.lblBookName);
            this.pnlInput.Controls.Add(this.txtBookName);
            this.pnlInput.Controls.Add(this.lblAuthor);
            this.pnlInput.Controls.Add(this.txtAuthor);
            this.pnlInput.Controls.Add(this.lblCategory);
            this.pnlInput.Controls.Add(this.txtCategory);
            this.pnlInput.Controls.Add(this.lblPrice);
            this.pnlInput.Controls.Add(this.txtPrice);

            this.pnlButton.Controls.Add(this.btnAdd);
            this.pnlButton.Controls.Add(this.btnUpdate);
            this.pnlButton.Controls.Add(this.btnDelete);
            this.pnlButton.Controls.Add(this.btnClear);
            this.pnlButton.Controls.Add(this.btnSearch);

            this.pnlGrid.Controls.Add(this.dgvBook);

            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlInput);
            this.Controls.Add(this.pnlButton);
            this.Controls.Add(this.pnlGrid);

            ((System.ComponentModel.ISupportInitialize)(this.dgvBook)).EndInit();
            this.ResumeLayout(false);
        }

        /// <summary>
        /// 窗体加载事件
        /// 作用：页面打开时显示所有图书
        /// </summary>
        private void FrmBook_Load(object sender, EventArgs e)
        {
            LoadAllBooks();
        }

        /// <summary>
        /// 加载所有图书数据
        /// </summary>
        private void LoadAllBooks()
        {
            try
            {
                // 查询全部图书信息
                string sql = @"SELECT 
                                   BookId AS 编号,
                                   BookName AS 图书名称,
                                   Author AS 作者,
                                   Category AS 分类,
                                   Price AS 价格,
                                   Status AS 状态
                               FROM Book
                               ORDER BY BookId";

                // 调用 DBHelper 获取数据表
                DataTable dt = DBHelper.GetDataTable(sql);

                // 绑定到表格控件
                dgvBook.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载图书数据失败：" + ex.Message, "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 添加按钮单击事件
        /// 作用：新增图书信息
        /// </summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!CheckInput())
            {
                return;
            }

            try
            {
                decimal price = Convert.ToDecimal(txtPrice.Text.Trim());

                // 新增图书时，状态默认设置为“可借”
                string sql = @"INSERT INTO Book
                               (
                                   BookName,
                                   Author,
                                   Category,
                                   Price,
                                   Status
                               )
                               VALUES
                               (
                                   @BookName,
                                   @Author,
                                   @Category,
                                   @Price,
                                   @Status
                               )";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@BookName", txtBookName.Text.Trim()),
                    new SqlParameter("@Author", txtAuthor.Text.Trim()),
                    new SqlParameter("@Category", txtCategory.Text.Trim()),
                    new SqlParameter("@Price", price),
                    new SqlParameter("@Status", "可借")
                };

                // 执行新增操作
                int result = DBHelper.ExecuteNonQuery(sql, parameters);

                if (result > 0)
                {
                    MessageBox.Show("添加成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAllBooks();
                    ClearInput();
                }
                else
                {
                    MessageBox.Show("添加失败！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("添加图书时发生错误：" + ex.Message, "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 修改按钮单击事件
        /// 作用：根据编号修改图书信息
        /// </summary>
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // 修改操作必须先选中一条图书记录
            if (string.IsNullOrEmpty(txtBookNo.Text.Trim()))
            {
                MessageBox.Show("请先在表格中选择要修改的图书！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!CheckInput())
            {
                return;
            }

            try
            {
                decimal price = Convert.ToDecimal(txtPrice.Text.Trim());

                string sql = @"UPDATE Book
                               SET BookName = @BookName,
                                   Author = @Author,
                                   Category = @Category,
                                   Price = @Price
                               WHERE BookId = @BookId";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@BookName", txtBookName.Text.Trim()),
                    new SqlParameter("@Author", txtAuthor.Text.Trim()),
                    new SqlParameter("@Category", txtCategory.Text.Trim()),
                    new SqlParameter("@Price", price),
                    new SqlParameter("@BookId", Convert.ToInt32(txtBookNo.Text.Trim()))
                };

                // 执行修改操作
                int result = DBHelper.ExecuteNonQuery(sql, parameters);

                if (result > 0)
                {
                    MessageBox.Show("修改成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAllBooks();
                    ClearInput();
                }
                else
                {
                    MessageBox.Show("修改失败，未找到对应图书！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("修改图书时发生错误：" + ex.Message, "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 删除按钮单击事件
        /// 作用：根据编号删除图书
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            // 删除操作必须先选中一条记录
            if (string.IsNullOrEmpty(txtBookNo.Text.Trim()))
            {
                MessageBox.Show("请先在表格中选择要删除的图书！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("确定要删除当前图书吗？", "删除确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                int bookId = Convert.ToInt32(txtBookNo.Text.Trim());

                // 先判断当前图书是否存在借阅记录
                // 如果存在借阅记录，说明该图书已经参与过业务流程，不允许直接删除
                string checkSql = @"SELECT COUNT(1)
                                    FROM BorrowRecord
                                    WHERE BookId = @BookId";

                object checkResult = DBHelper.ExecuteScalar(checkSql, new SqlParameter("@BookId", bookId));
                int borrowCount = Convert.ToInt32(checkResult);

                if (borrowCount > 0)
                {
                    MessageBox.Show("当前图书存在借阅记录，不能直接删除！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string sql = @"DELETE FROM Book
                               WHERE BookId = @BookId";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@BookId", bookId)
                };

                // 执行删除操作
                int result = DBHelper.ExecuteNonQuery(sql, parameters);

                if (result > 0)
                {
                    MessageBox.Show("删除成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAllBooks();
                    ClearInput();
                }
                else
                {
                    MessageBox.Show("删除失败，未找到对应图书！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("删除图书时发生错误：" + ex.Message, "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 查询按钮单击事件
        /// 作用：按名称和分类进行模糊查询
        /// </summary>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                // 如果输入为空，则默认按空字符串查询，相当于查询全部
                string bookName = txtBookName.Text.Trim();
                string category = txtCategory.Text.Trim();

                string sql = @"SELECT 
                                   BookId AS 编号,
                                   BookName AS 图书名称,
                                   Author AS 作者,
                                   Category AS 分类,
                                   Price AS 价格,
                                   Status AS 状态
                               FROM Book
                               WHERE BookName LIKE @BookName
                                 AND Category LIKE @Category
                               ORDER BY BookId";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@BookName", "%" + bookName + "%"),
                    new SqlParameter("@Category", "%" + category + "%")
                };

                // 执行查询并绑定结果
                DataTable dt = DBHelper.GetDataTable(sql, parameters);
                dgvBook.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("查询图书时发生错误：" + ex.Message, "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 清空按钮单击事件
        /// 作用：清空输入框并重新加载全部图书
        /// </summary>
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInput();
            LoadAllBooks();
        }

        /// <summary>
        /// 表格单击事件
        /// 作用：点击表格中的一行后，将数据回填到输入框
        /// </summary>
        private void dgvBook_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // 如果点击的是表头，则不执行回填
            if (e.RowIndex < 0)
            {
                return;
            }

            // 获取当前选中行
            DataGridViewRow row = dgvBook.Rows[e.RowIndex];

            // 将表格中的数据回填到文本框
            txtBookNo.Text = row.Cells["编号"].Value.ToString();
            txtBookName.Text = row.Cells["图书名称"].Value.ToString();
            txtAuthor.Text = row.Cells["作者"].Value.ToString();
            txtCategory.Text = row.Cells["分类"].Value.ToString();
            txtPrice.Text = row.Cells["价格"].Value.ToString();
        }

        /// <summary>
        /// 检查输入是否有效
        /// </summary>
        /// <returns>验证通过返回 true，否则返回 false</returns>
        private bool CheckInput()
        {
            if (string.IsNullOrEmpty(txtBookName.Text.Trim()))
            {
                MessageBox.Show("请输入图书名称！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBookName.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(txtAuthor.Text.Trim()))
            {
                MessageBox.Show("请输入作者！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAuthor.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(txtCategory.Text.Trim()))
            {
                MessageBox.Show("请输入分类！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCategory.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(txtPrice.Text.Trim()))
            {
                MessageBox.Show("请输入价格！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return false;
            }

            decimal price;
            if (!decimal.TryParse(txtPrice.Text.Trim(), out price))
            {
                MessageBox.Show("价格格式不正确，请输入数字！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return false;
            }

            if (price < 0)
            {
                MessageBox.Show("价格不能小于 0！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return false;
            }

            return true;
        }

        /// <summary>
        /// 清空输入框
        /// </summary>
        private void ClearInput()
        {
            txtBookNo.Clear();
            txtBookName.Clear();
            txtAuthor.Clear();
            txtCategory.Clear();
            txtPrice.Clear();
            txtBookName.Focus();
        }
    }
}
