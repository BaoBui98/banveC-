<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LichSuMua.aspx.cs" Inherits="BanVeTauTrucTuyen.NguoiDung.LichSuMua" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Lịch sử mua</title>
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
        style="float:right; color:white; padding:14px 16px;" OnLoggingOut="LoginStatus1_LoggingOut1" />
</div>
        <div class="content">
        
        <h2>Lịch sử đặt vé của bạn</h2>
    
    <asp:GridView ID="gvLichSu" runat="server" AutoGenerateColumns="False" CssClass="schedule-table" 
        OnRowCommand="gvLichSu_RowCommand">
        <Columns>
            <asp:BoundField DataField="MaDatVe" HeaderText="Mã đặt vé" />
            <asp:BoundField DataField="NgayDat" HeaderText="Ngày đặt" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
            <asp:BoundField DataField="TenTau" HeaderText="Tên tàu" />
            <asp:BoundField DataField="GioKhoiHanh" HeaderText="Giờ khởi hành" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
            <asp:BoundField DataField="TongTien" HeaderText="Tổng tiền" DataFormatString="{0:N0} VNĐ" />
            <asp:BoundField DataField="TrangThai" HeaderText="Trạng thái" />
            <asp:TemplateField>
                <ItemTemplate>
                    <asp:Button ID="btnChiTiet" runat="server" Text="Xem chi tiết" CommandName="XemChiTiet" 
                        CommandArgument='<%# Eval("MaDatVe") %>' CssClass="btn-primary" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
    
    <asp:Panel ID="pnlChiTiet" runat="server" Visible="false">
        <h3>Chi tiết đặt vé</h3>
        <asp:GridView ID="gvChiTiet" runat="server" AutoGenerateColumns="False" CssClass="schedule-table">
            <Columns>
                <asp:BoundField DataField="TenHanhKhach" HeaderText="Hành khách" />
                <asp:BoundField DataField="CMND" HeaderText="CMND/CCCD" />
                <asp:BoundField DataField="TenLoai" HeaderText="Loại vé" />
                <asp:BoundField DataField="SoGhe" HeaderText="Số ghế" />
                <asp:BoundField DataField="Toa" HeaderText="Toa" />
                <asp:BoundField DataField="GiaVe" HeaderText="Giá vé" DataFormatString="{0:N0} VNĐ" />
            </Columns>
        </asp:GridView>
    </asp:Panel>
            </div>
    </form>
</body>
</html>
