using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace DoAnBlog
{
    public partial class TrangChu : System.Web.UI.Page
    {
        // Khởi tạo đối tượng kết nối
        ketnoi kn = new ketnoi();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // 1. Load Menu Danh Mục (Cột trái)
                LoadDanhMuc();

                // 2. Load Tin Tức (Cột phải) - Có kiểm tra lọc theo mã loại nếu có
                LoadTinTuc();
            }
        }

        // Hàm load danh sách các loại tin vào DataList bên trái
        void LoadDanhMuc()
        {
            DataTable dt = kn.laydata("SELECT * FROM LoaiTin");
            dlDanhMuc.DataSource = dt;
            dlDanhMuc.DataBind();
        }

        // Hàm load danh sách tin tức vào DataList chính giữa
        void LoadTinTuc()
        {
            string sql = "";

            // Kiểm tra xem người dùng có chọn loại tin nào không từ URL (ví dụ: ?maloai=1)
            string maLoai = Request.QueryString["maloai"];

            if (maLoai != null)
            {
                // Nếu có chọn: Lọc theo MaLoai
                sql = "SELECT * FROM BanTin WHERE MaLoai=" + maLoai + " ORDER BY NgayDang DESC";
                lblTieuDe.Text = "TIN THUỘC DANH MỤC"; // Đổi tiêu đề cho hợp lý
            }
            else
            {
                // Nếu không chọn: Lấy hết tất cả tin mới nhất
                sql = "SELECT * FROM BanTin ORDER BY NgayDang DESC";
                lblTieuDe.Text = "TIN TỨC MỚI NHẤT";
            }

            DataTable dt = kn.laydata(sql);

            // Kiểm tra nếu có dữ liệu thì hiển thị, không thì thông báo
            if (dt != null && dt.Rows.Count > 0)
            {
                DataList1.DataSource = dt;
                DataList1.DataBind();
                lblThongBao.Text = "";
            }
            else
            {
                DataList1.DataSource = null;
                DataList1.DataBind();
                lblThongBao.Text = "Chưa có bài viết nào thuộc mục này.";
            }
        }

        // Sự kiện khi bấm nút Tìm kiếm
        protected void btnTim_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTuKhoa.Text.Trim(); // Lấy từ khóa người dùng nhập

            if (tuKhoa != "")
            {
                // Câu lệnh SQL tìm kiếm: TieuDe LIKE N'%từ khóa%'
                string sql = "SELECT * FROM BanTin WHERE TieuDe LIKE N'%" + tuKhoa + "%' ORDER BY NgayDang DESC";

                DataTable dt = kn.laydata(sql);

                // Cập nhật lại danh sách tin dựa trên kết quả tìm kiếm
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataList1.DataSource = dt;
                    DataList1.DataBind();
                    lblTieuDe.Text = "KẾT QUẢ TÌM KIẾM: " + tuKhoa.ToUpper();
                    lblThongBao.Text = "";
                }
                else
                {
                    DataList1.DataSource = null;
                    DataList1.DataBind();
                    lblTieuDe.Text = "KHÔNG TÌM THẤY";
                    lblThongBao.Text = "Không tìm thấy bài viết nào chứa từ khóa: " + tuKhoa;
                }
            }
            else
            {
                // Nếu không nhập gì mà bấm tìm thì load lại tất cả tin tức ban đầu
                LoadTinTuc();
            }
        }
    }
}