<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="QLBanVeTau.aspx.cs" Inherits="BanVeTauTrucTuyen.Admin.QLBanVeTau" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
      <title>Hệ thống bán vé tàu hỏa</title>
    <link rel="stylesheet" type="text/css" href="DieuChinh.css" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/jquery-datetimepicker/2.5.20/jquery.datetimepicker.min.css" />
</head>
<body>
    <form id="form1" runat="server">
   
           <div class="header text-center">
    <h1>QUẢN LÝ MUA VÉ TÀU HỎA</h1>
</div>

<div class="menu text-center">
    <a href="https://localhost:44305/NguoiDung/TrangChu.aspx"><i class="bi bi-house-door"></i> Trang chủ</a>
    <a href="QLNguoiDung.aspx"><i class="bi bi-people"></i> Quản lý người dùng</a>
    <a href="QLBanVeTau.aspx"><i class="bi bi-train-front"></i> Quản lý bán vé tàu</a>
    <a href="QLMuaVeTau.aspx" class="active"><i class="bi bi-ticket-perforated"></i> Quản lý mua vé</a>
</div>
         <div class="col-md-10 main-content">
            <h2>Quản lý bán vé tàu</h2>
    
    <div class="tab-content" id="myTabContent">
        <!-- Tab Nhà ga -->
        <div class="tab-pane fade show active" id="nhaga" role="tabpanel">
            <div class="mt-3">
                <asp:Button ID="btnAddStation" runat="server" Text="Thêm nhà ga" CssClass="btn btn-primary" OnClick="btnAddStation_Click" />
            </div>
            <asp:GridView ID="gvStations" runat="server" CssClass="table table-striped mt-3" AutoGenerateColumns="False" DataKeyNames="MaNhaGa" OnSelectedIndexChanged="gvStations_SelectedIndexChanged" OnRowEditing="gvStations_RowEditing"
    OnRowUpdating="gvStations_RowUpdating"
    OnRowCancelingEdit="gvStations_RowCancelingEdit"
    OnRowDeleting="gvStations_RowDeleting">
                <Columns>
                    <asp:BoundField DataField="MaNhaGa" HeaderText="Mã nhà ga" ReadOnly="true" />
                    <asp:BoundField DataField="TenNhaGa" HeaderText="Tên nhà ga" />
                    <asp:BoundField DataField="DiaChi" HeaderText="Địa chỉ" />
                    <asp:CheckBoxField DataField="HoatDong" HeaderText="Hoạt động" />
                    <asp:CommandField ShowEditButton="True" ButtonType="Button" ControlStyle-CssClass="btn btn-sm btn-warning"  />
                    <asp:CommandField ShowDeleteButton="True" ButtonType="Button" ControlStyle-CssClass="btn btn-sm btn-danger" />
                </Columns>
            </asp:GridView>
        </div>
        
        <!-- Tab Tuyến đường -->
        <div class="tab-pane fade" id="tuyenduong" role="tabpanel">
    <div class="mt-3">
        <asp:Button ID="btnAddRoute" runat="server" Text="Thêm tuyến đường" CssClass="btn btn-primary" OnClick="btnAddRoute_Click" />
    </div>
    <asp:GridView ID="gvRoutes" runat="server" CssClass="table table-striped mt-3" 
        AutoGenerateColumns="False" DataKeyNames="MaTuyen" 
        OnRowEditing="gvRoutes_RowEditing"
        OnRowUpdating="gvRoutes_RowUpdating"
        OnRowCancelingEdit="gvRoutes_RowCancelingEdit"
        OnRowDeleting="gvRoutes_RowDeleting"
        OnRowDataBound="gvRoutes_RowDataBound">
        <Columns>
            <asp:BoundField DataField="MaTuyen" HeaderText="Mã tuyến" ReadOnly="true" />
            <asp:TemplateField HeaderText="Tên tuyến">
                <ItemTemplate>
                    <asp:Label ID="lblTenTuyen" runat="server" Text='<%# Eval("TenTuyen") %>'></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtTenTuyen" runat="server" Text='<%# Bind("TenTuyen") %>' CssClass="form-control"></asp:TextBox>
                </EditItemTemplate>
            </asp:TemplateField>
            
            <asp:TemplateField HeaderText="Ga đi">
                <ItemTemplate>
                    <asp:Label ID="lblGaDi" runat="server" Text='<%# Eval("GaDi") %>'></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlGaDi" runat="server" CssClass="form-control"></asp:DropDownList>
                </EditItemTemplate>
            </asp:TemplateField>
            
            <asp:TemplateField HeaderText="Ga đến">
                <ItemTemplate>
                    <asp:Label ID="lblGaDen" runat="server" Text='<%# Eval("GaDen") %>'></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlGaDen" runat="server" CssClass="form-control"></asp:DropDownList>
                </EditItemTemplate>
            </asp:TemplateField>
            
            <asp:TemplateField HeaderText="Khoảng cách (km)">
                <ItemTemplate>
                    <asp:Label ID="lblKhoangCach" runat="server" Text='<%# Eval("KhoangCach", "{0:N2}") %>'></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtKhoangCach" runat="server" 
                        Text='<%# Bind("KhoangCach", "{0:N2}") %>' 
                        CssClass="form-control"></asp:TextBox>
                </EditItemTemplate>
            </asp:TemplateField>
            
            <asp:CommandField ShowEditButton="True" 
                EditText="Sửa" UpdateText="Cập nhật" CancelText="Hủy"
                ButtonType="Button" ControlStyle-CssClass="btn btn-sm btn-warning" />
            <asp:CommandField ShowDeleteButton="True" 
                DeleteText="Xóa" ButtonType="Button" 
                ControlStyle-CssClass="btn btn-sm btn-danger" />
        </Columns>
    </asp:GridView>
