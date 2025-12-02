<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TrangChu.aspx.cs" Inherits="DoAnBlog.TrangChu" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Trang Chủ - Blog Tin Tức</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 0; padding: 20px; background-color: #f4f4f4; }
        .container { width: 1000px; margin: 0 auto; display: flex; } 
        
        /* CỘT TRÁI: MENU */
        .sidebar { width: 250px; background: #fff; padding: 20px; border-right: 1px solid #ddd; }
        .sidebar h3 { color: #d00000; border-bottom: 2px solid #d00000; padding-bottom: 10px; }
        .menu-list a { display: block; padding: 10px; text-decoration: none; color: #333; border-bottom: 1px dashed #ccc; }
        .menu-list a:hover { background-color: #eee; color: red; font-weight: bold; }

        /*CỘT PHẢI: TIN TỨC */
        .content { flex: 1; background: #fff; padding: 20px; margin-left: 20px; }
        .tin-item { border-bottom: 1px solid #ddd; padding: 15px 0; display: flex; }
        .tin-hinh { width: 150px; height: 100px; object-fit: cover; margin-right: 20px; border: 1px solid #ccc; }
        .tin-content h3 { margin: 0 0 10px; }
        .tin-content h3 a { text-decoration: none; color: #333; }
        .tin-content h3 a:hover { color: red; }
        .ngay-dang { font-size: 12px; color: #777; font-style: italic; }
    </style>
</head>
<body>
    <div style="background:#333; color:white; padding:10px; text-align:center; margin-top:20px;">
        Tổng truy cập: <%= Application["SoLuotTruyCap"] %> | Đang Online: <%= Application["SLOnline"] %>
    </div>
    <form id="form1" runat="server">
        <div class="container">
            <div class="sidebar">
                <div style="margin-bottom: 20px; border-bottom: 1px solid #eee; padding-bottom: 20px;">
                    <h3>TÌM KIẾM</h3>
                    <asp:TextBox ID="txtTuKhoa" runat="server" Placeholder="Nhập tên bài viết..." 
                    Style="width: 90%; padding: 8px; margin-bottom: 10px; border: 1px solid #ccc;">
                    </asp:TextBox>
        
                    <asp:Button ID="btnTim" runat="server" Text="Tìm kiếm" OnClick="btnTim_Click" 
                    Style="width: 100%; padding: 8px; background: #333; color: white; border: none; cursor: pointer;" />
                </div>

                <h3>DANH MỤC</h3>
                <div class="menu-list">
                    <a href="TrangChu.aspx">⚡ Tất cả tin tức</a>
                    
                    <asp:DataList ID="dlDanhMuc" runat="server" Width="100%">
                        <ItemTemplate>
                            <a href='TrangChu.aspx?maloai=<%# Eval("MaLoai") %>'>
                                📂 <%# Eval("TenLoai") %>
                            </a>
                        </ItemTemplate>
                    </asp:DataList>
                </div>
                
                <br />
                <hr />
                <p><a href="QuanLyTin.aspx" style="color:blue">→ Vào trang Quản Trị</a></p>
            </div>

            <div class="content">
                <h1 style="text-align:center; border-bottom: 2px solid red; padding-bottom: 10px;">
                    <asp:Label ID="lblTieuDe" runat="server" Text="TIN TỨC MỚI NHẤT"></asp:Label>
                </h1>
                
                <asp:DataList ID="DataList1" runat="server" Width="100%">
                    <ItemTemplate>
                        <div class="tin-item">
                            <div>
                                <asp:Image ID="imgHinh" runat="server" CssClass="tin-hinh" 
                                    ImageUrl='<%# "~/images/" + Eval("HinhAnh") %>' />
                            </div>
                            <div class="tin-content">
                                <h3>
                                    <a href='ChiTietTin.aspx?id=<%# Eval("MaTin") %>'>
                                        <%# Eval("TieuDe") %>
                                    </a>
                                </h3>
                                <p class="ngay-dang">
                                    Ngày đăng: <%# Eval("NgayDang", "{0:dd/MM/yyyy}") %> - Lượt xem: <%# Eval("LuotXem") %>
                                </p>
                                <p><%# Eval("TomTat") %></p>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:DataList>
                <asp:Label ID="lblThongBao" runat="server" ForeColor="Red" Font-Italic="True"></asp:Label>
            </div>

        </div>
    </form>
</body>
</html>