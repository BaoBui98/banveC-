using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;

namespace BanVeTauTrucTuyen.Admin
{
    public partial class QLMuaVeTau : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["BanVeOnLineConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["TK"] == null) Response.Redirect("DangNhap.aspx");
                // Set default date range (last 30 days)
                txtFromDate.Text = DateTime.Now.AddDays(-30).ToString("yyyy-MM-dd");
                txtToDate.Text = DateTime.Now.ToString("yyyy-MM-dd");

                LoadBookings();
            }
        }

        private void LoadBookings()
        {
            string fromDate = txtFromDate.Text;
            string toDate = txtToDate.Text;
            string status = ddlStatus.SelectedValue;

            string query = @"SELECT dv.*, nd.HoTen, nd.Email, nd.SoDienThoai 
                            FROM tblDatVe dv
                            JOIN tblNguoiDung nd ON dv.MaNguoiDung = nd.MaNguoiDung
                            WHERE CONVERT(date, dv.NgayDat) BETWEEN @FromDate AND @ToDate";

            if (!string.IsNullOrEmpty(status))
            {
                query += " AND dv.TrangThai = @Status";
            }

            query += " ORDER BY dv.NgayDat DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@FromDate", fromDate);
                cmd.Parameters.AddWithValue("@ToDate", toDate);

                if (!string.IsNullOrEmpty(status))
                {
                    cmd.Parameters.AddWithValue("@Status", status);
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvBookings.DataSource = dt;
                gvBookings.DataBind();
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            LoadBookings();
        }

        protected void gvBookings_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewDetails")
            {
                string maDatVe = e.CommandArgument.ToString();
                ShowBookingDetails(maDatVe);
            }
            else if (e.CommandName == "EditBooking")
            {
                string maDatVe = e.CommandArgument.ToString();
                litModalBookingId.Text = maDatVe;
                hfCurrentBookingId.Value = maDatVe;
                LoadBookingForEdit(maDatVe);

                // Show modal via JavaScript
                ScriptManager.RegisterStartupScript(this, GetType(), "showModal",
                    "var modal = new bootstrap.Modal(document.getElementById('editBookingModal')); modal.show();", true);
            }
        }

        private void ShowBookingDetails(string maDatVe)
        {
            // Load booking info
            string query = @"SELECT dv.*, nd.HoTen, nd.Email, nd.SoDienThoai, 
                            t.TenTau, lt.GioKhoiHanh, lt.GioDen
                            FROM tblDatVe dv
                            JOIN tblNguoiDung nd ON dv.MaNguoiDung = nd.MaNguoiDung
                            JOIN tblLichTrinh lt ON dv.MaLichTrinh = lt.MaLichTrinh
                            JOIN tblTau t ON lt.MaTau = t.MaTau
                            WHERE dv.MaDatVe = @MaDatVe";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaDatVe", maDatVe);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    litBookingId.Text = maDatVe;
                    litCustomerId.Text = reader["MaNguoiDung"].ToString();
                    litCustomerName.Text = reader["HoTen"].ToString();
                    litCustomerEmail.Text = reader["Email"].ToString();
                    litCustomerPhone.Text = reader["SoDienThoai"].ToString();

                    litScheduleId.Text = reader["MaLichTrinh"].ToString();
                    litTrainInfo.Text = reader["TenTau"].ToString();
                    litDepartureTime.Text = Convert.ToDateTime(reader["GioKhoiHanh"]).ToString("dd/MM/yyyy HH:mm");
                    litArrivalTime.Text = Convert.ToDateTime(reader["GioDen"]).ToString("dd/MM/yyyy HH:mm");

                    litBookingDate.Text = Convert.ToDateTime(reader["NgayDat"]).ToString("dd/MM/yyyy HH:mm");
                    litTotalAmount.Text = Convert.ToDecimal(reader["TongTien"]).ToString("N0") + " VNĐ";

                    spanBookingStatus.InnerText = GetStatusText(reader["TrangThai"].ToString());
                    spanBookingStatus.Attributes["class"] = $"status-badge status-{reader["TrangThai"]}";

                    spanPaymentStatus.InnerText = GetPaymentStatusText(reader["TrangThaiThanhToan"].ToString());
                    spanPaymentStatus.Attributes["class"] = $"payment-status payment-{reader["TrangThaiThanhToan"]}";
                }
                reader.Close();
            }

            // Load booking details
            query = @"SELECT ctdv.*, gn.SoGhe, gn.Toa, lv.TenLoai
                     FROM tblChiTietDatVe ctdv
                     JOIN tblGheNgoi gn ON ctdv.MaGhe = gn.MaGhe
                     JOIN tblLoaiVe lv ON ctdv.MaLoaiVe = lv.MaLoaiVe
                     WHERE ctdv.MaDatVe = @MaDatVe";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@MaDatVe", maDatVe);

                DataTable dt = new DataTable();
                da.Fill(dt);

                gvBookingDetails.DataSource = dt;
                gvBookingDetails.DataBind();
            }

            // Show details panel
            pnlBookingDetails.Visible = true;
            gvBookings.Visible = false;
        }

        private void LoadBookingForEdit(string maDatVe)
        {
            string query = "SELECT TrangThai, TrangThaiThanhToan FROM tblDatVe WHERE MaDatVe = @MaDatVe";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaDatVe", maDatVe);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    ddlBookingStatus.SelectedValue = reader["TrangThai"].ToString();
                    ddlPaymentStatus.SelectedValue = reader["TrangThaiThanhToan"].ToString();
                }
                reader.Close();
            }
        }

        protected void btnSaveBooking_Click(object sender, EventArgs e)
        {
            string maDatVe = hfCurrentBookingId.Value;
            string trangThai = ddlBookingStatus.SelectedValue;
            string trangThaiThanhToan = ddlPaymentStatus.SelectedValue;
            string notes = txtNotes.Text;

            string query = @"UPDATE tblDatVe 
                            SET TrangThai = @TrangThai, 
                                TrangThaiThanhToan = @TrangThaiThanhToan
                            WHERE MaDatVe = @MaDatVe";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                cmd.Parameters.AddWithValue("@TrangThaiThanhToan", trangThaiThanhToan);
                cmd.Parameters.AddWithValue("@MaDatVe", maDatVe);

                conn.Open();
                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    // Close modal via JavaScript
                    ScriptManager.RegisterStartupScript(this, GetType(), "hideModal",
                        "var modal = bootstrap.Modal.getInstance(document.getElementById('editBookingModal')); modal.hide();", true);

                    // Reload data
                    LoadBookings();

                    // Show success message
                    ScriptManager.RegisterStartupScript(this, GetType(), "showAlert",
                        "Swal.fire('Thành công', 'Cập nhật đặt vé thành công!', 'success');", true);
                }
            }
        }

        protected void btnBackToList_Click(object sender, EventArgs e)
        {
            pnlBookingDetails.Visible = false;
            gvBookings.Visible = true;
        }

        protected void btnPrintTicket_Click(object sender, EventArgs e)
        {
            string maDatVe = litBookingId.Text;
            // Code to print ticket would go here
            // This could generate a PDF or open a print dialog

            ScriptManager.RegisterStartupScript(this, GetType(), "printTicket",
                $"window.open('PrintTicket.aspx?MaDatVe={maDatVe}', '_blank');", true);
        }

        

        protected void gvBookings_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvBookings.PageIndex = e.NewPageIndex;
            LoadBookings();
        }

        protected void gvBookings_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Find the buttons and add confirmation for delete
                Button btnEdit = (Button)e.Row.FindControl("btnEdit");
                if (btnEdit != null)
                {
                    btnEdit.OnClientClick = $"showEditModal('{DataBinder.Eval(e.Row.DataItem, "MaDatVe")}'); return false;";
                }
            }
        }

        // Helper methods
        public string GetCustomerName(string maNguoiDung)
        {
            string query = "SELECT HoTen FROM tblNguoiDung WHERE MaNguoiDung = @MaNguoiDung";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNguoiDung", maNguoiDung);

                conn.Open();
                object result = cmd.ExecuteScalar();
                return result != null ? result.ToString() : "Không xác định";
            }
        }

        public string GetScheduleInfo(string maLichTrinh)
        {
            string query = @"SELECT t.TenTau, lt.GioKhoiHanh, lt.GioDen 
                            FROM tblLichTrinh lt
                            JOIN tblTau t ON lt.MaTau = t.MaTau
                            WHERE lt.MaLichTrinh = @MaLichTrinh";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaLichTrinh", maLichTrinh);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return $"{reader["TenTau"]} - {Convert.ToDateTime(reader["GioKhoiHanh"]):dd/MM HH:mm}";
                }
                return "Không xác định";
            }
        }

        public string GetStatusText(string status)
        {
            switch (status)
            {
                case "DaDat": return "Đã đặt";
                case "ChoXacNhan": return "Chờ xác nhận";
                case "DaHuy": return "Đã hủy";
                default: return status;
            }
        }

        public string GetPaymentStatusText(string status)
        {
            switch (status)
            {
                case "DaThanhToan": return "Đã thanh toán";
                case "ChuaThanhToan": return "Chưa thanh toán";
                case "HoanTien": return "Hoàn tiền";
                default: return status;
            }
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            // Required for Export to Excel
        }
    }
}