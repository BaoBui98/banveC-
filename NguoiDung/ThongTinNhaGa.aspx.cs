using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

namespace BanVeTauTrucTuyen.NguoiDung
{
    public partial class ThongTinNhaGa : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["BanVeOnLineConnectionString"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && Request.QueryString["maNhaGa"] != null)
            {
                string maNhaGa = Request.QueryString["maNhaGa"];
                LoadThongTinNhaGa(maNhaGa);
                LoadLichTrinhNhaGa(maNhaGa);
            }
        }
        private void LoadThongTinNhaGa(string maNhaGa)
        {
            string query = "SELECT TenNhaGa, DiaChi, MoTa FROM tblNhaGa WHERE MaNhaGa = @MaNhaGa";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNhaGa", maNhaGa);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    lblTenNhaGa.Text = reader["TenNhaGa"].ToString();
                    lblDiaChi.Text = reader["DiaChi"].ToString();
                    lblMoTa.Text = reader["MoTa"].ToString();
                }
            }
        }

        private void LoadLichTrinhNhaGa(string maNhaGa)
        {
            string query = @"SELECT t.TenTau, lt.MaLichTrinh, lt.GioKhoiHanh, lt.GioDen, td.TenTuyen 
                    FROM tblLichTrinh lt
                    JOIN tblTau t ON lt.MaTau = t.MaTau
                    JOIN tblTuyenDuong td ON t.MaTuyen = td.MaTuyen
                    WHERE (td.GaDi = @MaNhaGa OR td.GaDen = @MaNhaGa)
                    AND lt.HoatDong = 1 AND lt.GioKhoiHanh > GETDATE()
                    ORDER BY lt.GioKhoiHanh";
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNhaGa", maNhaGa);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            gvLichTrinh.DataSource = dt;
            gvLichTrinh.DataBind();
        }

        protected void LoginStatus1_LoggingOut(object sender, LoginCancelEventArgs e)
        {
            System.Web.Security.FormsAuthentication.SignOut();
            Response.Redirect("DangNhap.aspx");
        }
    }
}