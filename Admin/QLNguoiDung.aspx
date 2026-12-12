<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="QLNguoiDung.aspx.cs" Inherits="BanVeTauTrucTuyen.Admin.QLNguoiDung" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
     <title>Hệ thống bán vé tàu hỏa</title>
 
    <link rel="stylesheet" type="text/css" href="DieuChinh.css" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.8.1/font/bootstrap-icons.css" />
    <style>
        :root {
            --primary-color: #3a7bd5;
            --secondary-color: #00d2ff;
        }
        
        body {
            background-color: #f8f9fa;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        }
        
        .header {
            background: linear-gradient(135deg, var(--primary-color), var(--secondary-color));
            color: white;
            padding: 15px 0;
            margin-bottom: 20px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
        }
        
        .menu {
            background-color: white;
            padding: 10px 0;
            margin-bottom: 30px;
            box-shadow: 0 2px 5px rgba(0,0,0,0.1);
        }
        
        .menu a {
            color: #495057;
            padding: 10px 15px;
            text-decoration: none;
            font-weight: 500;
            transition: all 0.3s;
        }
        
        .menu a:hover {
            color: var(--primary-color);
        }
        
        .main-content {
            background-color: white;
            padding: 20px;
            border-radius: 8px;
            box-shadow: 0 0 15px rgba(0,0,0,0.05);
        }
        
        .card {
            border: none;
            border-radius: 10px;
            box-shadow: 0 0 15px rgba(0,0,0,0.05);
            transition: transform 0.3s;
        }
        
        .card:hover {
            transform: translateY(-5px);
        }
        
        .status-badge {
            padding: 5px 10px;
            border-radius: 20px;
            font-size: 0.8rem;
            font-weight: 500;
        }
        
        .status-DaDat {
            background-color: #d4edda;
            color: #155724;
        }
        
        .status-ChoXacNhan {
            background-color: #fff3cd;
            color: #856404;
        }
        
        .status-DaHuy {
            background-color: #f8d7da;
            color: #721c24;
        }
        
        .payment-status {
            padding: 5px 10px;
            border-radius: 20px;
            font-size: 0.8rem;
            font-weight: 500;
        }
        
        .payment-DaThanhToan {
            background-color: #d4edda;
            color: #155724;
        }
        
        .payment-ChuaThanhToan {
            background-color: #fff3cd;
            color: #856404;
        }
        
        .payment-HoanTien {
            background-color: #f8d7da;
            color: #721c24;
        }
        
        .booking-details {
            background-color: #f8f9fa;
            border-radius: 8px;
            padding: 20px;
            margin-bottom: 20px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="header text-center">
            <h1>QUẢN LÝ MUA VÉ TÀU HỎA</h1>
        </div>

        <div class="menu text-center">
            <a href="https://localhost:44305/NguoiDung/TrangChu.aspx"><i class="bi bi-house-door"></i> Trang chủ</a>
            <a href="QLNguoiDung.aspx"><i class="bi bi-people"></i> Quản lý người dùng</a>
            <a href="QLBanVeTau.aspx"><i class="bi bi-train-front"></i> Quản lý bán vé tàu</a>
            <a href="QLMuaVeTau.aspx" class="active"><i class="bi bi-ticket-perforated"></i> Quản lý mua vé</a>
        </div>

     
         <div class="col-md-10 main-content">
             <h2>Quản lý người dùng</h2>
    
   
    
    <div class="mb-3">
        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Tìm kiếm người dùng..." Width="1075px"></asp:TextBox>
        <asp:Button ID="btnSearch" runat="server" Text="Tìm kiếm" CssClass="btn btn-secondary mt-2" OnClick="btnSearch_Click" />
    </div>
    
    <asp:GridView ID="gvUsers" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="False" 
        DataKeyNames="MaNguoiDung" OnRowEditing="gvUsers_RowEditing" OnRowDeleting="gvUsers_RowDeleting" OnRowUpdating="gvUsers_RowUpdating" OnRowCancelingEdit="gvUsers_RowCancelingEdit">
        <Columns>
            <asp:BoundField DataField="MaNguoiDung" HeaderText="Mã người dùng" ReadOnly="true" />
            <asp:BoundField DataField="TenDangNhap" HeaderText="Tên đăng nhập" />
            <asp:BoundField DataField="HoTen" HeaderText="Họ tên" />
            <asp:BoundField DataField="Email" HeaderText="Email" />
            <asp:BoundField DataField="SoDienThoai" HeaderText="Số điện thoại" />
            <asp:BoundField DataField="VaiTro" HeaderText="Vai trò" />
            <asp:CheckBoxField DataField="HoatDong" HeaderText="Hoạt động" />
            <asp:CommandField ShowEditButton="True" ButtonType="Button" ControlStyle-CssClass="btn btn-sm btn-warning" />
            <asp:CommandField ShowDeleteButton="True" ButtonType="Button" ControlStyle-CssClass="btn btn-sm btn-danger" />
        </Columns>
    </asp:GridView>
    
    <!-- Modal thêm người dùng -->
    
                   </div>
         
    </form>
    <script src="Scripts/bootstrap.bundle.min.js"></script>
</body>
</html>
