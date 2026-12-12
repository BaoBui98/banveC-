using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;


namespace BanVeTauTrucTuyen.Admin
{
    public partial class QLBanVeTau : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["BanVeOnLineConnectionString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["TK"]==null) Response.Redirect("DangNhap.aspx");

                LoadStations();
                LoadRoutes();
                LoadTrains();
                LoadSchedules();
                LoadTicketTypes();
                LoadSeats();
            }
        }

        #region Utility Methods
        private void ShowMessage(string message, bool isSuccess = true)
        {
            string script = $"alert('{message}');";
            if (isSuccess)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "SuccessMessage", script, true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "ErrorMessage", script, true);
            }
        }

        private DataTable GetDataTable(string query, SqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        private int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
     
        private void LoadStations()
        {
            try
            {
                string query = "SELECT * FROM tblNhaGa";
                gvStations.DataSource = GetDataTable(query);
                gvStations.DataBind();
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi khi tải dữ liệu nhà ga: " + ex.Message, false);
            }
        }

        protected void btnAddStation_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "INSERT INTO tblNhaGa (TenNhaGa, DiaChi, MoTa, HoatDong) " +
                               "VALUES (@TenNhaGa, @DiaChi, @MoTa, @HoatDong)";

                SqlParameter[] parameters = {
                    new SqlParameter("@TenNhaGa", "Nhà ga mới"),
                    new SqlParameter("@DiaChi", "Địa chỉ mới"),
                    new SqlParameter("@MoTa", "Mô tả nhà ga"),
                    new SqlParameter("@HoatDong", true)
                };

                int result = ExecuteNonQuery(query, parameters);
                if (result > 0)
                {
                    ShowMessage("Thêm nhà ga thành công!");
                    LoadStations();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi khi thêm nhà ga: " + ex.Message, false);
            }
        }

        protected void gvStations_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvStations.EditIndex = e.NewEditIndex;
            LoadStations();
        }

        protected void gvStations_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                string id = gvStations.DataKeys[e.RowIndex].Value.ToString();
                string name = ((TextBox)gvStations.Rows[e.RowIndex].Cells[1].Controls[0]).Text;
                string address = ((TextBox)gvStations.Rows[e.RowIndex].Cells[2].Controls[0]).Text;
                bool active = ((CheckBox)gvStations.Rows[e.RowIndex].Cells[3].Controls[0]).Checked;

                string query = "UPDATE tblNhaGa SET TenNhaGa=@TenNhaGa, DiaChi=@DiaChi, HoatDong=@HoatDong " +
                               "WHERE MaNhaGa=@MaNhaGa";

                SqlParameter[] parameters = {
                    new SqlParameter("@MaNhaGa", id),
                    new SqlParameter("@TenNhaGa", name),
                    new SqlParameter("@DiaChi", address),
                    new SqlParameter("@HoatDong", active)
                };

                int result = ExecuteNonQuery(query, parameters);
                if (result > 0)
                {
                    ShowMessage("Cập nhật nhà ga thành công!");
                }

                gvStations.EditIndex = -1;
                LoadStations();
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi khi cập nhật nhà ga: " + ex.Message, false);
            }
        }

        protected void gvStations_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvStations.EditIndex = -1;
            LoadStations();
        }

        protected void gvStations_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                string id = gvStations.DataKeys[e.RowIndex].Value.ToString();
                string query = "DELETE FROM tblNhaGa WHERE MaNhaGa=@MaNhaGa";
                SqlParameter parameter = new SqlParameter("@MaNhaGa", id);

                int result = ExecuteNonQuery(query, new[] { parameter });
                if (result > 0)
                {
                    ShowMessage("Xóa nhà ga thành công!");
                    LoadStations();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi khi xóa nhà ga: " + ex.Message, false);
            }
        }
        #endregion

        #region Tuyến đường
        private void LoadRoutes()
        {
            try
            {
                string query = @"SELECT td.*, ng1.TenNhaGa AS TenGaDi, ng2.TenNhaGa AS TenGaDen 
                                FROM tblTuyenDuong td
                                JOIN tblNhaGa ng1 ON td.GaDi = ng1.MaNhaGa
                                JOIN tblNhaGa ng2 ON td.GaDen = ng2.MaNhaGa";
                gvRoutes.DataSource = GetDataTable(query);
                gvRoutes.DataBind();
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi khi tải dữ liệu tuyến đường: " + ex.Message, false);
            }
        }

        protected void btnAddRoute_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "INSERT INTO tblTuyenDuong (TenTuyen, GaDi, GaDen, KhoangCach, MoTa) " +
                               "VALUES (@TenTuyen, @GaDi, @GaDen, @KhoangCach, @MoTa)";

                SqlParameter[] parameters = {
                    new SqlParameter("@TenTuyen", "Tuyến đường mới"),
                    new SqlParameter("@GaDi", "MaNG001"),
                    new SqlParameter("@GaDen", "MaNG002"),
                    new SqlParameter("@KhoangCach", 100.00m),
                    new SqlParameter("@MoTa", "Mô tả tuyến đường")
                };

                int result = ExecuteNonQuery(query, parameters);
                if (result > 0)
                {
                    ShowMessage("Thêm tuyến đường thành công!");
                    LoadRoutes();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi khi thêm tuyến đường: " + ex.Message, false);
            }
        }
        protected void gvRoutes_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvRoutes.EditIndex = e.NewEditIndex;
            LoadRoutes();
        }

        protected void gvRoutes_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvRoutes.EditIndex = -1;
            LoadRoutes();
        }

        protected void gvRoutes_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                string maTuyen = gvRoutes.DataKeys[e.RowIndex].Value.ToString();
                GridViewRow row = gvRoutes.Rows[e.RowIndex];

                // Lấy giá trị từ các control
                TextBox txtTenTuyen = (TextBox)row.FindControl("txtTenTuyen");
                DropDownList ddlGaDi = (DropDownList)row.FindControl("ddlGaDi");
                DropDownList ddlGaDen = (DropDownList)row.FindControl("ddlGaDen");
                TextBox txtKhoangCach = (TextBox)row.FindControl("txtKhoangCach");

                if (txtTenTuyen == null || ddlGaDi == null || ddlGaDen == null || txtKhoangCach == null)
                {
                    ShowMessage("Không tìm thấy control cần thiết!", false);
                    return;
                }

                string tenTuyen = txtTenTuyen.Text.Trim();
                string gaDi = ddlGaDi.SelectedValue;
                string gaDen = ddlGaDen.SelectedValue;
                string khoangCachText = txtKhoangCach.Text.Trim();

                // Kiểm tra dữ liệu hợp lệ
                if (string.IsNullOrEmpty(tenTuyen))
                {
                    ShowMessage("Vui lòng nhập tên tuyến", false);
                    return;
                }

                if (gaDi == gaDen)
                {
                    ShowMessage("Ga đi và ga đến không được trùng nhau", false);
                    return;
                }

                // Xử lý số thập phân
                khoangCachText = khoangCachText.Replace(",", ".");
                if (!decimal.TryParse(khoangCachText, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal khoangCach))
                {
                    ShowMessage("Khoảng cách không hợp lệ. Vui lòng nhập số hợp lệ.", false);
                    return;
                }

                // Thực hiện cập nhật
                string query = @"UPDATE tblTuyenDuong 
                        SET TenTuyen = @TenTuyen, 
                            KhoangCach = @KhoangCach, 
                            GaDi = @GaDi, 
                            GaDen = @GaDen 
                        WHERE MaTuyen = @MaTuyen";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TenTuyen", tenTuyen);
                        cmd.Parameters.AddWithValue("@KhoangCach", khoangCach);
                        cmd.Parameters.AddWithValue("@GaDi", gaDi);
                        cmd.Parameters.AddWithValue("@GaDen", gaDen);
                        cmd.Parameters.AddWithValue("@MaTuyen", maTuyen);

                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            ShowMessage("Cập nhật tuyến đường thành công!", true);
                            gvRoutes.EditIndex = -1;
                            LoadRoutes();
                        }
                        else
                        {
                            ShowMessage("Không có dòng nào được cập nhật.", false);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi khi cập nhật tuyến đường: " + ex.Message, false);
            }
        }
        protected void gvRoutes_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if ((e.Row.RowState & DataControlRowState.Edit) == DataControlRowState.Edit)
                {
                    // Lấy dữ liệu nhà ga từ database hoặc cache
                    DataTable dtNhaGa = GetDataTable("SELECT MaNhaGa, TenNhaGa FROM tblNhaGa WHERE HoatDong = 1");

                    DropDownList ddlGaDi = (DropDownList)e.Row.FindControl("ddlGaDi");
                    DropDownList ddlGaDen = (DropDownList)e.Row.FindControl("ddlGaDen");

                    if (ddlGaDi != null)
                    {
                        ddlGaDi.DataSource = dtNhaGa;
                        ddlGaDi.DataTextField = "TenNhaGa";
                        ddlGaDi.DataValueField = "MaNhaGa";
                        ddlGaDi.DataBind();

                        // Chọn giá trị hiện tại
                        string currentGaDi = DataBinder.Eval(e.Row.DataItem, "GaDi").ToString();
                        ListItem item = ddlGaDi.Items.FindByValue(currentGaDi);
                        if (item != null) item.Selected = true;
                    }

                    if (ddlGaDen != null)
                    {
                        ddlGaDen.DataSource = dtNhaGa;
                        ddlGaDen.DataTextField = "TenNhaGa";
                        ddlGaDen.DataValueField = "MaNhaGa";
                        ddlGaDen.DataBind();

                        // Chọn giá trị hiện tại
                        string currentGaDen = DataBinder.Eval(e.Row.DataItem, "GaDen").ToString();
                        ListItem item = ddlGaDen.Items.FindByValue(currentGaDen);
                        if (item != null) item.Selected = true;
                    }
                }
            }
        }
        private DataTable GetDataTable(string query)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.Fill(dt);
            }
            return dt;
        }

       

        protected void gvRoutes_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                string maTuyen = gvRoutes.DataKeys[e.RowIndex].Value.ToString();
                string query = "DELETE FROM tblTuyenDuong WHERE MaTuyen=@MaTuyen";

                SqlParameter parameter = new SqlParameter("@MaTuyen", maTuyen);
                int result = ExecuteNonQuery(query, new[] { parameter });

                if (result > 0)
                {
                    ShowMessage("Xóa tuyến đường thành công!");
                    LoadRoutes();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi khi xóa tuyến đường: " + ex.Message, false);
            }
        }

        #endregion

        #region Tàu
        private void LoadTrains()
        {
            string query = "SELECT * FROM tblTau";
            DataTable dt = GetDataTable(query);
            gvTrains.DataSource = dt;
            gvTrains.DataBind();
        }
        protected void gvTrains_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvTrains.EditIndex = e.NewEditIndex;
            LoadTrains();
        }

        protected void gvTrains_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                string maTau = gvTrains.DataKeys[e.RowIndex].Value.ToString();
                GridViewRow row = gvTrains.Rows[e.RowIndex];

                // Lấy giá trị từ các control
                TextBox txtTenTau = (TextBox)row.FindControl("txtTenTau");
                TextBox txtSoHieuTau = (TextBox)row.FindControl("txtSoHieuTau");
                DropDownList ddlMaTuyen = (DropDownList)row.FindControl("ddlMaTuyen");
                TextBox txtTongSoGhe = (TextBox)row.FindControl("txtTongSoGhe");
                CheckBox chkHoatDong = (CheckBox)row.FindControl("chkHoatDong");

                // Validate dữ liệu
                if (string.IsNullOrEmpty(txtTenTau.Text.Trim()))
                {
                    ShowMessage("Vui lòng nhập tên tàu", false);
                    return;
                }

                if (!int.TryParse(txtTongSoGhe.Text, out int tongSoGhe) || tongSoGhe <= 0)
                {
                    ShowMessage("Tổng số ghế phải là số nguyên dương", false);
                    return;
                }

                string query = @"UPDATE tblTau 
                        SET TenTau = @TenTau, 
                            SoHieuTau = @SoHieuTau, 
                            MaTuyen = @MaTuyen, 
                            TongSoGhe = @TongSoGhe, 
                            HoatDong = @HoatDong 
                        WHERE MaTau = @MaTau";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TenTau", txtTenTau.Text.Trim());
                        cmd.Parameters.AddWithValue("@SoHieuTau", txtSoHieuTau.Text.Trim());
                        cmd.Parameters.AddWithValue("@MaTuyen", ddlMaTuyen.SelectedValue);
                        cmd.Parameters.AddWithValue("@TongSoGhe", tongSoGhe);
                        cmd.Parameters.AddWithValue("@HoatDong", chkHoatDong.Checked);
                        cmd.Parameters.AddWithValue("@MaTau", maTau);

                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            ShowMessage("Cập nhật thông tin tàu thành công!", true);
                            gvTrains.EditIndex = -1;
                            LoadTrains();
                        }
                        else
                        {
                            ShowMessage("Không có dòng nào được cập nhật", false);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi khi cập nhật thông tin tàu: " + ex.Message, false);
            }
        }

        protected void gvTrains_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow &&
                (e.Row.RowState & DataControlRowState.Edit) == DataControlRowState.Edit)
            {
                DropDownList ddlMaTuyen = (DropDownList)e.Row.FindControl("ddlMaTuyen");
                if (ddlMaTuyen != null)
                {
                    // Lấy danh sách tuyến đường
                    DataTable dtTuyenDuong = GetDataTable("SELECT MaTuyen, TenTuyen FROM tblTuyenDuong");
                    ddlMaTuyen.DataSource = dtTuyenDuong;
                    ddlMaTuyen.DataTextField = "TenTuyen";
                    ddlMaTuyen.DataValueField = "MaTuyen";
                    ddlMaTuyen.DataBind();

                    // Chọn giá trị hiện tại
                    string currentMaTuyen = DataBinder.Eval(e.Row.DataItem, "MaTuyen").ToString();
                    ListItem item = ddlMaTuyen.Items.FindByValue(currentMaTuyen);
                    if (item != null) item.Selected = true;
                }
            }
        }

        protected void gvTrains_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvTrains.EditIndex = -1;
            LoadTrains();
        }

        protected void gvTrains_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                string maTau = gvTrains.DataKeys[e.RowIndex].Value.ToString();

                // Kiểm tra ràng buộc trước khi xóa
                if (IsTrainInUse(maTau))
                {
                    ShowMessage("Không thể xóa tàu này vì đang được sử dụng trong hệ thống!", false);
                    return;
                }

                string query = "DELETE FROM tblTau WHERE MaTau = @MaTau";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaTau", maTau);
                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            ShowMessage("Xóa tàu thành công!", true);
                            LoadTrains();
                        }
                        else
                        {
                            ShowMessage("Không tìm thấy tàu để xóa", false);
                        }
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                ShowMessage("Không thể xóa tàu này vì đang được sử dụng trong lịch trình hoặc ghế ngồi!", false);
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi khi xóa tàu: " + ex.Message, false);
            }
        }

        private bool IsTrainInUse(string maTau)
        {
            string query = "SELECT COUNT(*) FROM tblLichTrinh WHERE MaTau = @MaTau";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaTau", maTau);
                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
        protected void btnAddTrain_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "INSERT INTO tblTau (TenTau, SoHieuTau, MaTuyen, TongSoGhe, HinhAnh, MoTa, HoatDong) " +
                               "VALUES (@TenTau, @SoHieuTau, @MaTuyen, @TongSoGhe, @HinhAnh, @MoTa, @HoatDong)";

                SqlParameter[] parameters = {
                    new SqlParameter("@TenTau", "Tàu mới"),
                    new SqlParameter("@SoHieuTau", "TM001"),
                    new SqlParameter("@MaTuyen", "MaTD001"),
                    new SqlParameter("@TongSoGhe", 500),
                    new SqlParameter("@HinhAnh", ""),
                    new SqlParameter("@MoTa", "Mô tả tàu"),
                    new SqlParameter("@HoatDong", true)
                };

                int result = ExecuteNonQuery(query, parameters);
                if (result > 0)
                {
                    ShowMessage("Thêm tàu thành công!");
                    LoadTrains();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi khi thêm tàu: " + ex.Message, false);
            }
        }
        #endregion

        #region Lịch trình
        private void LoadSchedules()
        {
            string query = "SELECT * FROM tblLichTrinh";
            DataTable dt = GetDataTable(query);
            gvSchedules.DataSource = dt;
            gvSchedules.DataBind();
        }
        protected void gvSchedules_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvSchedules.EditIndex = e.NewEditIndex;
            LoadSchedules();
        }

        protected void gvSchedules_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                string maLichTrinh = gvSchedules.DataKeys[e.RowIndex].Value.ToString();
                GridViewRow row = gvSchedules.Rows[e.RowIndex];

                // Lấy giá trị từ các control
                DropDownList ddlMaTau = (DropDownList)row.FindControl("ddlMaTau");
                TextBox txtGioKhoiHanh = (TextBox)row.FindControl("txtGioKhoiHanh");
                TextBox txtGioDen = (TextBox)row.FindControl("txtGioDen");
                CheckBox chkHoatDong = (CheckBox)row.FindControl("chkHoatDong");

                // Validate dữ liệu
                if (!DateTime.TryParseExact(txtGioKhoiHanh.Text, "dd/MM/yyyy HH:mm",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime gioKhoiHanh))
                {
                    ShowMessage("Giờ khởi hành không hợp lệ (dd/MM/yyyy HH:mm)", false);
                    return;
                }

                if (!DateTime.TryParseExact(txtGioDen.Text, "dd/MM/yyyy HH:mm",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime gioDen))
                {
                    ShowMessage("Giờ đến không hợp lệ (dd/MM/yyyy HH:mm)", false);
                    return;
                }

                if (gioDen <= gioKhoiHanh)
                {
                    ShowMessage("Giờ đến phải sau giờ khởi hành", false);
                    return;
                }

                string query = @"UPDATE tblLichTrinh 
                        SET MaTau = @MaTau, 
                            GioKhoiHanh = @GioKhoiHanh, 
                            GioDen = @GioDen, 
                            HoatDong = @HoatDong 
                        WHERE MaLichTrinh = @MaLichTrinh";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaTau", ddlMaTau.SelectedValue);
                        cmd.Parameters.AddWithValue("@GioKhoiHanh", gioKhoiHanh);
                        cmd.Parameters.AddWithValue("@GioDen", gioDen);
                        cmd.Parameters.AddWithValue("@HoatDong", chkHoatDong.Checked);
                        cmd.Parameters.AddWithValue("@MaLichTrinh", maLichTrinh);

                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            ShowMessage("Cập nhật lịch trình thành công!", true);
                            gvSchedules.EditIndex = -1;
                            LoadSchedules();
                        }
                        else
                        {
                            ShowMessage("Không có dòng nào được cập nhật", false);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi khi cập nhật lịch trình: " + ex.Message, false);
            }
        }

        protected void gvSchedules_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow &&
                (e.Row.RowState & DataControlRowState.Edit) == DataControlRowState.Edit)
            {
                // Bind dữ liệu cho dropdown tàu
                DropDownList ddlMaTau = (DropDownList)e.Row.FindControl("ddlMaTau");
                if (ddlMaTau != null)
                {
                    DataTable dtTau = GetDataTable("SELECT MaTau, TenTau FROM tblTau WHERE HoatDong = 1");
                    ddlMaTau.DataSource = dtTau;
                    ddlMaTau.DataTextField = "TenTau";
                    ddlMaTau.DataValueField = "MaTau";
                    ddlMaTau.DataBind();

                    // Chọn giá trị hiện tại
                    string currentMaTau = DataBinder.Eval(e.Row.DataItem, "MaTau").ToString();
                    ListItem item = ddlMaTau.Items.FindByValue(currentMaTau);
                    if (item != null) item.Selected = true;
                }

                // Thêm datetime picker
                TextBox txtGioKhoiHanh = (TextBox)e.Row.FindControl("txtGioKhoiHanh");
                TextBox txtGioDen = (TextBox)e.Row.FindControl("txtGioDen");
                if (txtGioKhoiHanh != null && txtGioDen != null)
                {
                    string script = @"
                $(function() {
                    $('.datetimepicker').datetimepicker({
                        format: 'd/m/Y H:i',
                        lang: 'vi'
                    });
                });";
                    ScriptManager.RegisterStartupScript(this, GetType(), "datetimepicker", script, true);
                }
            }
        }

        protected void gvSchedules_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvSchedules.EditIndex = -1;
            LoadSchedules();
        }

        protected void gvSchedules_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                string maLichTrinh = gvSchedules.DataKeys[e.RowIndex].Value.ToString();

                string query = "DELETE FROM tblLichTrinh WHERE MaLichTrinh = @MaLichTrinh";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaLichTrinh", maLichTrinh);
                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            ShowMessage("Xóa lịch trình thành công!", true);
                            LoadSchedules();
                        }
                        else
                        {
                            ShowMessage("Không tìm thấy lịch trình để xóa", false);
                        }
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                ShowMessage("Không thể xóa lịch trình này vì đang được sử dụng trong hệ thống!", false);
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi khi xóa lịch trình: " + ex.Message, false);
            }
        }
        protected void btnAddSchedule_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "INSERT INTO tblLichTrinh (MaTau, GioKhoiHanh, GioDen, HoatDong) " +
                               "VALUES (@MaTau, @GioKhoiHanh, @GioDen, @HoatDong)";

                SqlParameter[] parameters = {
                    new SqlParameter("@MaTau", "MaT001"),
                    new SqlParameter("@GioKhoiHanh", DateTime.Now.AddDays(1)),
                    new SqlParameter("@GioDen", DateTime.Now.AddDays(1).AddHours(10)),
                    new SqlParameter("@HoatDong", true)
                };

                int result = ExecuteNonQuery(query, parameters);
                if (result > 0)
                {
                    ShowMessage("Thêm lịch trình thành công!");
                    LoadSchedules();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi khi thêm lịch trình: " + ex.Message, false);
            }
        }
        #endregion

        #region Loại vé
        private void LoadTicketTypes()
        {
            string query = "SELECT * FROM tblLoaiVe";
            DataTable dt = GetDataTable(query);
            gvTicketTypes.DataSource = dt;
            gvTicketTypes.DataBind();
        }
        protected void gvTicketTypes_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvTicketTypes.EditIndex = e.NewEditIndex;
            LoadTicketTypes();
        }

        protected void gvTicketTypes_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                string maLoaiVe = gvTicketTypes.DataKeys[e.RowIndex].Value.ToString();
                GridViewRow row = gvTicketTypes.Rows[e.RowIndex];

                // Lấy giá trị từ các control
                TextBox txtTenLoai = (TextBox)row.FindControl("txtTenLoai");
                TextBox txtGiaVe = (TextBox)row.FindControl("txtGiaVe");
                TextBox txtMoTa = (TextBox)row.FindControl("txtMoTa");

                // Validate dữ liệu
                if (string.IsNullOrEmpty(txtTenLoai.Text.Trim()))
                {
                    ShowMessage("Vui lòng nhập tên loại vé", false);
                    return;
                }

                if (!decimal.TryParse(txtGiaVe.Text.Replace(",", ""), NumberStyles.Currency,
                    CultureInfo.GetCultureInfo("vi-VN"), out decimal giaVe) || giaVe <= 0)
                {
                    ShowMessage("Giá vé không hợp lệ", false);
                    return;
                }

                string query = @"UPDATE tblLoaiVe 
                        SET TenLoai = @TenLoai, 
                            GiaVe = @GiaVe, 
                            MoTa = @MoTa 
                        WHERE MaLoaiVe = @MaLoaiVe";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TenLoai", txtTenLoai.Text.Trim());
                        cmd.Parameters.AddWithValue("@GiaVe", giaVe);
                        cmd.Parameters.AddWithValue("@MoTa", txtMoTa.Text.Trim());
                        cmd.Parameters.AddWithValue("@MaLoaiVe", maLoaiVe);

                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            ShowMessage("Cập nhật loại vé thành công!", true);
                            gvTicketTypes.EditIndex = -1;
                            LoadTicketTypes();
                        }
                        else
                        {
                            ShowMessage("Không có dòng nào được cập nhật", false);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi khi cập nhật loại vé: " + ex.Message, false);
            }
        }

        protected void gvTicketTypes_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvTicketTypes.EditIndex = -1;
            LoadTicketTypes();
        }

        protected void gvTicketTypes_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                string maLoaiVe = gvTicketTypes.DataKeys[e.RowIndex].Value.ToString();

                // Kiểm tra ràng buộc trước khi xóa
                if (IsTicketTypeInUse(maLoaiVe))
                {
                    ShowMessage("Không thể xóa loại vé này vì đang được sử dụng trong hệ thống!", false);
                    return;
                }

                string query = "DELETE FROM tblLoaiVe WHERE MaLoaiVe = @MaLoaiVe";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaLoaiVe", maLoaiVe);
                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            ShowMessage("Xóa loại vé thành công!", true);
                            LoadTicketTypes();
                        }
                        else
                        {
                            ShowMessage("Không tìm thấy loại vé để xóa", false);
                        }
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                ShowMessage("Không thể xóa loại vé này vì đang được sử dụng trong ghế ngồi hoặc đặt vé!", false);
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi khi xóa loại vé: " + ex.Message, false);
            }
        }

        private bool IsTicketTypeInUse(string maLoaiVe)
        {
            string query = "SELECT COUNT(*) FROM tblGheNgoi WHERE MaLoaiVe = @MaLoaiVe";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaLoaiVe", maLoaiVe);
                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
        protected void btnAddTicketType_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "INSERT INTO tblLoaiVe (TenLoai, GiaVe, MoTa) " +
                               "VALUES (@TenLoai, @GiaVe, @MoTa)";

                SqlParameter[] parameters = {
                    new SqlParameter("@TenLoai", "Loại vé mới"),
                    new SqlParameter("@GiaVe", 500000),
                    new SqlParameter("@MoTa", "Mô tả loại vé")
                };

                int result = ExecuteNonQuery(query, parameters);
                if (result > 0)
                {
                    ShowMessage("Thêm loại vé thành công!");
                    LoadTicketTypes();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi khi thêm loại vé: " + ex.Message, false);
            }
        }
        #endregion

        #region Ghế ngồi
        private void LoadSeats()
        {
            string query = @"SELECT g.*, t.TenTau, lv.TenLoai 
                    FROM tblGheNgoi g
                    JOIN tblTau t ON g.MaTau = t.MaTau
                    JOIN tblLoaiVe lv ON g.MaLoaiVe = lv.MaLoaiVe";
            DataTable dt = GetDataTable(query);
            gvSeats.DataSource = dt;
            gvSeats.DataBind();
        }
        protected void gvSeats_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvSeats.EditIndex = e.NewEditIndex;
            LoadSeats();
        }

        protected void gvSeats_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                string maGhe = gvSeats.DataKeys[e.RowIndex].Value.ToString();
                GridViewRow row = gvSeats.Rows[e.RowIndex];

                // Lấy giá trị từ các control
                DropDownList ddlMaTau = (DropDownList)row.FindControl("ddlMaTau");
                TextBox txtSoGhe = (TextBox)row.FindControl("txtSoGhe");
                TextBox txtToa = (TextBox)row.FindControl("txtToa");
                DropDownList ddlMaLoaiVe = (DropDownList)row.FindControl("ddlMaLoaiVe");
                CheckBox chkConTrong = (CheckBox)row.FindControl("chkConTrong");

                // Validate dữ liệu
                if (string.IsNullOrEmpty(txtSoGhe.Text.Trim()))
                {
                    ShowMessage("Vui lòng nhập số ghế", false);
                    return;
                }

                if (string.IsNullOrEmpty(txtToa.Text.Trim()))
                {
                    ShowMessage("Vui lòng nhập số toa", false);
                    return;
                }

                // Kiểm tra ghế đã tồn tại chưa
                if (IsSeatExist(ddlMaTau.SelectedValue, txtSoGhe.Text.Trim(), txtToa.Text.Trim(), maGhe))
                {
                    ShowMessage("Ghế này đã tồn tại trong toa", false);
                    return;
                }

                string query = @"UPDATE tblGheNgoi 
                        SET MaTau = @MaTau, 
                            SoGhe = @SoGhe, 
                            Toa = @Toa, 
                            MaLoaiVe = @MaLoaiVe, 
                            ConTrong = @ConTrong 
                        WHERE MaGhe = @MaGhe";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaTau", ddlMaTau.SelectedValue);
                        cmd.Parameters.AddWithValue("@SoGhe", txtSoGhe.Text.Trim());
                        cmd.Parameters.AddWithValue("@Toa", txtToa.Text.Trim());
                        cmd.Parameters.AddWithValue("@MaLoaiVe", ddlMaLoaiVe.SelectedValue);
                        cmd.Parameters.AddWithValue("@ConTrong", chkConTrong.Checked);
                        cmd.Parameters.AddWithValue("@MaGhe", maGhe);

                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            ShowMessage("Cập nhật ghế ngồi thành công!", true);
                            gvSeats.EditIndex = -1;
                            LoadSeats();
                        }
                        else
                        {
                            ShowMessage("Không có dòng nào được cập nhật", false);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi khi cập nhật ghế ngồi: " + ex.Message, false);
            }
        }

        protected void gvSeats_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if ((e.Row.RowState & DataControlRowState.Edit) == DataControlRowState.Edit)
                {
                    // Bind dữ liệu cho dropdown tàu
                    DropDownList ddlMaTau = (DropDownList)e.Row.FindControl("ddlMaTau");
                    if (ddlMaTau != null)
                    {
                        DataTable dtTau = GetDataTable("SELECT MaTau, TenTau FROM tblTau WHERE HoatDong = 1");
                        ddlMaTau.DataSource = dtTau;
                        ddlMaTau.DataTextField = "TenTau";
                        ddlMaTau.DataValueField = "MaTau";
                        ddlMaTau.DataBind();

                        // Chọn giá trị hiện tại
                        string currentMaTau = DataBinder.Eval(e.Row.DataItem, "MaTau").ToString();
                        ddlMaTau.Items.FindByValue(currentMaTau).Selected = true;
                    }

                    // Bind dữ liệu cho dropdown loại vé
                    DropDownList ddlMaLoaiVe = (DropDownList)e.Row.FindControl("ddlMaLoaiVe");
                    if (ddlMaLoaiVe != null)
                    {
                        DataTable dtLoaiVe = GetDataTable("SELECT MaLoaiVe, TenLoai FROM tblLoaiVe");
                        ddlMaLoaiVe.DataSource = dtLoaiVe;
                        ddlMaLoaiVe.DataTextField = "TenLoai";
                        ddlMaLoaiVe.DataValueField = "MaLoaiVe";
                        ddlMaLoaiVe.DataBind();

                        // Chọn giá trị hiện tại
                        string currentMaLoaiVe = DataBinder.Eval(e.Row.DataItem, "MaLoaiVe").ToString();
                        ddlMaLoaiVe.Items.FindByValue(currentMaLoaiVe).Selected = true;
                    }
                }
            }
        }

        protected void ddlMaTau_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddlMaTau = (DropDownList)sender;
            GridViewRow row = (GridViewRow)ddlMaTau.NamingContainer;
            DropDownList ddlMaLoaiVe = (DropDownList)row.FindControl("ddlMaLoaiVe");

            if (ddlMaLoaiVe != null)
            {
                // Có thể thêm logic filter loại vé theo tàu nếu cần
                DataTable dtLoaiVe = GetDataTable("SELECT MaLoaiVe, TenLoai FROM tblLoaiVe");
                ddlMaLoaiVe.DataSource = dtLoaiVe;
                ddlMaLoaiVe.DataTextField = "TenLoai";
                ddlMaLoaiVe.DataValueField = "MaLoaiVe";
                ddlMaLoaiVe.DataBind();
            }
        }

        protected void gvSeats_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvSeats.EditIndex = -1;
            LoadSeats();
        }

        protected void gvSeats_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                string maGhe = gvSeats.DataKeys[e.RowIndex].Value.ToString();

                // Kiểm tra ghế đã được đặt chưa
                if (IsSeatBooked(maGhe))
                {
                    ShowMessage("Không thể xóa ghế này vì đã có người đặt!", false);
                    return;
                }

                string query = "DELETE FROM tblGheNgoi WHERE MaGhe = @MaGhe";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaGhe", maGhe);
                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            ShowMessage("Xóa ghế thành công!", true);
                            LoadSeats();
                        }
                        else
                        {
                            ShowMessage("Không tìm thấy ghế để xóa", false);
                        }
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                ShowMessage("Không thể xóa ghế này vì đang được sử dụng trong hệ thống!", false);
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi khi xóa ghế: " + ex.Message, false);
            }
        }

        private bool IsSeatExist(string maTau, string soGhe, string toa, string maGhe)
        {
            string query = @"SELECT COUNT(*) FROM tblGheNgoi 
                    WHERE MaTau = @MaTau 
                    AND SoGhe = @SoGhe 
                    AND Toa = @Toa 
                    AND MaGhe != @MaGhe";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaTau", maTau);
                cmd.Parameters.AddWithValue("@SoGhe", soGhe);
                cmd.Parameters.AddWithValue("@Toa", toa);
                cmd.Parameters.AddWithValue("@MaGhe", maGhe);
                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        private bool IsSeatBooked(string maGhe)
        {
            string query = @"SELECT COUNT(*) FROM tblChiTietDatVe 
                    WHERE MaGhe = @MaGhe";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaGhe", maGhe);
                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
        protected void btnAddSeat_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "INSERT INTO tblGheNgoi (MaTau, SoGhe, Toa, MaLoaiVe, ConTrong) " +
                               "VALUES (@MaTau, @SoGhe, @Toa, @MaLoaiVe, @ConTrong)";

                SqlParameter[] parameters = {
                    new SqlParameter("@MaTau", "MaT001"),
                    new SqlParameter("@SoGhe", "A01"),
                    new SqlParameter("@Toa", "Toa1"),
                    new SqlParameter("@MaLoaiVe", "MaLV001"),
                    new SqlParameter("@ConTrong", true)
                };

                int result = ExecuteNonQuery(query, parameters);
                if (result > 0)
                {
                    ShowMessage("Thêm ghế ngồi thành công!");
                    LoadSeats();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi khi thêm ghế ngồi: " + ex.Message, false);
            }
        }
        #endregion

        protected void gvStations_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Xử lý khi chọn một hàng trong gridview nhà ga
        }
    }
}