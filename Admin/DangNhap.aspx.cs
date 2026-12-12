using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BanVeTauTrucTuyen.Admin
{
    public partial class DangNhap : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["BanVeOnLineConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Kiểm tra nếu đã đăng nhập thì chuyển hướng
                if (User.Identity.IsAuthenticated && Session["TK"] != null)
                {
                    Response.Redirect("QLNguoiDung.aspx");
                }

                // Kiểm tra cookie ghi nhớ đăng nhập
                HttpCookie authCookie = Request.Cookies[FormsAuthentication.FormsCookieName];
                if (authCookie != null)
                {
                    FormsAuthenticationTicket ticket = FormsAuthentication.Decrypt(authCookie.Value);
                    if (!ticket.Expired)
                    {
                        string username = ticket.Name;
                        txtUsername.Text = username;
                        cbRemember.Checked = true;
                    }
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["BanVeOnLineConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT COUNT(*) FROM tblNguoiDung WHERE TenDangNhap = @TenDangNhap AND MatKhau = @MatKhau";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TenDangNhap", username);
                cmd.Parameters.AddWithValue("@MatKhau", password);

                conn.Open();
                int count = (int)cmd.ExecuteScalar();

                if (count == 1)
                {
                    
                    FormsAuthentication.SetAuthCookie(username, cbRemember.Checked);

                    Session["TK"] = "1";
                    Response.Redirect("QLNguoiDung.aspx");
                }
                else
                {
                    lblMessage.Text = "Tên đăng nhập hoặc mật khẩu không đúng.";
                    lblMessage.Visible = true;
                }
            }
        }
        

       
    }
}