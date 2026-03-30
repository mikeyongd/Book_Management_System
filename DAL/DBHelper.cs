using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BookManagementSystem.DAL
{
    /// <summary>
    /// 数据库帮助类
    /// 作用：封装常用的增删改查方法
    /// </summary>
    public class DBHelper
    {
        /// <summary>
        /// 从 App.config 中读取数据库连接字符串
        /// </summary>
        private static readonly string connStr = ConfigurationManager.ConnectionStrings["connStr"].ConnectionString;

        /// <summary>
        /// 执行增删改操作
        /// 返回受影响的行数
        /// </summary>
        /// <param name="sql">SQL 语句</param>
        /// <param name="parameters">参数数组</param>
        /// <returns>受影响行数</returns>
        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// 执行返回单个结果的查询
        /// 常用于统计数量、查询单个值
        /// </summary>
        /// <param name="sql">SQL 语句</param>
        /// <param name="parameters">参数数组</param>
        /// <returns>查询结果</returns>
        public static object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    conn.Open();
                    return cmd.ExecuteScalar();
                }
            }
        }

        /// <summary>
        /// 执行查询操作
        /// 返回 DataTable，便于绑定 DataGridView
        /// </summary>
        /// <param name="sql">SQL 语句</param>
        /// <param name="parameters">参数数组</param>
        /// <returns>查询结果表</returns>
        public static DataTable GetDataTable(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }
    }
}