</div>
        
        <!-- Tab Tàu -->
        <div class="tab-pane fade" id="tau" role="tabpanel">
            <div class="mt-3">
                <asp:Button ID="btnAddTrain" runat="server" Text="Thêm tàu" CssClass="btn btn-primary" OnClick="btnAddTrain_Click" />
            </div>
            <asp:GridView ID="gvTrains" runat="server" 
    CssClass="table table-striped mt-3" 
    AutoGenerateColumns="False" 
    DataKeyNames="MaTau"
    OnRowEditing="gvTrains_RowEditing"
    OnRowUpdating="gvTrains_RowUpdating"
    OnRowCancelingEdit="gvTrains_RowCancelingEdit"
    OnRowDeleting="gvTrains_RowDeleting"
    OnRowDataBound="gvTrains_RowDataBound">
    <Columns>
        <asp:BoundField DataField="MaTau" HeaderText="Mã tàu" ReadOnly="true" />
        
        <asp:TemplateField HeaderText="Tên tàu">
            <ItemTemplate>
                <asp:Label ID="lblTenTau" runat="server" Text='<%# Eval("TenTau") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtTenTau" runat="server" Text='<%# Bind("TenTau") %>' CssClass="form-control"></asp:TextBox>
            </EditItemTemplate>
        </asp:TemplateField>
        
        <asp:TemplateField HeaderText="Số hiệu tàu">
            <ItemTemplate>
                <asp:Label ID="lblSoHieuTau" runat="server" Text='<%# Eval("SoHieuTau") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtSoHieuTau" runat="server" Text='<%# Bind("SoHieuTau") %>' CssClass="form-control"></asp:TextBox>
            </EditItemTemplate>
        </asp:TemplateField>
        
        <asp:TemplateField HeaderText="Tuyến đường">
            <ItemTemplate>
                <asp:Label ID="lblMaTuyen" runat="server" Text='<%# Eval("MaTuyen") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:DropDownList ID="ddlMaTuyen" runat="server" CssClass="form-control"></asp:DropDownList>
            </EditItemTemplate>
        </asp:TemplateField>
        
        <asp:TemplateField HeaderText="Tổng số ghế">
            <ItemTemplate>
                <asp:Label ID="lblTongSoGhe" runat="server" Text='<%# Eval("TongSoGhe") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtTongSoGhe" runat="server" Text='<%# Bind("TongSoGhe") %>' 
                    CssClass="form-control" TextMode="Number"></asp:TextBox>
            </EditItemTemplate>
        </asp:TemplateField>
        
        <asp:TemplateField HeaderText="Hoạt động">
            <ItemTemplate>
                <asp:CheckBox ID="chkHoatDong" runat="server" Checked='<%# Eval("HoatDong") %>' Enabled="false" />
            </ItemTemplate>
            <EditItemTemplate>
                <asp:CheckBox ID="chkHoatDong" runat="server" Checked='<%# Bind("HoatDong") %>' />
            </EditItemTemplate>
        </asp:TemplateField>
        
        <asp:CommandField 
            ShowEditButton="True" 
            ShowDeleteButton="True"
            EditText="Sửa" 
            UpdateText="Lưu" 
            CancelText="Hủy"
            DeleteText="Xóa"
            ButtonType="Button" 
            ControlStyle-CssClass="btn btn-sm" />
    </Columns>
