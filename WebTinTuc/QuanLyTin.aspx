<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="QuanLyTin.aspx.cs" Inherits="DoAnBlog.QuanLyTin" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Quản Lý Tin Tức</title>
    <style>
        body { font-family: Arial, sans-serif; padding: 20px; }
        h1 { color: #d00000; text-align: center; }
        .grid-view { width: 100%; border-collapse: collapse; margin-top: 20px; }
        .grid-view th { background-color: #333; color: white; padding: 10px; }
        .grid-view td { padding: 8px; border: 1px solid #ddd; text-align: center; }
        .input-text { width: 95%; padding: 5px; }
        .btn { padding: 5px 10px; cursor: pointer; background: #007bff; color: white; border: none; }
        .btn-del { background: #dc3545; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>TRANG QUẢN TRỊ TIN TỨC</h1>
            <p><a href="TrangChu.aspx">← Về trang chủ xem kết quả</a></p>

            <p style="text-align:center; font-weight:bold; color: blue;">
                Tổng số bài viết hiện có: <asp:Label ID="lblTongTin" runat="server" Text="0" ForeColor="Red"></asp:Label> bài.
            </p>

            <asp:GridView ID="GridView1" runat="server" 
                AutoGenerateColumns="False" 
                ShowFooter="True" 
                DataKeyNames="MaTin"
                CssClass="grid-view"
                OnRowDeleting="GridView1_RowDeleting"
                OnRowDataBound="GridView1_RowDataBound"
                OnRowEditing="GridView1_RowEditing"
                OnRowCancelingEdit="GridView1_RowCancelingEdit"
                OnRowUpdating="GridView1_RowUpdating">
                
                <Columns>
                    <asp:BoundField DataField="MaTin" HeaderText="Mã" ReadOnly="True" />

                    <asp:TemplateField HeaderText="Tiêu Đề">
                        <ItemTemplate><%# Eval("TieuDe") %></ItemTemplate>
                        <EditItemTemplate>
                             <asp:TextBox ID="txtTieuDeEdit" runat="server" Text='<%# Bind("TieuDe") %>' CssClass="input-text"></asp:TextBox>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <asp:TextBox ID="txtTieuDeNew" runat="server" CssClass="input-text" Placeholder="Nhập tiêu đề..."></asp:TextBox>
                        </FooterTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Hình Ảnh">
                        <ItemTemplate>
                            <asp:Image ID="imgView" runat="server" ImageUrl='<%# "~/images/" + Eval("HinhAnh") %>' Width="80px" />
                        </ItemTemplate>
                        <FooterTemplate>
                            <asp:FileUpload ID="fileHinhNew" runat="server" />
                        </FooterTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Tóm Tắt">
                        <ItemTemplate><%# Eval("TomTat") %></ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtTomTatEdit" runat="server" Text='<%# Bind("TomTat") %>' CssClass="input-text"></asp:TextBox>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <asp:TextBox ID="txtTomTatNew" runat="server" CssClass="input-text" Placeholder="Nhập tóm tắt..."></asp:TextBox>
                        </FooterTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Loại Tin">
                        <ItemTemplate>
                            <%# Eval("MaLoai") %> 
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtMaLoaiEdit" runat="server" Text='<%# Bind("MaLoai") %>' Width="50px" TextMode="Number"></asp:TextBox>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <asp:DropDownList ID="ddlLoaiNew" runat="server" CssClass="input-text"></asp:DropDownList>
                        </FooterTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Tác vụ">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnSua" runat="server" CommandName="Edit" Text="Sửa" ForeColor="Blue"></asp:LinkButton>
                            &nbsp;|&nbsp;
                            <asp:LinkButton ID="btnXoa" runat="server" CommandName="Delete" 
                                OnClientClick="return confirm('Bạn có chắc muốn xóa tin này?');" 
                                Text="Xóa" ForeColor="Red"></asp:LinkButton>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:LinkButton ID="btnLuu" runat="server" CommandName="Update" Text="Lưu" ForeColor="Green"></asp:LinkButton>
                            &nbsp;|&nbsp;
                            <asp:LinkButton ID="btnHuy" runat="server" CommandName="Cancel" Text="Hủy" ForeColor="Gray"></asp:LinkButton>
                        </EditItemTemplate>
                        <FooterTemplate>
                            <asp:Button ID="btnThem" runat="server" Text="Thêm Mới" OnClick="btnThem_Click" CssClass="btn" />
                        </FooterTemplate>
                    </asp:TemplateField>
                </Columns>

            </asp:GridView>
        </div>
    </form>
</body>
</html>