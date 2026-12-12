<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DangNhap.aspx.cs" Inherits="BanVeTauTrucTuyen.Admin.DangNhap" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
      <title>Đăng nhập hệ thống quản lý vé tàu</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.8.1/font/bootstrap-icons.css" />
    <style>
        :root {
            --primary-color: #3a7bd5;
            --secondary-color: #00d2ff;
        }
        
        body {
            background: linear-gradient(135deg, var(--primary-color), var(--secondary-color));
            height: 100vh;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        }
        
        .login-container {
            max-width: 400px;
            margin: auto;
            padding-top: 100px;
        }
        
        .login-card {
            border: none;
            border-radius: 10px;
            box-shadow: 0 10px 30px rgba(0, 0, 0, 0.2);
            overflow: hidden;
        }
        
        .login-header {
            background: linear-gradient(135deg, var(--primary-color), var(--secondary-color));
            color: white;
            padding: 20px;
            text-align: center;
        }
        
        .login-body {
            padding: 30px;
            background-color: white;
        }
        
        .form-control {
            height: 45px;
            border-radius: 5px;
        }
        
        .btn-login {
            background: linear-gradient(135deg, var(--primary-color), var(--secondary-color));
            border: none;
            height: 45px;
            border-radius: 5px;
            font-weight: 500;
        }
        
        .input-group-text {
            background-color: #f8f9fa;
        }
        
        .logo {
            width: 80px;
            height: 80px;
            margin-bottom: 15px;
        }
    </style>
</head>
<body>
    <div class="container login-container">
        <div class="card login-card">
            <div class="login-header">
                <img src="https://upload.wikimedia.org/wikipedia/commons/9/95/Logo_Tr%C6%B0%E1%BB%9Dng_%C4%90%E1%BA%A1i_h%E1%BB%8Dc_M%E1%BB%9F_H%C3%A0_N%E1%BB%99i.png" alt="Logo" class="logo" />
                <h3>HỆ THỐNG QUẢN LÝ VÉ TÀU</h3>
                <p class="mb-0">Đăng nhập tài khoản Admin</p>
            </div>
            <div class="login-body">
                <form id="form1" runat="server">
                    <div class="mb-3">
                        <label for="txtUsername" class="form-label">Tên đăng nhập</label>
                        <div class="input-group">
                            <span class="input-group-text"><i class="bi bi-person-fill"></i></span>
                            <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" 
                                placeholder="Nhập tên đăng nhập" required></asp:TextBox>
                        </div>
                    </div>
                    <div class="mb-3">
                        <label for="txtPassword" class="form-label">Mật khẩu</label>
                        <div class="input-group">
                            <span class="input-group-text"><i class="bi bi-lock-fill"></i></span>
                            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" 
                                CssClass="form-control" placeholder="Nhập mật khẩu" required></asp:TextBox>
                        </div>
                    </div>
                    <div class="mb-3 form-check">
                        <asp:CheckBox ID="cbRemember" runat="server" CssClass="form-check-input" />
                        <label class="form-check-label" for="cbRemember">Ghi nhớ đăng nhập</label>
                    </div>
                    <asp:Button ID="btnLogin" runat="server" Text="Đăng nhập" 
                        CssClass="btn btn-login btn-block w-100" OnClick="btnLogin_Click" />
                    
                    <div class="mt-3 text-center">
                        <asp:Label ID="lblMessage" runat="server" CssClass="text-danger" Visible="false"></asp:Label>
                    </div>
                    
                    
                </form>
            </div>
        </div>
    </div>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
