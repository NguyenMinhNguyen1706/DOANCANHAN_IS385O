using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace DoAnBlog
{
    public class ketnoi
    {
        string strKetNoi = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\QL_Blog.mdf;Integrated Security=True";


        SqlConnection con;

        private void layknoi()
        {
            if (con == null)
                con = new SqlConnection(strKetNoi);
            if (con.State == ConnectionState.Closed)
                con.Open();
        }

        private void dongknoi()
        {
            if (con != null && con.State == ConnectionState.Open)
                con.Close();
        }

        // Hàm lấy dữ liệu (Dùng cho GridView, DataList - Trang Chủ, Tin Tức)
        public DataTable laydata(string sql)
        {
            DataTable dt = new DataTable();
            try
            {
                layknoi();
                SqlDataAdapter adap = new SqlDataAdapter(sql, con);
                adap.Fill(dt);
            }
            catch
            {
                dt = null;
            }
            finally
            {
                dongknoi();
            }
            return dt;
        }

        // Hàm xử lý (Dùng cho Thêm, Xóa, Sửa - Trang Admin)
        public int xuly(string sql)
        {
            int kq = 0;
            try
            {
                layknoi();
                SqlCommand cmd = new SqlCommand(sql, con);
                kq = cmd.ExecuteNonQuery();
            }
            catch
            {
                kq = 0;
            }
            finally
            {
                dongknoi();
            }
            return kq;
        }
    }
}