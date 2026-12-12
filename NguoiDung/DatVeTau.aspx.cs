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
    public partial class DatVeTau : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["BanVeOnLineConnectionString"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["maTau"] != null)
                {
                    string maTau = Request.QueryString["maTau"];
                    LoadThongTinTau(maTau);
                    LoadLoaiVe(maTau);
                }
                else if (Request.QueryString["maLichTrinh"] != null)
                {
                    string maLichTrinh = Request.QueryString["maLichTrinh"];
                    LoadThongTinLichTrinh(maLichTrinh);
                }
            }
        }
        private void LoadThongTinTau(string maTau)
        {
            string query = @"SELECT t.*, td.TenTuyen, gaDi.TenNhaGa AS TenGaDi, gaDen.TenNhaGa AS TenGaDen
                    FROM tblTau t
                    JOIN tblTuyenDuong td ON t.MaTuyen = td.MaTuyen
                    JOIN tblNhaGa gaDi ON td.GaDi = gaDi.MaNhaGa
                    JOIN tblNhaGa gaDen ON td.GaDen = gaDen.MaNhaGa
                    WHERE t.MaTau = @MaTau";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaTau", maTau);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        lblTenTau.Text = reader["TenTau"].ToString();
                        lblSoHieu.Text = reader["SoHieuTau"].ToString();
                        lblTuyenDuong.Text = $"{reader["TenGaDi"]} - {reader["TenGaDen"]}";
                        ViewState["MaTau"] = maTau;
                    }
                }

                // Tải lịch trình hoạt động gần nhất của tàu
                string queryLT = @"SELECT TOP 1 MaLichTrinh, GioKhoiHanh, GioDen
                                   FROM tblLichTrinh
                                   WHERE MaTau = @MaTau AND HoatDong = 1
                                   ORDER BY GioKhoiHanh DESC";
                SqlCommand cmdLT = new SqlCommand(queryLT, conn);
                cmdLT.Parameters.AddWithValue("@MaTau", maTau);
                using (SqlDataReader readerLT = cmdLT.ExecuteReader())
                {
                    if (readerLT.Read())
                    {
                        lblGioKhoiHanh.Text = Convert.ToDateTime(readerLT["GioKhoiHanh"]).ToString("dd/MM/yyyy HH:mm");
                        lblGioDen.Text = Convert.ToDateTime(readerLT["GioDen"]).ToString("dd/MM/yyyy HH:mm");
                        ViewState["MaLichTrinh"] = readerLT["MaLichTrinh"].ToString();
                    }
                }
            }
        }

        private void LoadThongTinLichTrinh(string maLichTrinh)
        {
            string query = @"SELECT lt.*, t.TenTau, t.SoHieuTau, td.TenTuyen, 
                    gaDi.TenNhaGa AS TenGaDi, gaDen.TenNhaGa AS TenGaDen
                    FROM tblLichTrinh lt
                    JOIN tblTau t ON lt.MaTau = t.MaTau
                    JOIN tblTuyenDuong td ON t.MaTuyen = td.MaTuyen
                    JOIN tblNhaGa gaDi ON td.GaDi = gaDi.MaNhaGa
                    JOIN tblNhaGa gaDen ON td.GaDen = gaDen.MaNhaGa
                    WHERE lt.MaLichTrinh = @MaLichTrinh";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaLichTrinh", maLichTrinh);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    lblTenTau.Text = reader["TenTau"].ToString();
                    lblSoHieu.Text = reader["SoHieuTau"].ToString();
                    lblTuyenDuong.Text = $"{reader["TenGaDi"]} - {reader["TenGaDen"]}";
                    lblGioKhoiHanh.Text = Convert.ToDateTime(reader["GioKhoiHanh"]).ToString("dd/MM/yyyy HH:mm");
                    lblGioDen.Text = Convert.ToDateTime(reader["GioDen"]).ToString("dd/MM/yyyy HH:mm");
                    ViewState["MaTau"] = reader["MaTau"].ToString();
                    ViewState["MaLichTrinh"] = maLichTrinh;
                    LoadLoaiVe(reader["MaTau"].ToString());
                }
            }
        }

        private void LoadLoaiVe(string maTau)
        {
            string query = @"SELECT DISTINCT lv.MaLoaiVe, lv.TenLoai, lv.GiaVe
                    FROM tblGheNgoi gn
                    JOIN tblLoaiVe lv ON gn.MaLoaiVe = lv.MaLoaiVe
                    WHERE gn.MaTau = @MaTau AND gn.ConTrong = 1";
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaTau", maTau);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            ddlLoaiVe.DataSource = dt;
            ddlLoaiVe.DataTextField = "TenLoai";
            ddlLoaiVe.DataValueField = "MaLoaiVe";
            ddlLoaiVe.DataBind();

            if (dt.Rows.Count > 0)
            {
                ddlLoaiVe_SelectedIndexChanged(null, null);
            }
        }

        protected void ddlLoaiVe_SelectedIndexChanged(object sender, EventArgs e)
        {
            string maLoaiVe = ddlLoaiVe.SelectedValue;
            string maTau = ViewState["MaTau"].ToString();

            string query = "SELECT GiaVe FROM tblLoaiVe WHERE MaLoaiVe = @MaLoaiVe";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaLoaiVe", maLoaiVe);
                conn.Open();
                object giaVe = cmd.ExecuteScalar();
                decimal giaVeDecimal = Convert.ToDecimal(giaVe);
                ViewState["GiaVe"] = giaVeDecimal;
                lblGiaVe.Text = giaVeDecimal.ToString("N0") + " VNĐ";
            }

            LoadGheNgoi(maTau, maLoaiVe);
        }

        private void LoadGheNgoi(string maTau, string maLoaiVe)
        {
            string query = @"SELECT MaGhe, SoGhe, Toa 
                    FROM tblGheNgoi 
                    WHERE MaTau = @MaTau AND MaLoaiVe = @MaLoaiVe AND ConTrong = 1
                    ORDER BY Toa, SoGhe";
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaTau", maTau);
                cmd.Parameters.AddWithValue("@MaLoaiVe", maLoaiVe);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            rblGheNgoi.Items.Clear();
            foreach (DataRow row in dt.Rows)
            {
                string text = $"Toa {row["Toa"]} - Ghế {row["SoGhe"]}";
                string value = row["MaGhe"].ToString();
                rblGheNgoi.Items.Add(new ListItem(text, value));
            }
        }

        protected void btnDatVe_Click(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("DangNhap.aspx?ReturnUrl=" + Server.UrlEncode(Request.Url.ToString()));
                return;
            }

            if (string.IsNullOrEmpty(rblGheNgoi.SelectedValue))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Vui lòng chọn chỗ ngồi');", true);
                return;
            }

            string maNguoiDung = Session["UserID"].ToString();
            string maLichTrinh = ViewState["MaLichTrinh"]?.ToString();
            if (string.IsNullOrEmpty(maLichTrinh))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Chuyến tàu này chưa có lịch trình. Vui lòng thêm lịch trình trong trang Admin trước khi đặt vé!');", true);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenHanhKhach.Text) || string.IsNullOrWhiteSpace(txtCMND.Text))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Vui lòng nhập đầy đủ họ tên hành khách và CMND/CCCD');", true);
                return;
            }

            string maGhe = rblGheNgoi.SelectedValue;
            string maLoaiVe = ddlLoaiVe.SelectedValue;
            decimal giaVe = ViewState["GiaVe"] != null
                ? Convert.ToDecimal(ViewState["GiaVe"])
                : decimal.Parse(lblGiaVe.Text.Replace(" VNĐ", "").Replace(",", "").Replace(".", ""));
            string tenHanhKhach = txtTenHanhKhach.Text.Trim();
            string cmnd = txtCMND.Text.Trim();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    string insertDatVe = @"INSERT INTO tblDatVe (MaNguoiDung, MaLichTrinh, TongTien, TrangThai, TrangThaiThanhToan)
                                  VALUES (@MaNguoiDung, @MaLichTrinh, @TongTien, 'DaDat', 'ChuaThanhToan');";

                    SqlCommand cmdDatVe = new SqlCommand(insertDatVe, conn, transaction);
                    cmdDatVe.Parameters.AddWithValue("@MaNguoiDung", maNguoiDung);
                    cmdDatVe.Parameters.AddWithValue("@MaLichTrinh", maLichTrinh);
                    cmdDatVe.Parameters.AddWithValue("@TongTien", giaVe);
                    cmdDatVe.ExecuteNonQuery();

                    string getMaDatVe = @"SELECT TOP 1 MaDatVe FROM tblDatVe
                                          WHERE MaNguoiDung = @MaNguoiDung AND MaLichTrinh = @MaLichTrinh
                                          ORDER BY MaDatVe DESC";
                    SqlCommand cmdGetId = new SqlCommand(getMaDatVe, conn, transaction);
                    cmdGetId.Parameters.AddWithValue("@MaNguoiDung", maNguoiDung);
                    cmdGetId.Parameters.AddWithValue("@MaLichTrinh", maLichTrinh);
                    string maDatVe = cmdGetId.ExecuteScalar().ToString();

                    string insertChiTiet = @"INSERT INTO tblChiTietDatVe (MaDatVe, MaGhe, MaLoaiVe, GiaVe, TenHanhKhach, CMND)
                                    VALUES (@MaDatVe, @MaGhe, @MaLoaiVe, @GiaVe, @TenHanhKhach, @CMND)";

                    SqlCommand cmdChiTiet = new SqlCommand(insertChiTiet, conn, transaction);
                    cmdChiTiet.Parameters.AddWithValue("@MaDatVe", maDatVe);
                    cmdChiTiet.Parameters.AddWithValue("@MaGhe", maGhe);
                    cmdChiTiet.Parameters.AddWithValue("@MaLoaiVe", maLoaiVe);
                    cmdChiTiet.Parameters.AddWithValue("@GiaVe", giaVe);
                    cmdChiTiet.Parameters.AddWithValue("@TenHanhKhach", tenHanhKhach);
                    cmdChiTiet.Parameters.AddWithValue("@CMND", cmnd);
                    cmdChiTiet.ExecuteNonQuery();

                    string updateGhe = "UPDATE tblGheNgoi SET ConTrong = 0 WHERE MaGhe = @MaGhe";
                    SqlCommand cmdUpdateGhe = new SqlCommand(updateGhe, conn, transaction);
                    cmdUpdateGhe.Parameters.AddWithValue("@MaGhe", maGhe);
                    cmdUpdateGhe.ExecuteNonQuery();

                    transaction.Commit();

                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Đặt vé thành công!'); window.location='LichSuMua.aspx';", true);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    string safeMsg = HttpUtility.JavaScriptStringEncode(ex.Message);
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('Lỗi khi đặt vé: {safeMsg}');", true);
                }
            }
        }

        protected void btnThanhToan_Click(object sender, EventArgs e)
        {
            Response.Redirect("ThanhToan.aspx");
        }

        protected void LoginStatus1_LoggingOut(object sender, LoginCancelEventArgs e)
        {
            System.Web.Security.FormsAuthentication.SignOut();
            Response.Redirect("DangNhap.aspx");
        }
    }
}