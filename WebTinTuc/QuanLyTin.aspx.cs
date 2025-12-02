using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;

namespace DoAnBlog
{
    public partial class QuanLyTin : System.Web.UI.Page
    {
        ketnoi kn = new ketnoi();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Kiểm tra đăng nhập
            if (Session["AdminUser"] == null)
            {
                Response.Redirect("DangNhap.aspx");
            }

            if (!IsPostBack)
            {
                LoadDuLieu();
            }
        }

        void LoadDuLieu()
        {
            // Load tin tức giảm dần theo ID
            DataTable dt = kn.laydata("SELECT * FROM BanTin ORDER BY MaTin DESC");
            GridView1.DataSource = dt;
            GridView1.DataBind();
            lblTongTin.Text = dt.Rows.Count.ToString();
        }

        // --- HÀM MỚI: Đổ dữ liệu vào DropDownList ở Footer ---
        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            // Kiểm tra nếu dòng hiện tại là dòng Footer (dòng dưới cùng)
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                // Tìm DropDownList trong dòng Footer
                DropDownList ddl = (DropDownList)e.Row.FindControl("ddlLoaiNew");
                if (ddl != null)
                {
                    // Lấy danh sách Loại Tin từ CSDL
                    DataTable dtLoai = kn.laydata("SELECT * FROM LoaiTin");

                    // Gán dữ liệu
                    ddl.DataSource = dtLoai;
                    ddl.DataTextField = "TenLoai"; // Cái hiện lên (VD: Thể thao)
                    ddl.DataValueField = "MaLoai"; // Cái giá trị ngầm (VD: 3)
                    ddl.DataBind();
                }
            }
        }

        protected void btnThem_Click(object sender, EventArgs e)
        {
            TextBox txtTD = (TextBox)GridView1.FooterRow.FindControl("txtTieuDeNew");
            TextBox txtTT = (TextBox)GridView1.FooterRow.FindControl("txtTomTatNew");
            FileUpload fileHinh = (FileUpload)GridView1.FooterRow.FindControl("fileHinhNew");

            // Tìm DropDownList để lấy giá trị đã chọn
            DropDownList ddl = (DropDownList)GridView1.FooterRow.FindControl("ddlLoaiNew");
            string maLoaiDaChon = ddl.SelectedValue;

            string tenAnh = "no-image.jpg";

            if (fileHinh.HasFile)
            {
                tenAnh = fileHinh.FileName;
                string path = Server.MapPath("~/images/" + tenAnh);
                fileHinh.SaveAs(path);
            }

            string sql = "INSERT INTO BanTin(TieuDe, TomTat, HinhAnh, NgayDang, LuotXem, MaLoai) " +
                         "VALUES(N'" + txtTD.Text + "', N'" + txtTT.Text + "', '" + tenAnh + "', GETDATE(), 0, " + maLoaiDaChon + ")";

            int kq = kn.xuly(sql);

            if (kq > 0)
            {
                Response.Write("<script>alert('Thêm tin thành công!');</script>");
                LoadDuLieu();
            }
            else
            {
                Response.Write("<script>alert('Thêm thất bại!');</script>");
            }
        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            string maTin = GridView1.DataKeys[e.RowIndex].Value.ToString();
            string sql = "DELETE FROM BanTin WHERE MaTin = " + maTin;
            int kq = kn.xuly(sql);
            if (kq > 0)
            {
                Response.Write("<script>alert('Đã xóa thành công!');</script>");
                LoadDuLieu();
            }
        }

        // 1. Sự kiện bấm nút Sửa -> Chuyển dòng đó sang chế độ nhập
        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            LoadDuLieu(); // Load lại để hiển thị ô text box
        }

        // 2. Sự kiện bấm nút Hủy -> Quay về chế độ xem
        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            LoadDuLieu();
        }

        // 3. Sự kiện bấm nút Lưu -> Cập nhật vào CSDL
        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            // Lấy Mã Tin
            string maTin = GridView1.DataKeys[e.RowIndex].Value.ToString();

            // Lấy dữ liệu từ các TextBox trong EditItemTemplate
            TextBox txtTieuDe = (TextBox)GridView1.Rows[e.RowIndex].FindControl("txtTieuDeEdit");
            TextBox txtTomTat = (TextBox)GridView1.Rows[e.RowIndex].FindControl("txtTomTatEdit");
            TextBox txtMaLoai = (TextBox)GridView1.Rows[e.RowIndex].FindControl("txtMaLoaiEdit");

            // Câu lệnh Update
            string sql = "UPDATE BanTin SET TieuDe = N'" + txtTieuDe.Text + "', TomTat = N'" + txtTomTat.Text + "', MaLoai=" + txtMaLoai.Text + " WHERE MaTin=" + maTin;

            int kq = kn.xuly(sql);

            if (kq > 0)
            {
                // Cập nhật thành công
                GridView1.EditIndex = -1;
                LoadDuLieu();
            }
            else
            {
                Response.Write("<script>alert('Cập nhật thất bại');</script>");
            }
        }
    }
}