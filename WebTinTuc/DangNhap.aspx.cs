using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data; 

namespace DoAnBlog
{
    public partial class DangNhap : System.Web.UI.Page
    {
        ketnoi kn = new ketnoi();

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string tenDN = txtUser.Text;
            string matKhau = txtPass.Text;

            string sql = "SELECT * FROM TaiKhoan WHERE TenDN='" + tenDN + "' AND MatKhau='" + matKhau + "'";

            DataTable dt = kn.laydata(sql);

            if (dt != null && dt.Rows.Count > 0)
            {
                Session["AdminUser"] = tenDN;

                //Chuyển hướng sang trang Quản trị
                Response.Redirect("QuanLyTin.aspx");
            }
            else
            {
                // Đăng nhập thất bại
                lblThongBao.Text = "Sai tên đăng nhập hoặc mật khẩu!";
            }
        }
    }
}