</asp:GridView>
        </div>
        
        <!-- Tab Lịch trình -->
        <div class="tab-pane fade" id="lichtrinh" role="tabpanel">
            <div class="mt-3">
                <asp:Button ID="btnAddSchedule" runat="server" Text="Thêm lịch trình" CssClass="btn btn-primary" OnClick="btnAddSchedule_Click" />
            </div>
            <asp:GridView ID="gvSchedules" runat="server" 
    CssClass="table table-striped mt-3" 
    AutoGenerateColumns="False" 
    DataKeyNames="MaLichTrinh"
    OnRowEditing="gvSchedules_RowEditing"
    OnRowUpdating="gvSchedules_RowUpdating"
    OnRowCancelingEdit="gvSchedules_RowCancelingEdit"
    OnRowDeleting="gvSchedules_RowDeleting"
    OnRowDataBound="gvSchedules_RowDataBound">
    <Columns>
        <asp:BoundField DataField="MaLichTrinh" HeaderText="Mã lịch trình" ReadOnly="true" />
        
        <asp:TemplateField HeaderText="Tàu">
            <ItemTemplate>
                <asp:Label ID="lblMaTau" runat="server" Text='<%# Eval("MaTau") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:DropDownList ID="ddlMaTau" runat="server" CssClass="form-control"></asp:DropDownList>
            </EditItemTemplate>
        </asp:TemplateField>
        
        <asp:TemplateField HeaderText="Giờ khởi hành">
            <ItemTemplate>
                <asp:Label ID="lblGioKhoiHanh" runat="server" 
                    Text='<%# Eval("GioKhoiHanh", "{0:dd/MM/yyyy HH:mm}") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtGioKhoiHanh" runat="server" 
                    Text='<%# Bind("GioKhoiHanh", "{0:dd/MM/yyyy HH:mm}") %>' 
                    CssClass="form-control datetimepicker"></asp:TextBox>
            </EditItemTemplate>
        </asp:TemplateField>
        
        <asp:TemplateField HeaderText="Giờ đến">
            <ItemTemplate>
                <asp:Label ID="lblGioDen" runat="server" 
                    Text='<%# Eval("GioDen", "{0:dd/MM/yyyy HH:mm}") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtGioDen" runat="server" 
                    Text='<%# Bind("GioDen", "{0:dd/MM/yyyy HH:mm}") %>' 
                    CssClass="form-control datetimepicker"></asp:TextBox>
            </EditItemTemplate>
        </asp:TemplateField>
        
        <asp:TemplateField HeaderText="Hoạt động">
            <ItemTemplate>
                <asp:CheckBox ID="chkHoatDong" runat="server" Checked='<%# Eval("HoatDong") %>' Enabled="false" />
            </ItemTemplate>
            <EditItemTemplate>
                <asp:CheckBox ID="chkHoatDong" runat="server" Checked='<%# Bind("HoatDong") %>' />
            </EditItemTemplate>
        </asp:TemplateField>
        
        <asp:CommandField 
            ShowEditButton="True" 
            ShowDeleteButton="True"
            EditText="Sửa" 
            UpdateText="Lưu" 
            CancelText="Hủy"
            DeleteText="Xóa"
            ButtonType="Button" 
            ControlStyle-CssClass="btn btn-sm" />
    </Columns>
