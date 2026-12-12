<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="QLMuaVeTau.aspx.cs" Inherits="BanVeTauTrucTuyen.Admin.QLMuaVeTau" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Quản lý mua vé tàu</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.8.1/font/bootstrap-icons.css" />
    <style>
        :root {
            --primary-color: #3a7bd5;
            --secondary-color: #00d2ff;
        }
        
        body {
            background-color: #f8f9fa;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        }
        
        .header {
            background: linear-gradient(135deg, var(--primary-color), var(--secondary-color));
            color: white;
            padding: 15px 0;
            margin-bottom: 20px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
        }
        
        .menu {
            background-color: white;
            padding: 10px 0;
            margin-bottom: 30px;
            box-shadow: 0 2px 5px rgba(0,0,0,0.1);
        }
        
        .menu a {
            color: #495057;
            padding: 10px 15px;
            text-decoration: none;
            font-weight: 500;
            transition: all 0.3s;
        }
        
        .menu a:hover {
            color: var(--primary-color);
        }
        
        .main-content {
            background-color: white;
            padding: 20px;
            border-radius: 8px;
            box-shadow: 0 0 15px rgba(0,0,0,0.05);
        }
        
        .card {
            border: none;
            border-radius: 10px;
            box-shadow: 0 0 15px rgba(0,0,0,0.05);
            transition: transform 0.3s;
        }
        
        .card:hover {
            transform: translateY(-5px);
        }
        
        .status-badge {
            padding: 5px 10px;
            border-radius: 20px;
            font-size: 0.8rem;
            font-weight: 500;
        }
        
        .status-DaDat {
            background-color: #d4edda;
            color: #155724;
        }
        
        .status-ChoXacNhan {
            background-color: #fff3cd;
            color: #856404;
        }
        
        .status-DaHuy {
            background-color: #f8d7da;
            color: #721c24;
        }
        
        .payment-status {
            padding: 5px 10px;
            border-radius: 20px;
            font-size: 0.8rem;
            font-weight: 500;
        }
        
        .payment-DaThanhToan {
            background-color: #d4edda;
            color: #155724;
        }
        
        .payment-ChuaThanhToan {
            background-color: #fff3cd;
            color: #856404;
        }
        
        .payment-HoanTien {
            background-color: #f8d7da;
            color: #721c24;
        }
        
        .booking-details {
            background-color: #f8f9fa;
            border-radius: 8px;
            padding: 20px;
            margin-bottom: 20px;
        }
    </style>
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

        <div class="container">
            <div class="main-content">
                <div class="d-flex justify-content-between align-items-center mb-4">
                    <h2><i class="bi bi-list-check"></i> Danh sách đặt vé</h2>
                    <div>
                    </div>
                </div>
                
                <div class="card mb-4">
                    <div class="card-body">
                        <div class="row g-3">
                            <div class="col-md-3">
                                <label class="form-label">Từ ngày</label>
                                <asp:TextBox ID="txtFromDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="col-md-3">
                                <label class="form-label">Đến ngày</label>
                                <asp:TextBox ID="txtToDate" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="col-md-3">
                                <label class="form-label">Trạng thái</label>
                                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                                    <asp:ListItem Value="">Tất cả</asp:ListItem>
                                    <asp:ListItem Value="DaDat">Đã đặt</asp:ListItem>
                                    <asp:ListItem Value="ChoXacNhan">Chờ xác nhận</asp:ListItem>
                                    <asp:ListItem Value="DaHuy">Đã hủy</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-3 d-flex align-items-end">
                                <asp:Button ID="btnFilter" runat="server" Text="Lọc dữ liệu" 
                                    CssClass="btn btn-primary w-100" OnClick="btnFilter_Click" />
                            </div>
                        </div>
                    </div>
                </div>
                
                <div class="table-responsive">
                    <asp:GridView ID="gvBookings" runat="server" 
                        CssClass="table table-hover align-middle" 
                        AutoGenerateColumns="False" 
                        DataKeyNames="MaDatVe"
                        OnRowCommand="gvBookings_RowCommand"
                        OnRowDataBound="gvBookings_RowDataBound"
                        EmptyDataText="Không có dữ liệu đặt vé"
                        AllowPaging="True" 
                        PageSize="10"
                        OnPageIndexChanging="gvBookings_PageIndexChanging">
                        <Columns>
                            <asp:BoundField DataField="MaDatVe" HeaderText="Mã đặt vé" HeaderStyle-Width="120px" />
                            <asp:TemplateField HeaderText="Người đặt">
                                <ItemTemplate>
                                    <asp:Label ID="lblCustomer" runat="server" 
                                        Text='<%# GetCustomerName(Eval("MaNguoiDung").ToString()) %>'></asp:Label>
                                    <div class="text-muted small"><%# Eval("MaNguoiDung") %></div>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Lịch trình">
                                <ItemTemplate>
                                    <asp:Label ID="lblSchedule" runat="server" 
                                        Text='<%# GetScheduleInfo(Eval("MaLichTrinh").ToString()) %>'></asp:Label>
                                    <div class="text-muted small"><%# Eval("MaLichTrinh") %></div>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="NgayDat" HeaderText="Ngày đặt" 
                                DataFormatString="{0:dd/MM/yyyy HH:mm}" HeaderStyle-Width="150px" />
                            <asp:BoundField DataField="TongTien" HeaderText="Tổng tiền" 
                                DataFormatString="{0:N0} VNĐ" HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Right" />
                            <asp:TemplateField HeaderText="Trạng thái" HeaderStyle-Width="150px">
                                <ItemTemplate>
                                    <span class='status-badge status-<%# Eval("TrangThai") %>'>
                                        <%# GetStatusText(Eval("TrangThai").ToString()) %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Thanh toán" HeaderStyle-Width="150px">
                                <ItemTemplate>
                                    <span class='payment-status payment-<%# Eval("TrangThaiThanhToan") %>'>
                                        <%# GetPaymentStatusText(Eval("TrangThaiThanhToan").ToString()) %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Thao tác" HeaderStyle-Width="150px">
                                <ItemTemplate>
                                    <asp:Button ID="btnDetails" runat="server" Text="Chi tiết" 
                                        CommandName="ViewDetails" CommandArgument='<%# Eval("MaDatVe") %>'
                                        CssClass="btn btn-sm btn-outline-primary" />
                                    <asp:Button ID="btnEdit" runat="server" Text="Sửa" 
                                        CommandName="EditBooking" CommandArgument='<%# Eval("MaDatVe") %>'
                                        CssClass="btn btn-sm btn-outline-warning" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <PagerSettings Mode="NumericFirstLast" Position="Bottom" />
                        <PagerStyle CssClass="pagination justify-content-center" />
                        <HeaderStyle CssClass="table-primary" />
                    </asp:GridView>
                </div>
                
                <!-- Panel chi tiết đặt vé -->
                <asp:Panel ID="pnlBookingDetails" runat="server" Visible="false" CssClass="mt-4">
                    <div class="card">
                        <div class="card-header bg-primary text-white">
                            <h5 class="card-title mb-0">
                                <i class="bi bi-receipt"></i> Chi tiết đặt vé #<asp:Literal ID="litBookingId" runat="server"></asp:Literal>
                            </h5>
                        </div>
                        <div class="card-body">
                            <div class="row mb-4">
                                <div class="col-md-4">
                                    <h6><i class="bi bi-person"></i> Thông tin khách hàng</h6>
                                    <div class="booking-details">
                                        <p><strong>Mã KH:</strong> <asp:Literal ID="litCustomerId" runat="server"></asp:Literal></p>
                                        <p><strong>Tên KH:</strong> <asp:Literal ID="litCustomerName" runat="server"></asp:Literal></p>
                                        <p><strong>Email:</strong> <asp:Literal ID="litCustomerEmail" runat="server"></asp:Literal></p>
                                        <p><strong>Điện thoại:</strong> <asp:Literal ID="litCustomerPhone" runat="server"></asp:Literal></p>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <h6><i class="bi bi-train-front"></i> Thông tin chuyến tàu</h6>
                                    <div class="booking-details">
                                        <p><strong>Mã lịch trình:</strong> <asp:Literal ID="litScheduleId" runat="server"></asp:Literal></p>
                                        <p><strong>Tàu:</strong> <asp:Literal ID="litTrainInfo" runat="server"></asp:Literal></p>
                                        <p><strong>Khởi hành:</strong> <asp:Literal ID="litDepartureTime" runat="server"></asp:Literal></p>
                                        <p><strong>Đến:</strong> <asp:Literal ID="litArrivalTime" runat="server"></asp:Literal></p>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <h6><i class="bi bi-credit-card"></i> Thông tin thanh toán</h6>
                                    <div class="booking-details">
                                        <p><strong>Ngày đặt:</strong> <asp:Literal ID="litBookingDate" runat="server"></asp:Literal></p>
                                        <p><strong>Tổng tiền:</strong> <asp:Literal ID="litTotalAmount" runat="server"></asp:Literal></p>
                                        <p><strong>Trạng thái:</strong> <span class="status-badge" id="spanBookingStatus" runat="server"></span></p>
                                        <p><strong>Thanh toán:</strong> <span class="payment-status" id="spanPaymentStatus" runat="server"></span></p>
                                    </div>
                                </div>
                            </div>
                            
                            <h5 class="mb-3"><i class="bi bi-ticket-perforated"></i> Danh sách vé</h5>
                            <div class="table-responsive">
                                <asp:GridView ID="gvBookingDetails" runat="server" 
                                    CssClass="table table-sm table-bordered" 
                                    AutoGenerateColumns="False"
                                    EmptyDataText="Không có chi tiết vé">
                                    <Columns>
                                        <asp:BoundField DataField="MaChiTiet" HeaderText="Mã vé" HeaderStyle-Width="100px" />
                                        <asp:BoundField DataField="MaGhe" HeaderText="Mã ghế" HeaderStyle-Width="100px" />
                                        <asp:TemplateField HeaderText="Thông tin ghế">
                                            <ItemTemplate>
                                                <strong>Toa <%# Eval("Toa") %>, Ghế <%# Eval("SoGhe") %></strong><br />
                                                <span class="text-muted"><%# Eval("TenLoai") %></span>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="GiaVe" HeaderText="Giá vé" 
                                            DataFormatString="{0:N0} VNĐ" ItemStyle-HorizontalAlign="Right" />
                                        <asp:BoundField DataField="TenHanhKhach" HeaderText="Hành khách" />
                                        <asp:BoundField DataField="CMND" HeaderText="CMND/CCCD" />
                                    </Columns>
                                    <HeaderStyle CssClass="table-light" />
                                </asp:GridView>
                            </div>
                            
                            <div class="text-end mt-3">
                                <asp:Button ID="btnBackToList" runat="server" Text="Quay lại danh sách" 
                                    CssClass="btn btn-secondary" OnClick="btnBackToList_Click" />
                                <asp:Button ID="btnPrintTicket" runat="server" Text="In vé" 
                                    CssClass="btn btn-primary ms-2" OnClick="btnPrintTicket_Click" />
                            </div>
                        </div>
                    </div>
                </asp:Panel>
            </div>
        </div>
        
        <!-- Modal chỉnh sửa đặt vé -->
        <div class="modal fade" id="editBookingModal" tabindex="-1" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header bg-primary text-white">
                        <h5 class="modal-title">Chỉnh sửa đặt vé #<asp:Literal ID="litModalBookingId" runat="server"></asp:Literal></h5>
                        <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body">
                        <div class="mb-3">
                            <label class="form-label">Trạng thái đặt vé</label>
                            <asp:DropDownList ID="ddlBookingStatus" runat="server" CssClass="form-select">
                                <asp:ListItem Value="DaDat">Đã đặt</asp:ListItem>
                                <asp:ListItem Value="ChoXacNhan">Chờ xác nhận</asp:ListItem>
                                <asp:ListItem Value="DaHuy">Đã hủy</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Trạng thái thanh toán</label>
                            <asp:DropDownList ID="ddlPaymentStatus" runat="server" CssClass="form-select">
                                <asp:ListItem Value="ChuaThanhToan">Chưa thanh toán</asp:ListItem>
                                <asp:ListItem Value="DaThanhToan">Đã thanh toán</asp:ListItem>
                                <asp:ListItem Value="HoanTien">Hoàn tiền</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Ghi chú</label>
                            <asp:TextBox ID="txtNotes" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Đóng</button>
                        <asp:Button ID="btnSaveBooking" runat="server" Text="Lưu thay đổi" 
                            CssClass="btn btn-primary" OnClick="btnSaveBooking_Click" />
                    </div>
                </div>
            </div>
        </div>
        
        <!-- Hidden field để lưu trữ tạm -->
        <asp:HiddenField ID="hfCurrentBookingId" runat="server" />
    </form>
    
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/js/bootstrap.bundle.min.js"></script>
    <script>
        function showEditModal(bookingId) {
            document.getElementById('<%= hfCurrentBookingId.ClientID %>').value = bookingId;
            var modal = new bootstrap.Modal(document.getElementById('editBookingModal'));
            modal.show();
        }
    </script>
</body>
</html>