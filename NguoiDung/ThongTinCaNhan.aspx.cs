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
    public partial class ThongTinCaNhan : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
               
               
                if (Session["UserID"] == null)
                {
                    Response.Redirect("DangNhap.aspx");
                }
                else
                {
                    
                    LoadThongTinNguoiDung();
                }
            }
        }
        string connectionString = ConfigurationManager.ConnectionStrings["BanVeOnLineConnectionString"].ConnectionString;
        private void LoadThongTinNguoiDung()
        {
            

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT HoTen, Email, SoDienThoai, VaiTro FROM tblNguoiDung WHERE MaNguoiDung = @MaNguoiDung";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNguoiDung", Session["UserID"]);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    lblHoTen.Text = reader["HoTen"].ToString();
                    lblEmail.Text = reader["Email"].ToString();
                    lblSoDienThoai.Text = reader["SoDienThoai"].ToString();
                    lblVaiTro.Text = reader["VaiTro"].ToString();
                }
                conn.Close();
            }
        }

        protected void LoginStatus1_LoggingOut(object sender, LoginCancelEventArgs e)
        {
            System.Web.Security.FormsAuthentication.SignOut();
            Response.Redirect("DangNhap.aspx");
        }
    }
}