</asp:GridView>
        </div>
        
        <!-- Tab Loại vé -->
        <div class="tab-pane fade" id="loaive" role="tabpanel">
            <div class="mt-3">
                <asp:Button ID="btnAddTicketType" runat="server" Text="Thêm loại vé" CssClass="btn btn-primary" OnClick="btnAddTicketType_Click" />
            </div>
            <asp:GridView ID="gvTicketTypes" runat="server" 
    CssClass="table table-striped mt-3" 
    AutoGenerateColumns="False" 
    DataKeyNames="MaLoaiVe"
    OnRowEditing="gvTicketTypes_RowEditing"
    OnRowUpdating="gvTicketTypes_RowUpdating"
    OnRowCancelingEdit="gvTicketTypes_RowCancelingEdit"
    OnRowDeleting="gvTicketTypes_RowDeleting">
    <Columns>
        <asp:BoundField DataField="MaLoaiVe" HeaderText="Mã loại vé" ReadOnly="true" />
        
        <asp:TemplateField HeaderText="Tên loại">
            <ItemTemplate>
                <asp:Label ID="lblTenLoai" runat="server" Text='<%# Eval("TenLoai") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtTenLoai" runat="server" Text='<%# Bind("TenLoai") %>' 
                    CssClass="form-control"></asp:TextBox>
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTenLoai"
                    ErrorMessage="Vui lòng nhập tên loại vé" Display="Dynamic" 
                    CssClass="text-danger"></asp:RequiredFieldValidator>
            </EditItemTemplate>
        </asp:TemplateField>
        
        <asp:TemplateField HeaderText="Giá vé (VNĐ)">
            <ItemTemplate>
                <asp:Label ID="lblGiaVe" runat="server" 
                    Text='<%# Eval("GiaVe", "{0:N0}") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtGiaVe" runat="server" 
                    Text='<%# Bind("GiaVe", "{0:N0}") %>' 
                    CssClass="form-control"></asp:TextBox>
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtGiaVe"
                    ErrorMessage="Vui lòng nhập giá vé" Display="Dynamic" 
                    CssClass="text-danger"></asp:RequiredFieldValidator>
                <asp:CompareValidator runat="server" ControlToValidate="txtGiaVe"
                    Operator="DataTypeCheck" Type="Currency"
                    ErrorMessage="Giá vé phải là số" Display="Dynamic"
                    CssClass="text-danger"></asp:CompareValidator>
                <asp:RangeValidator runat="server" ControlToValidate="txtGiaVe"
                    Type="Currency" MinimumValue="1000" MaximumValue="100000000"
                    ErrorMessage="Giá vé từ 1,000 đến 100,000,000 VNĐ" Display="Dynamic"
                    CssClass="text-danger"></asp:RangeValidator>
            </EditItemTemplate>
        </asp:TemplateField>
        
        <asp:TemplateField HeaderText="Mô tả">
            <ItemTemplate>
                <asp:Label ID="lblMoTa" runat="server" Text='<%# Eval("MoTa") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtMoTa" runat="server" Text='<%# Bind("MoTa") %>' 
                    CssClass="form-control" TextMode="MultiLine" Rows="2"></asp:TextBox>
            </EditItemTemplate>
        </asp:TemplateField>
        
        <asp:CommandField 
            ShowEditButton="True" 
            ShowDeleteButton="True"
            EditText="Sửa" 
            UpdateText="Lưu" 
            CancelText="Hủy"
            DeleteText="Xóa"
            ButtonType="Button" 
            ControlStyle-CssClass="btn btn-sm" />
    </Columns>
