<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DangNhap.aspx.cs" Inherits="BanVeTauTrucTuyen.NguoiDung.DangNhap" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Đăng nhập - Hệ thống bán vé tàu trực tuyến</title>
    <style>
        * {
            box-sizing: border-box;
            margin: 0;
            padding: 0;
        }

        body {
            min-height: 100vh;
            font-family: 'Segoe UI', -apple-system, BlinkMacSystemFont, Roboto, Helvetica, Arial, sans-serif;
            background: linear-gradient(135deg, #0b3b75 0%, #0056b3 50%, #0ea5e9 100%);
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 24px;
            color: #1e293b;
        }

        .login-wrapper {
            width: 100%;
            max-width: 430px;
        }

        .login-card {
            background: #ffffff;
            border-radius: 18px;
            box-shadow: 0 24px 50px rgba(8, 28, 66, 0.28);
            overflow: hidden;
            animation: fadeUp 0.35s ease-out;
        }

        @keyframes fadeUp {
            from {
                opacity: 0;
                transform: translateY(14px);
            }
            to {
                opacity: 1;
                transform: translateY(0);
            }
        }

        .login-header {
            background: linear-gradient(135deg, #004699 0%, #0066cc 100%);
            padding: 32px 28px 26px;
            text-align: center;
            color: #ffffff;
        }

        .brand-icon {
            width: 58px;
            height: 58px;
            margin: 0 auto 14px;
            background: rgba(255, 255, 255, 0.16);
            border: 1px solid rgba(255, 255, 255, 0.25);
            border-radius: 16px;
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .login-header h2 {
            font-size: 22px;
            font-weight: 700;
            letter-spacing: -0.2px;
            margin-bottom: 6px;
        }

        .login-header p {
            font-size: 13.5px;
            color: rgba(255, 255, 255, 0.85);
        }

        .login-body {
            padding: 30px 28px 26px;
        }

        .alert-message {
            display: block;
            margin-bottom: 18px;
            padding: 11px 14px;
            border-radius: 10px;
            background-color: #fef2f2;
            border: 1px solid #fecaca;
            color: #dc2626;
            font-size: 13.5px;
            font-weight: 500;
            text-align: center;
        }

        .alert-message:empty {
            display: none;
        }

        .form-group {
            margin-bottom: 18px;
        }

        .form-group label {
            display: block;
            margin-bottom: 7px;
            font-size: 13.5px;
            font-weight: 600;
            color: #334155;
        }

        .input-wrapper {
            position: relative;
            display: flex;
            align-items: center;
        }

        .input-icon {
            position: absolute;
            left: 14px;
            color: #94a3b8;
            display: flex;
            align-items: center;
            pointer-events: none;
        }

        .form-control {
            width: 100%;
            height: 46px;
            padding: 10px 14px 10px 42px;
            border: 1.5px solid #cbd5e1;
            border-radius: 10px;
            font-size: 14.5px;
            color: #0f172a;
            background-color: #f8fafc;
            transition: border-color 0.2s, box-shadow 0.2s, background-color 0.2s;
            outline: none;
        }

        .form-control:focus {
            background-color: #ffffff;
            border-color: #0056b3;
            box-shadow: 0 0 0 3.5px rgba(0, 86, 179, 0.14);
        }

        .form-control.has-toggle {
            padding-right: 44px;
        }

        .toggle-password {
            position: absolute;
            right: 10px;
            background: transparent;
            border: none;
            color: #64748b;
            cursor: pointer;
            padding: 6px;
            display: flex;
            align-items: center;
            justify-content: center;
            border-radius: 6px;
            transition: color 0.15s, background-color 0.15s;
        }

        .toggle-password:hover {
            color: #0056b3;
            background-color: #eff6ff;
        }

        .options-row {
            display: flex;
            align-items: center;
            justify-content: space-between;
            margin-bottom: 22px;
            font-size: 13.5px;
        }

        .remember-me {
            display: inline-flex;
            align-items: center;
            gap: 8px;
            cursor: pointer;
            color: #475569;
            font-weight: 500;
        }

        .remember-me input[type="checkbox"] {
            width: 16px;
            height: 16px;
            accent-color: #0056b3;
            cursor: pointer;
        }

        .back-home {
            color: #0056b3;
            text-decoration: none;
            font-weight: 500;
            transition: color 0.15s;
        }

        .back-home:hover {
            color: #003d82;
            text-decoration: underline;
        }

        .btn-primary {
            width: 100%;
            height: 46px;
            border: none;
            border-radius: 10px;
            background: linear-gradient(135deg, #0056b3 0%, #0284c7 100%);
            color: #ffffff;
            font-size: 15px;
            font-weight: 600;
            cursor: pointer;
            letter-spacing: 0.2px;
            box-shadow: 0 8px 18px rgba(0, 86, 179, 0.28);
            transition: transform 0.15s, box-shadow 0.15s, filter 0.15s;
        }

        .btn-primary:hover {
            filter: brightness(1.06);
            transform: translateY(-1px);
            box-shadow: 0 10px 22px rgba(0, 86, 179, 0.35);
        }

        .btn-primary:active {
            transform: translateY(0);
        }

        .divider {
            margin: 22px 0 18px;
            border-top: 1px solid #e2e8f0;
        }

        .register-row {
            text-align: center;
            font-size: 14px;
            color: #64748b;
        }

        .register-link {
            color: #0056b3;
            font-weight: 600;
            text-decoration: none;
            transition: color 0.15s;
        }

        .register-link:hover {
            color: #003d82;
            text-decoration: underline;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server" class="login-wrapper">
        <div class="login-card">
            <div class="login-header">
                <div class="brand-icon">
                    <svg xmlns="http://www.w3.org/2000/svg" width="30" height="30" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                        <rect x="4" y="3" width="16" height="16" rx="2"></rect>
                        <path d="M4 11h16"></path>
                        <path d="M12 3v8"></path>
                        <path d="m8 19-2 3"></path>
                        <path d="m18 22-2-3"></path>
                        <path d="M8 15h.01"></path>
                        <path d="M16 15h.01"></path>
                    </svg>
                </div>
                <h2>Đăng nhập hệ thống</h2>
                <p>Hệ thống bán vé tàu trực tuyến</p>
            </div>

            <div class="login-body">
                <asp:Label ID="lblThongBao" runat="server" CssClass="alert-message"></asp:Label>

                <div class="form-group">
                    <label for="txtTenDangNhap">Tên đăng nhập</label>
                    <div class="input-wrapper">
                        <span class="input-icon">
                            <svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                                <path d="M19 21v-2a4 4 0 0 0-4-4H9a4 4 0 0 0-4 4v2"></path>
                                <circle cx="12" cy="7" r="4"></circle>
                            </svg>
                        </span>
                        <asp:TextBox ID="txtTenDangNhap" runat="server" CssClass="form-control" placeholder="Nhập tên đăng nhập" required="required"></asp:TextBox>
                    </div>
                </div>

                <div class="form-group">
                    <label for="txtMatKhau">Mật khẩu</label>
                    <div class="input-wrapper">
                        <span class="input-icon">
                            <svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                                <rect x="3" y="11" width="18" height="11" rx="2" ry="2"></rect>
                                <path d="M7 11V7a5 5 0 0 1 10 0v4"></path>
                            </svg>
                        </span>
                        <asp:TextBox ID="txtMatKhau" runat="server" TextMode="Password" CssClass="form-control has-toggle" placeholder="Nhập mật khẩu" required="required"></asp:TextBox>
                        <button type="button" class="toggle-password" onclick="togglePassword()" title="Hiện/ẩn mật khẩu" aria-label="Hiện hoặc ẩn mật khẩu">
                            <svg id="eyeIcon" xmlns="http://www.w3.org/2000/svg" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                                <path d="M2 12s3-7 10-7 10 7 10 7-3 7-10 7-10-7-10-7Z"></path>
                                <circle cx="12" cy="12" r="3"></circle>
                            </svg>
                        </button>
                    </div>
                </div>

                <div class="options-row">
                    <label class="remember-me" for="<%= cbNhoToi.ClientID %>">
                        <asp:CheckBox ID="cbNhoToi" runat="server" />
                        <span>Ghi nhớ đăng nhập</span>
                    </label>
                    <a href="TrangChu.aspx" class="back-home">← Trang chủ</a>
                </div>

                <asp:Button ID="btnDangNhap" runat="server" Text="Đăng nhập" CssClass="btn-primary" OnClick="btnDangNhap_Click" />

                <div class="divider"></div>

                <div class="register-row">
                    <asp:HyperLink ID="hlDangKy" runat="server" NavigateUrl="DangKy.aspx" CssClass="register-link" Text="Chưa có tài khoản? Đăng ký ngay"></asp:HyperLink>
                </div>
            </div>
        </div>
    </form>

    <script>
        function togglePassword() {
            var pwd = document.getElementById('<%= txtMatKhau.ClientID %>');
            if (!pwd) return;
            pwd.type = (pwd.type === 'password') ? 'text' : 'password';
        }
    </script>
</body>
</html>
