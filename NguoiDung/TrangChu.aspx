<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TrangChu.aspx.cs" Inherits="BanVeTauTrucTuyen.NguoiDung.TrangChu" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Trang chủ </title>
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
            <h2>Thông tin các chuyến tàu</h2>
    
    <div class="train-list">
        <asp:Repeater ID="rptTau" runat="server">
            <ItemTemplate>
                <div class="train-card">
                    <h3><%# Eval("TenTau") %></h3>
                    <p>Số hiệu: <%# Eval("SoHieuTau") %></p>
                    <p>Tuyến đường: <%# GetTenTuyen(Eval("MaTuyen").ToString()) %></p>
                    <p>Số ghế: <%# Eval("TongSoGhe") %></p>
                    <asp:HyperLink ID="hlDatVe" runat="server" 
                        NavigateUrl='<%# "DatVeTau.aspx?maTau=" + Eval("MaTau") %>' 
                        Text="Xem chi tiết" CssClass="btn-primary" />
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
    
    <h2>Lịch trình tàu</h2>
    <asp:GridView ID="gvLichTrinh" runat="server" AutoGenerateColumns="False" CssClass="schedule-table">
        <Columns>
            <asp:BoundField DataField="TenTau" HeaderText="Tên tàu" />
            <asp:BoundField DataField="GioKhoiHanh" HeaderText="Giờ khởi hành" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
            <asp:BoundField DataField="GioDen" HeaderText="Giờ đến" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
            <asp:BoundField DataField="TenTuyen" HeaderText="Tuyến đường" />
        </Columns>
    </asp:GridView>
    
    <h2>Danh sách nhà ga</h2>
    <asp:GridView ID="gvNhaGa" runat="server" AutoGenerateColumns="False" CssClass="schedule-table" OnSelectedIndexChanged="gvNhaGa_SelectedIndexChanged">
        <Columns>
            <asp:BoundField DataField="TenNhaGa" HeaderText="Tên nhà ga" />
            <asp:BoundField DataField="DiaChi" HeaderText="Địa chỉ" />
            <asp:HyperLinkField Text="Xem chi tiết" DataNavigateUrlFields="MaNhaGa" 
                DataNavigateUrlFormatString="ThongTinNhaGa.aspx?maNhaGa={0}" />
        </Columns>
    </asp:GridView>
        </div>
        
        <footer>
            <p>© 2023 Hệ thống bán vé tàu trực tuyến. All rights reserved.</p>
        </footer>
    </form>
</body>
</html>