</asp:GridView>
        </div>
        
        <!-- Tab Ghế ngồi -->
        <div class="tab-pane fade" id="ghengoi" role="tabpanel">
            <div class="mt-3">
                <asp:Button ID="btnAddSeat" runat="server" Text="Thêm ghế" CssClass="btn btn-primary" OnClick="btnAddSeat_Click" />
            </div>
           <asp:GridView ID="gvSeats" runat="server" 
    CssClass="table table-striped mt-3" 
    AutoGenerateColumns="False" 
    DataKeyNames="MaGhe"
    OnRowEditing="gvSeats_RowEditing"
    OnRowUpdating="gvSeats_RowUpdating"
    OnRowCancelingEdit="gvSeats_RowCancelingEdit"
    OnRowDeleting="gvSeats_RowDeleting"
    OnRowDataBound="gvSeats_RowDataBound">
    <Columns>
        <asp:BoundField DataField="MaGhe" HeaderText="Mã ghế" ReadOnly="true" />
        
        <asp:TemplateField HeaderText="Tàu">
            <ItemTemplate>
                <asp:Label ID="lblMaTau" runat="server" Text='<%# Eval("MaTau") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:DropDownList ID="ddlMaTau" runat="server" CssClass="form-control" AutoPostBack="true"
                    OnSelectedIndexChanged="ddlMaTau_SelectedIndexChanged"></asp:DropDownList>
            </EditItemTemplate>
        </asp:TemplateField>
        
        <asp:TemplateField HeaderText="Số ghế">
            <ItemTemplate>
                <asp:Label ID="lblSoGhe" runat="server" Text='<%# Eval("SoGhe") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtSoGhe" runat="server" Text='<%# Bind("SoGhe") %>' 
                    CssClass="form-control"></asp:TextBox>
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtSoGhe"
                    ErrorMessage="Vui lòng nhập số ghế" Display="Dynamic" 
                    CssClass="text-danger"></asp:RequiredFieldValidator>
            </EditItemTemplate>
        </asp:TemplateField>
        
        <asp:TemplateField HeaderText="Toa">
            <ItemTemplate>
                <asp:Label ID="lblToa" runat="server" Text='<%# Eval("Toa") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtToa" runat="server" Text='<%# Bind("Toa") %>' 
                    CssClass="form-control"></asp:TextBox>
                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtToa"
                    ErrorMessage="Vui lòng nhập số toa" Display="Dynamic" 
                    CssClass="text-danger"></asp:RequiredFieldValidator>
            </EditItemTemplate>
        </asp:TemplateField>
        
        <asp:TemplateField HeaderText="Loại vé">
            <ItemTemplate>
                <asp:Label ID="lblMaLoaiVe" runat="server" Text='<%# Eval("MaLoaiVe") %>'></asp:Label>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:DropDownList ID="ddlMaLoaiVe" runat="server" CssClass="form-control"></asp:DropDownList>
            </EditItemTemplate>
        </asp:TemplateField>
        
        <asp:TemplateField HeaderText="Còn trống">
            <ItemTemplate>
                <asp:CheckBox ID="chkConTrong" runat="server" Checked='<%# Eval("ConTrong") %>' Enabled="false" />
            </ItemTemplate>
            <EditItemTemplate>
                <asp:CheckBox ID="chkConTrong" runat="server" Checked='<%# Bind("ConTrong") %>' />
            </EditItemTemplate>
        </asp:TemplateField>
        
        <asp:CommandField 
            ShowEditButton="True" 
            ShowDeleteButton="True"
            EditText="Sửa" 
            UpdateText="Lưu" 
            CancelText="Hủy"
            DeleteText="Xóa"
            ButtonType="Button" 
            ControlStyle-CssClass="btn btn-sm" />
    </Columns>
</asp:GridView>
        </div>
    </div>
    
                
         </div>
         
    </form>
    <script src="Scripts/bootstrap.bundle.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery-datetimepicker/2.5.20/jquery.datetimepicker.full.min.js"></script>
</body>
</html>

