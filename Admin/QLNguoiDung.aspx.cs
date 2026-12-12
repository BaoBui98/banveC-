using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

namespace BanVeTauTrucTuyen.Admin
{
    public partial class QLNguoiDung : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["TK"] == null) Response.Redirect("DangNhap.aspx");
                LoadUsers();
            }
        }
        string connectionString = ConfigurationManager.ConnectionStrings["BanVeOnLineConnectionString"].ConnectionString;
        private void LoadUsers()
        {
           
            string query = "SELECT * FROM tblNguoiDung where VaiTro <> 'Admin'";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvUsers.DataSource = dt;
                gvUsers.DataBind();
            }
        }

      
      
        protected void gvUsers_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            gvUsers.EditIndex = e.NewEditIndex;
            LoadUsers();
        }

        protected void gvUsers_RowUpdating(object sender, System.Web.UI.WebControls.GridViewUpdateEventArgs e)
        {
            string id = gvUsers.DataKeys[e.RowIndex].Value.ToString();

            // Lấy giá trị từ các control trong GridView
            string username = ((TextBox)gvUsers.Rows[e.RowIndex].Cells[1].Controls[0]).Text;
            string fullname = ((TextBox)gvUsers.Rows[e.RowIndex].Cells[2].Controls[0]).Text;
            string email = ((TextBox)gvUsers.Rows[e.RowIndex].Cells[3].Controls[0]).Text;
            string phone = ((TextBox)gvUsers.Rows[e.RowIndex].Cells[4].Controls[0]).Text;
            string role = ((TextBox)gvUsers.Rows[e.RowIndex].Cells[5].Controls[0]).Text;
            bool active = ((CheckBox)gvUsers.Rows[e.RowIndex].Cells[6].Controls[0]).Checked;

        
            string query = "UPDATE tblNguoiDung SET TenDangNhap=@TenDangNhap, HoTen=@HoTen, Email=@Email, " +
                          "SoDienThoai=@SoDienThoai, VaiTro=@VaiTro, HoatDong=@HoatDong WHERE MaNguoiDung=@MaNguoiDung";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNguoiDung", id);
                cmd.Parameters.AddWithValue("@TenDangNhap", username);
                cmd.Parameters.AddWithValue("@HoTen", fullname);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@SoDienThoai", phone);
                cmd.Parameters.AddWithValue("@VaiTro", role);
                cmd.Parameters.AddWithValue("@HoatDong", active);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            gvUsers.EditIndex = -1;
            LoadUsers();
        }

        protected void gvUsers_RowCancelingEdit(object sender, System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
        {
            gvUsers.EditIndex = -1;
            LoadUsers();
        }

        protected void gvUsers_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            string id = gvUsers.DataKeys[e.RowIndex].Value.ToString();

         
            string query = "DELETE FROM tblNguoiDung WHERE MaNguoiDung=@MaNguoiDung";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNguoiDung", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            LoadUsers();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
          
            string query = "SELECT * FROM tblNguoiDung WHERE HoTen LIKE @Keyword OR TenDangNhap LIKE @Keyword OR Email LIKE @Keyword";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvUsers.DataSource = dt;
                gvUsers.DataBind();
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {

        }
    }
}