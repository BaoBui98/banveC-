<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ThongTinNhaGa.aspx.cs" Inherits="BanVeTauTrucTuyen.NguoiDung.ThongTinNhaGa" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Thông tin nhà ga</title>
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
        <div class="station-info">
        <h2><asp:Label ID="lblTenNhaGa" runat="server" Text=""></asp:Label></h2>
        <p><strong>Địa chỉ:</strong> <asp:Label ID="lblDiaChi" runat="server" Text=""></asp:Label></p>
        <p><asp:Label ID="lblMoTa" runat="server" Text=""></asp:Label></p>
    </div>
    
    <h3>Lịch trình tàu tại nhà ga này</h3>
    <asp:GridView ID="gvLichTrinh" runat="server" AutoGenerateColumns="False" CssClass="schedule-table">
        <Columns>
            <asp:BoundField DataField="TenTau" HeaderText="Tên tàu" />
            <asp:BoundField DataField="GioKhoiHanh" HeaderText="Giờ khởi hành" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
            <asp:BoundField DataField="GioDen" HeaderText="Giờ đến" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
            <asp:BoundField DataField="TenTuyen" HeaderText="Tuyến đường" />
            <asp:HyperLinkField Text="Đặt vé" DataNavigateUrlFields="MaLichTrinh" 
                DataNavigateUrlFormatString="DatVeTau.aspx?maLichTrinh={0}" />
        </Columns>
    </asp:GridView>
    </div>
    
    <footer>
        <p>© 2023 Hệ thống bán vé tàu trực tuyến. All rights reserved.</p>
    </footer>
    </form>
</body>
</html>
