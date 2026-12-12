<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DangNhap.aspx.cs" Inherits="BanVeTauTrucTuyen.NguoiDung.DangNhap" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
   <title>Đăng nhập hệ thống</title>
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
        .remember-me {
            display: flex;
            align-items: center;
        }
        .remember-me input {
            margin-right: 5px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h2>Đăng nhập hệ thống</h2>
            
            <div class="form-group">
                <label for="txtTenDangNhap">Tên đăng nhập:</label>
                <asp:TextBox ID="txtTenDangNhap" runat="server" CssClass="form-control" required="required"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label for="txtMatKhau">Mật khẩu:</label>
                <asp:TextBox ID="txtMatKhau" runat="server" TextMode="Password" CssClass="form-control" required="required"></asp:TextBox>
            </div>
            
            <div class="form-group remember-me">
                <asp:CheckBox ID="cbNhoToi" runat="server" />
                <label for="cbNhoToi">Ghi nhớ đăng nhập</label>
            </div>
            
            <div class="form-group" style="text-align: center;">
                <asp:Button ID="btnDangNhap" runat="server" Text="Đăng nhập" CssClass="btn btn-primary" OnClick="btnDangNhap_Click" />
                <br />
                <br />
                <asp:HyperLink ID="hlDangKy" runat="server" NavigateUrl="DangKy.aspx" Text="Chưa có tài khoản? Đăng ký"></asp:HyperLink>
            </div>
            
            <div class="form-group" style="text-align: center;">
                <asp:Label ID="lblThongBao" runat="server" CssClass="text-danger"></asp:Label>
            </div>
        </div>
    </form>
</body>
</html>