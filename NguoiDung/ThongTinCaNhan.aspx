<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ThongTinCaNhan.aspx.cs" Inherits="BanVeTauTrucTuyen.NguoiDung.ThongTinCaNhan" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Thông tin cá nhân</title>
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
   <div class="profile-box">
    <h2>Thông tin cá nhân</h2>
    <div class="profile-item"><strong>Họ tên:</strong> <asp:Label ID="lblHoTen" runat="server" /></div>
    <div class="profile-item"><strong>Email:</strong> <asp:Label ID="lblEmail" runat="server" /></div>
    <div class="profile-item"><strong>Số điện thoại:</strong> <asp:Label ID="lblSoDienThoai" runat="server" /></div>
    <div class="profile-item"><strong>Vai trò:</strong> <asp:Label ID="lblVaiTro" runat="server" /></div>
</div>

</div>

<footer>
    <p>© 2023 Hệ thống bán vé tàu trực tuyến. All rights reserved.</p>
</footer>
    </form>
</body>
</html>
