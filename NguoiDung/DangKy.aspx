<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DangKy.aspx.cs" Inherits="BanVeTauTrucTuyen.NguoiDung.DangKy" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<title>Đăng ký tài khoản</title>
    <style>
        .container {
            max-width: 500px;
            margin: 50px auto;
            padding: 20px;
            border: 1px solid #ddd;
            border-radius: 5px;
            box-shadow: 0 0 10px rgba(0,0,0,0.1);
        }
        .form-group {
            margin-bottom: 15px;
        }
        .form-group label {
            display: block;
            margin-bottom: 5px;
            font-weight: bold;
        }
        .form-control {
            width: 100%;
            padding: 8px;
            border: 1px solid #ddd;
            border-radius: 4px;
            box-sizing: border-box;
        }
        .btn {
            padding: 10px 15px;
            border: none;
            border-radius: 4px;
            cursor: pointer;
        }
        .btn-primary {
            background-color: #0056b3;
            color: white;
        }
        .text-danger {
            color: red;
        }
        .text-success {
            color: green;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h2>Đăng ký tài khoản</h2>
            
            <div class="form-group">
                <label for="txtHoTen">Họ và tên:</label>
                <asp:TextBox ID="txtHoTen" runat="server" CssClass="form-control" required="required"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label for="txtTenDangNhap">Tên đăng nhập:</label>
                <asp:TextBox ID="txtTenDangNhap" runat="server" CssClass="form-control" required="required"></asp:TextBox>
                <asp:Label ID="lblTenDangNhapError" runat="server" CssClass="text-danger"></asp:Label>
            </div>
            
            <div class="form-group">
                <label for="txtMatKhau">Mật khẩu:</label>
                <asp:TextBox ID="txtMatKhau" runat="server" TextMode="Password" CssClass="form-control" required="required"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label for="txtNhapLaiMatKhau">Nhập lại mật khẩu:</label>
                <asp:TextBox ID="txtNhapLaiMatKhau" runat="server" TextMode="Password" CssClass="form-control" required="required"></asp:TextBox>
                <asp:CompareValidator ID="cvMatKhau" runat="server" 
                    ControlToValidate="txtNhapLaiMatKhau"
                    ControlToCompare="txtMatKhau"
                    ErrorMessage="Mật khẩu không khớp" 
                    CssClass="text-danger"
                    Display="Dynamic"></asp:CompareValidator>
            </div>
            
            <div class="form-group">
                <label for="txtEmail">Email:</label>
                <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" CssClass="form-control" required="required"></asp:TextBox>
                <asp:Label ID="lblEmailError" runat="server" CssClass="text-danger"></asp:Label>
            </div>
            
            <div class="form-group">
                <label for="txtSoDienThoai">Số điện thoại:</label>
                <asp:TextBox ID="txtSoDienThoai" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
            
            <div class="form-group" style="text-align: center;">
                <asp:Button ID="btnDangKy" runat="server" Text="Đăng ký" CssClass="btn btn-primary" OnClick="btnDangKy_Click" />
                <br />
                <br />
                <asp:HyperLink ID="hlDangNhap" runat="server" NavigateUrl="DangNhap.aspx" Text="Đã có tài khoản? Đăng nhập"></asp:HyperLink>
            </div>
            
            <div class="form-group" style="text-align: center;">
                <asp:Label ID="lblThongBao" runat="server" CssClass="text-success"></asp:Label>
                <asp:Label ID="lblLoi" runat="server" CssClass="text-danger"></asp:Label>
            </div>
        </div>
    </form>
</body>
</html>
