using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace ticksale
{
    public partial class frmReportVe : Form
    {
        private string connectionString = @"Server=DESKTOP-401B6OP\SQLEXPRESSS;Database=QLBanVe;Integrated Security=True;";
        public frmReportVe()
        {
            InitializeComponent();
            btnTimKiem.Click += btnTimKiem_Click;
        }

        private void frmReportVe_Load(object sender, EventArgs e)
        {
            reportViewer1.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Local;
            this.reportViewer1.RefreshReport();
            LoadReport(""); // Hiển thị tất cả hóa đơn ban đầu
        }
        private void LoadReport(string tenKhachHang) 
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                DataTable dtHoaDon = new DataTable();
                DataTable dtChiTiet = new DataTable();

                // Lấy hóa đơn theo tên khách hàng, bổ sung trường TenKhachHang
                string queryHoaDon = @"SELECT h.Id, h.MaHoaDon, h.CustomerId, h.KhuVuc, h.TongTien, c.Ten AS TenKhachHang
                    FROM dbo.HoaDon h
                    INNER JOIN dbo.Customers c ON h.CustomerId = c.Id
                    WHERE c.Ten LIKE @TenKH";
                using (SqlDataAdapter da1 = new SqlDataAdapter(queryHoaDon, conn))
                {
                    da1.SelectCommand.Parameters.AddWithValue("@TenKH", "%" + tenKhachHang + "%");
                    DataTable dt = new DataTable();
                    da1.Fill(dtHoaDon);
                }    

                // Lấy chi tiết hóa đơn theo tên khách hàng
                string queryChiTiet = @"SELECT ct.Id, ct.HoaDonId, ct.SoGhe, ct.GiaVe
                    FROM dbo.ChiTietHoaDon AS ct 
                    INNER JOIN dbo.HoaDon AS h ON ct.HoaDonId = h.Id
                    INNER JOIN dbo.Customers AS c ON h.CustomerId = c.Id
                    WHERE c.Ten LIKE @TenKH";
                using (SqlDataAdapter da2 = new SqlDataAdapter(queryChiTiet, conn))
                {
                    da2.SelectCommand.Parameters.AddWithValue("@TenKH", "%" + tenKhachHang + "%");
                    da2.Fill(dtChiTiet);
                }

                string reportPath = System.IO.Path.Combine(Application.StartupPath, "rptHoaDon.rdlc");
                reportViewer1.LocalReport.ReportPath = reportPath;
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSet1", dtHoaDon));
                reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSet2", dtChiTiet));
                reportViewer1.LocalReport.Refresh();
                reportViewer1.RefreshReport();
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e) 
        {
            string tenKH = txtTenKH.Text.Trim();
            if (tenKH == "")
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng cần tìm!");
                return;
            }
            LoadReport(tenKH);
        }
    }
}
