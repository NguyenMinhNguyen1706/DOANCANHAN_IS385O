using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data; 

namespace DoAnBlog
{
    public partial class ChiTietTin : System.Web.UI.Page
    {
        ketnoi kn = new ketnoi();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // 1. Lấy mã tin từ đường link (URL)
                string id = Request.QueryString["id"];

                // Kiểm tra nếu có id thì mới xử lý
                if (id != null)
                {
                    // 2. Tăng lượt xem lên 1 (Tính năng cộng điểm lượt xem)
                    kn.xuly("UPDATE BanTin SET LuotXem = LuotXem + 1 WHERE MaTin = " + id);

                    // 3. Lấy thông tin bài viết để hiển thị
                    DataTable dt = kn.laydata("SELECT * FROM BanTin WHERE MaTin = " + id);

                    if (dt.Rows.Count > 0)
                    {
                        // Gán dữ liệu vào các Label bên giao diện
                        lblTieuDe.Text = dt.Rows[0]["TieuDe"].ToString();

                        // Định dạng ngày tháng cho đẹp
                        DateTime ngay = Convert.ToDateTime(dt.Rows[0]["NgayDang"]);
                        lblNgayDang.Text = ngay.ToString("dd/MM/yyyy");

                        lblLuotXem.Text = dt.Rows[0]["LuotXem"].ToString();
                        lblNoiDung.Text = dt.Rows[0]["NoiDung"].ToString();

                        // Gán đường dẫn ảnh
                        imgHinh.ImageUrl = "~/images/" + dt.Rows[0]["HinhAnh"].ToString();
                    }
                }
            }
        }
    }
}