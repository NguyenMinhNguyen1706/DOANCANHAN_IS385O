<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ChiTietTin.aspx.cs" Inherits="DoAnBlog.ChiTietTin" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Chi Tiết Tin Tức</title>
    <style>
        body { font-family: Arial, sans-serif; background-color: #f9f9f9; padding: 20px; }
        .container { width: 800px; margin: 0 auto; background: #fff; padding: 30px; border-radius: 5px; box-shadow: 0 0 10px rgba(0,0,0,0.1); }
        .tieu-de { color: #d00000; font-size: 28px; margin-bottom: 10px; border-bottom: 1px solid #eee; padding-bottom: 10px; }
        .thong-tin { color: #777; font-style: italic; font-size: 13px; margin-bottom: 20px; }
        .hinh-anh-lon { text-align: center; margin-bottom: 20px; }
        .hinh-anh-lon img { max-width: 100%; border-radius: 4px; }
        .noi-dung { line-height: 1.6; font-size: 16px; text-align: justify; }
        .nut-ve { display: inline-block; margin-top: 30px; text-decoration: none; color: blue; font-weight: bold; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h1 class="tieu-de">
                <asp:Label ID="lblTieuDe" runat="server" Text="Tiêu đề bài viết"></asp:Label>
            </h1>

            <div class="thong-tin">
                Ngày đăng: <asp:Label ID="lblNgayDang" runat="server"></asp:Label> | 
                Lượt xem: <asp:Label ID="lblLuotXem" runat="server"></asp:Label>
            </div>

            <div class="hinh-anh-lon">
                <asp:Image ID="imgHinh" runat="server" />
            </div>

            <div class="noi-dung">
                <asp:Label ID="lblNoiDung" runat="server" Text="Nội dung..."></asp:Label>
            </div>

            <a href="TrangChu.aspx" class="nut-ve">← Quay lại trang chủ</a>
        </div>
    </form>
</body>
</html>