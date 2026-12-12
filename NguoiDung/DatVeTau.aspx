<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DatVeTau.aspx.cs" Inherits="BanVeTauTrucTuyen.NguoiDung.DatVeTau" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Đặt vé tàu</title>
     <link rel="stylesheet" type="text/css" href="ThietKe.css" />
</head>
<body>
    <form id="form1" runat="server">
                 <div class="header">
    <h1>Hệ thống bán vé tàu trực tuyến</h1>
</div>
  <div class="menu">
    <a href="TrangChu.aspx">Trang chủ</a>
    <a href="ThongTinCaNhan.aspx">Thông tin cá nhân</a>
    <a href="LichSuMua.aspx">Lịch sử mua</a>
    <asp:LoginStatus ID="LoginStatus1" runat="server" LogoutText="Đăng xuất" LoginText="Đăng nhập" 
        style="float:right; color:white; padding:14px 16px;" OnLoggingOut="LoginStatus1_LoggingOut" />
</div>
<div class="content">
    
    <div class="container">
    <!-- Cột trái: Thông tin chuyến tàu -->
    <div class="left-column">
        <div class="card">
            <h2>Thông tin chuyến tàu</h2>
            <h3><asp:Label ID="lblTenTau" runat="server" Text=""></asp:Label></h3>
            <p><strong>Số hiệu:</strong> <asp:Label ID="lblSoHieu" runat="server" Text=""></asp:Label></p>
            <p><strong>Tuyến đường:</strong> <asp:Label ID="lblTuyenDuong" runat="server" Text=""></asp:Label></p>
            <p><strong>Giờ khởi hành:</strong> <asp:Label ID="lblGioKhoiHanh" runat="server" Text=""></asp:Label></p>
            <p><strong>Giờ đến:</strong> <asp:Label ID="lblGioDen" runat="server" Text=""></asp:Label></p>
        </div>
    </div>

    <!-- Cột phải: Form đặt vé -->
    <div class="right-column">
        <div class="card">
            <h3>Chọn loại vé</h3>
            <label><strong>Loại vé:</strong></label><br />
            <asp:DropDownList ID="ddlLoaiVe" runat="server" AutoPostBack="True"
                              OnSelectedIndexChanged="ddlLoaiVe_SelectedIndexChanged"
                              CssClass="dropdown-ve" />
            <p class="gia-ve"><strong>Giá vé:</strong> <asp:Label ID="lblGiaVe" runat="server" Text=""></asp:Label></p>
        </div>

        <div class="card">
            <h3>Chọn chỗ ngồi</h3>
            <asp:RadioButtonList ID="rblGheNgoi" runat="server" RepeatColumns="5" 
                                 RepeatDirection="Horizontal" CssClass="seat-selection" />
        </div>

        <div class="card">
            <h3>Thông tin hành khách</h3>
            <asp:TextBox ID="txtTenHanhKhach" runat="server" placeholder="Họ tên hành khách" CssClass="input-text" />
            <asp:TextBox ID="txtCMND" runat="server" placeholder="Số CMND/CCCD" CssClass="input-text" />
            <asp:Button ID="btnDatVe" runat="server" Text="Đặt vé" CssClass="btn-primary" OnClick="btnDatVe_Click" />
        </div>
        <div style="text-align:center">
            <asp:Label ID="DV" runat="server" ForeColor="Lime"></asp:Label></div>
    </div>
</div>
    </div>
<footer>
    <p>© 2023 Hệ thống bán vé tàu trực tuyến. All rights reserved.</p>
</footer>
    </form>
</body>
</html>
