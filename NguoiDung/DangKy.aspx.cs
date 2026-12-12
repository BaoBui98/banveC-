using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BanVeTauTrucTuyen.NguoiDung
{
    public partial class DangKy : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (User.Identity.IsAuthenticated)
            {
                Response.Redirect("Default.aspx");
            }
        }
        protected void btnDangKy_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string hoTen = txtHoTen.Text.Trim();
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text;
            string email = txtEmail.Text.Trim();
            string soDienThoai = txtSoDienThoai.Text.Trim();

          
            if (KiemTraTonTai("TenDangNhap", tenDangNhap))
            {
                lblTenDangNhapError.Text = "Tên đăng nhập đã được sử dụng";
                return;
            }

            
            if (KiemTraTonTai("Email", email))
            {
                lblEmailError.Text = "Email đã được sử dụng";
                return;
            }

            
            string connectionString = ConfigurationManager.ConnectionStrings["BanVeOnLineConnectionString"].ConnectionString; ;

            
            string query = @"INSERT INTO tblNguoiDung (TenDangNhap, MatKhau, HoTen, Email, SoDienThoai, VaiTro, HoatDong)
                            VALUES (@TenDangNhap, @MatKhau, @HoTen, @Email, @SoDienThoai, 'KhachHang', 1)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
                cmd.Parameters.AddWithValue("@MatKhau", matKhau); 
                cmd.Parameters.AddWithValue("@HoTen", hoTen);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@SoDienThoai", soDienThoai);

                try
                {
                    conn.Open();
                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        lblThongBao.Text = "Đăng ký thành công! Bạn có thể đăng nhập ngay bây giờ.";
                        ClearForm();
                    }
                    else
                    {
                        lblLoi.Text = "Đăng ký không thành công. Vui lòng thử lại.";
                    }
                }
                catch (Exception ex)
                {
                    lblLoi.Text = "Lỗi đăng ký: " + ex.Message;
                }
            }
        }

        private bool KiemTraTonTai(string field, string value)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["BanVeOnLineConnectionString"].ConnectionString;
            string query = $"SELECT COUNT(*) FROM tblNguoiDung WHERE {field} = @Value";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Value", value);
                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        private void ClearForm()
        {
            txtHoTen.Text = "";
            txtTenDangNhap.Text = "";
            txtMatKhau.Text = "";
            txtNhapLaiMatKhau.Text = "";
            txtEmail.Text = "";
            txtSoDienThoai.Text = "";
        }
    }
}