using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net.NetworkInformation;
using System.Configuration;

namespace BanVeTauTrucTuyen.NguoiDung
{
    public partial class TrangChu : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["BanVeOnLineConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDanhSachTauNoiBat();
                LoadLichTrinhTau();
                LoadDanhSachNhaGa();
            }
        }

        private void LoadDanhSachTauNoiBat()
        {
            string query = @"SELECT TOP 6 t.*, td.TenTuyen, gd.TenNhaGa AS GaDi, gc.TenNhaGa AS GaDen 
                           FROM tblTau t
                           JOIN tblTuyenDuong td ON t.MaTuyen = td.MaTuyen
                           JOIN tblNhaGa gd ON td.GaDi = gd.MaNhaGa
                           JOIN tblNhaGa gc ON td.GaDen = gc.MaNhaGa
                           WHERE t.HoatDong = 1
                           ORDER BY NEWID()";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                rptTau.DataSource = dt;
                rptTau.DataBind();
            }
        }

        private void LoadLichTrinhTau()
        {
            string query = @"SELECT TOP 10 t.TenTau, lt.GioKhoiHanh, lt.GioDen, td.TenTuyen, 
                            gd.TenNhaGa AS GaDi, gc.TenNhaGa AS GaDen
                            FROM tblLichTrinh lt
                            JOIN tblTau t ON lt.MaTau = t.MaTau
                            JOIN tblTuyenDuong td ON t.MaTuyen = td.MaTuyen
                            JOIN tblNhaGa gd ON td.GaDi = gd.MaNhaGa
                            JOIN tblNhaGa gc ON td.GaDen = gc.MaNhaGa
                            WHERE lt.HoatDong = 1 AND lt.GioKhoiHanh > GETDATE()
                            ORDER BY lt.GioKhoiHanh";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvLichTrinh.DataSource = dt;
                gvLichTrinh.DataBind();
            }
        }
        protected string GetTenTuyen(string maTuyen)
        {
            string tenTuyen = "";
            string query = "SELECT TenTuyen FROM tblTuyenDuong WHERE MaTuyen = @maTuyen";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@maTuyen", maTuyen);
                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result != null)
                    tenTuyen = result.ToString();
            }

            return tenTuyen;
        }

        private void LoadDanhSachNhaGa()
        {
            string query = "SELECT MaNhaGa, TenNhaGa, DiaChi FROM tblNhaGa WHERE HoatDong = 1";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvNhaGa.DataSource = dt;
                gvNhaGa.DataBind();
            }
        }

        protected string FormatTime(object gio)
        {
            if (gio != DBNull.Value)
            {
                return Convert.ToDateTime(gio).ToString("HH:mm dd/MM/yyyy");
            }
            return "";
        }

        protected void gvNhaGa_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void LoginStatus1_LoggingOut(object sender, LoginCancelEventArgs e)
        {
            System.Web.Security.FormsAuthentication.SignOut();
            Response.Redirect("DangNhap.aspx");
        }
    }
}