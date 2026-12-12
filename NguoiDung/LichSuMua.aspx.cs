using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BanVeTauTrucTuyen.NguoiDung
{
    public partial class LichSuMua : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["BanVeOnLineConnectionString"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && Session["UserID"] != null)
            {
                string maNguoiDung = Session["UserID"].ToString();
                LoadLichSuMua(maNguoiDung);
            }
            else if (Session["UserID"] == null)
            {
                Response.Redirect("DangNhap.aspx?returnUrl=" + Server.UrlEncode(Request.Url.ToString()));
            }
        }

        private void LoadLichSuMua(string maNguoiDung)
        {
            string query = @"SELECT dv.MaDatVe, dv.NgayDat, dv.TongTien, dv.TrangThai, 
                    t.TenTau, lt.GioKhoiHanh, td.TenTuyen
                    FROM tblDatVe dv
                    JOIN tblLichTrinh lt ON dv.MaLichTrinh = lt.MaLichTrinh
                    JOIN tblTau t ON lt.MaTau = t.MaTau
                    JOIN tblTuyenDuong td ON t.MaTuyen = td.MaTuyen
                    WHERE dv.MaNguoiDung = @MaNguoiDung
                    ORDER BY dv.NgayDat DESC";

            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNguoiDung", maNguoiDung);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            gvLichSu.DataSource = dt;
            gvLichSu.DataBind();
        }

        protected void gvLichSu_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "XemChiTiet")
            {
                string maDatVe = e.CommandArgument.ToString();
                LoadChiTietDatVe(maDatVe);
                pnlChiTiet.Visible = true;
            }
        }

        private void LoadChiTietDatVe(string maDatVe)
        {
            string query = @"SELECT ctdv.TenHanhKhach, ctdv.CMND, lv.TenLoai, gn.SoGhe, gn.Toa, ctdv.GiaVe
                    FROM tblChiTietDatVe ctdv
                    JOIN tblGheNgoi gn ON ctdv.MaGhe = gn.MaGhe
                    JOIN tblLoaiVe lv ON ctdv.MaLoaiVe = lv.MaLoaiVe
                    WHERE ctdv.MaDatVe = @MaDatVe";

            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaDatVe", maDatVe);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            gvChiTiet.DataSource = dt;
            gvChiTiet.DataBind();
        }

        protected void LoginStatus1_LoggingOut(object sender, LoginCancelEventArgs e)
        {
            System.Web.Security.FormsAuthentication.SignOut();
            Response.Redirect("DangNhap.aspx");
        }

        protected void LoginStatus1_LoggingOut1(object sender, LoginCancelEventArgs e)
        {
            System.Web.Security.FormsAuthentication.SignOut();
            Response.Redirect("DangNhap.aspx");
        }
    }
}