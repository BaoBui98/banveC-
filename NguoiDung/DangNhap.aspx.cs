using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BanVeTauTrucTuyen.NguoiDung
{
    public partial class DangNhap : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (User.Identity.IsAuthenticated && Session["UserID"] != null)
            {
                Response.Redirect("TrangChu.aspx");
            }

            if (!IsPostBack && Request.QueryString["ReturnUrl"] != null)
            {
                lblThongBao.Text = "Vui lòng đăng nhập để tiếp tục";
            }
        }
        protected void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text;
            string conStr = ConfigurationManager.ConnectionStrings["BanVeOnLineConnectionString"].ConnectionString;
           
            string query = "SELECT MaNguoiDung, HoTen, VaiTro FROM tblNguoiDung WHERE TenDangNhap = @TenDangNhap AND MatKhau = @MatKhau AND HoatDong = 1";

            using (SqlConnection conn = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
                cmd.Parameters.AddWithValue("@MatKhau", matKhau); 

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                
                        Session["UserID"] = reader["MaNguoiDung"].ToString();
                        Session["HoTen"] = reader["HoTen"].ToString();
                        Session["VaiTro"] = reader["VaiTro"].ToString();

                        
                        FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(
                            1,
                            tenDangNhap,
                            DateTime.Now,
                            DateTime.Now.AddMinutes(cbNhoToi.Checked ? 1440 : 30), 
                            cbNhoToi.Checked,
                            reader["VaiTro"].ToString());

                        string encryptedTicket = FormsAuthentication.Encrypt(ticket);
                        HttpCookie authCookie = new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket);
                        Response.Cookies.Add(authCookie);

                    
                        string returnUrl = Request.QueryString["ReturnUrl"];
                        if (!string.IsNullOrEmpty(returnUrl))
                        {
                            Response.Redirect(returnUrl);
                        }
                        else
                        {
                            Response.Redirect("ThongTinCaNhan.aspx");
                        }
                    }
                    else
                    {
                        lblThongBao.Text = "Tên đăng nhập hoặc mật khẩu không đúng";
                    }
                }
                catch (Exception ex)
                {
                    lblThongBao.Text = "Lỗi đăng nhập: " + ex.Message;
                }
            }
        }
    }
}