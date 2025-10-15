using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ticksale
{
    public partial class TicketInfoForm : Form
    {
        private Label lblInfo;
        private Button btnClose;

        public TicketInfoForm(string maHoaDon)
        {
            InitializeComponent();
            LoadCustomerInfo(maHoaDon);
        }

        private void LoadCustomerInfo(string maHoaDon)
        {
            string connectionString = @"Server=DESKTOP-401B6OP\SQLEXPRESSS;Database=QLBanVe;Integrated Security=True;";
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"SELECT c.Ten, c.Gioi, c.SDT, h.KhuVuc, h.TongTien, h.MaHoaDon, h.Id AS HoaDonId
                FROM Customers c
                JOIN HoaDon h ON c.Id = h.CustomerId
                WHERE h.MaHoaDon = @MaHoaDon";
                cmd.Parameters.AddWithValue("@MaHoaDon", maHoaDon);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    string ghe = "";
                    if (reader.Read())
                    {
                        string ten = reader["Ten"].ToString();
                        string gioi = reader["Gioi"].ToString();
                        string sdt = reader["SDT"].ToString();
                        string khuVuc = reader["KhuVuc"].ToString();
                        string tongTien = ((decimal)reader["TongTien"]).ToString("N0");
                        string maHD = reader["MaHoaDon"].ToString();
                        int hoaDonId = (int)reader["HoaDonId"];
                        reader.Close();
                        if (hoaDonId > 0)
                        {
                            ghe = GetSeats(hoaDonId, conn);
                        }
                        lblInfo.Text = $"Mã hóa đơn: {maHD}\nTên khách hàng: {ten}\nGiới tính: {gioi}\nSĐT: {sdt}\nKhu vực: {khuVuc}\nGhế đã mua: {ghe}\nTổng tiền: {tongTien} VND";
                    }
                    else
                    {
                        lblInfo.Text = "Không tìm thấy thông tin khách hàng.";
                    }
                }
            }
        }

        private string GetSeats(int hoaDonId, SqlConnection conn)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT SoGhe FROM ChiTietHoaDon WHERE HoaDonId = @HoaDonId";
                cmd.Parameters.AddWithValue("@HoaDonId", hoaDonId);
                using (var reader = cmd.ExecuteReader())
                {
                    var seats = new System.Collections.Generic.List<string>();
                    while (reader.Read())
                    {
                        seats.Add(reader["SoGhe"].ToString());
                    }
                    return string.Join(", ", seats);
                }
            }
        }

        private void InitializeComponent()
        {
            this.lblInfo = new Label();
            this.btnClose = new Button();
            this.SuspendLayout();
            // 
            // lblInfo
            // 
            this.lblInfo.Location = new System.Drawing.Point(12, 9);
            this.lblInfo.Size = new System.Drawing.Size(260, 120);
            this.lblInfo.AutoSize = false;
            this.lblInfo.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            // 
            // btnClose
            // 
            this.btnClose.Text = "Đóng";
            this.btnClose.Location = new System.Drawing.Point(100, 140);
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.Click += new EventHandler(this.BtnClose_Click);
            // 
            // TicketInfoForm
            // 
            this.ClientSize = new System.Drawing.Size(284, 180);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.btnClose);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Thông tin vé";
            this.ResumeLayout(false);
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
