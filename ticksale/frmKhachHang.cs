using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace ticketsale
{
    public partial class frmKhachHang : Form
    {
        private readonly string connectionString;
        private int? selectedCustomerId = null;
        private string selectedSDT = null;

        // Thêm biến để kiểm soát quyền admin
        private bool isAdmin = false;
        public frmKhachHang(bool isAdmin = false)
        {
            InitializeComponent();
            this.isAdmin = isAdmin;
            if (!isAdmin)
            {
                MessageBox.Show("Chỉ tài khoản Admin mới được truy cập chức năng này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }
            connectionString = @"Server=DESKTOP-401B6OP\SQLEXPRESSS;Database=QLBanVe;Integrated Security=True;";
            dgvKhachHang.CellClick += dgvKhachHang_CellClick;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            cboKhuVuc.DropDownStyle = ComboBoxStyle.DropDownList;
            LoadKhuVuc();
            LoadKhachHang();
        }

        private void LoadKhachHang()
        {
            dgvKhachHang.Rows.Clear();
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"SELECT c.Id, c.Ten, c.Gioi, c.SDT, h.MaHoaDon, h.TongTien, h.KhuVuc
FROM Customers c
LEFT JOIN HoaDon h ON c.Id = h.CustomerId";
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        dgvKhachHang.Rows.Add(
                            reader["Id"],
                            reader["Ten"],
                            reader["Gioi"],
                            reader["SDT"],
                            reader["MaHoaDon"],
                            reader["TongTien"] != DBNull.Value ? ((decimal)reader["TongTien"]).ToString("N0") : "",
                            reader["KhuVuc"] != DBNull.Value ? reader["KhuVuc"].ToString() : ""
                        );
                    }
                }
            }
            // Thêm dòng trống cuối cùng để nhập khách hàng mới
            dgvKhachHang.Rows.Add(null, "", "", "", "", "", "");
        }

        private void LoadKhuVuc()
        {
            cboKhuVuc.Items.Clear();
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT DISTINCT KhuVuc FROM HoaDon WHERE KhuVuc IS NOT NULL AND LTRIM(RTRIM(KhuVuc)) <> ''";
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cboKhuVuc.Items.Add(reader["KhuVuc"].ToString());
                    }
                }
            }
            if (cboKhuVuc.Items.Count > 0) cboKhuVuc.SelectedIndex = 0;
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtTenKH.Text) || txtTenKH.Text.Any(char.IsDigit))
            {
                MessageBox.Show("Tên khách hàng không hợp lệ.");
                txtTenKH.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtSDT.Text) || txtSDT.Text.Length != 10 || !txtSDT.Text.All(char.IsDigit))
            {
                MessageBox.Show("Số điện thoại phải gồm đúng 10 chữ số.");
                txtSDT.Focus();
                return false;
            }
            return true;
        }

        private void ResetInputs()
        {
            txtTenKH.Text = "";
            txtSDT.Text = "";
            radNam.Checked = false;
            radNu.Checked = false;
            if (cboKhuVuc.Items.Count > 0) cboKhuVuc.SelectedIndex = 0;
            selectedCustomerId = null;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // Nếu đang chọn dòng đã có khách hàng thì không thêm lại
            if (selectedCustomerId != null)
            {
                MessageBox.Show("Khách hàng đã tồn tại. Vui lòng chọn dòng trống để thêm mới.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!ValidateInputs()) return;
            try
            {
                using (var conn = new SqlConnection(connectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "INSERT INTO Customers (Ten, Gioi, SDT) VALUES (@Ten, @Gioi, @SDT)";
                    cmd.Parameters.AddWithValue("@Ten", txtTenKH.Text.Trim());
                    cmd.Parameters.AddWithValue("@Gioi", radNam.Checked ? "Nam" : "Nữ");
                    cmd.Parameters.AddWithValue("@SDT", txtSDT.Text.Trim());
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Thêm khách hàng thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadKhachHang();
                        ResetInputs();
                    }
                    else
                    {
                        MessageBox.Show("Thêm thất bại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (SqlException sqlex)
            {
                MessageBox.Show("Lỗi cơ sở dữ liệu: " + sqlex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng để sửa.");
                return;
            }
            if (!ValidateInputs()) return;
            try
            {
                using (var conn = new SqlConnection(connectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "UPDATE Customers SET Ten=@Ten, Gioi=@Gioi WHERE Id=@Id";
                    cmd.Parameters.AddWithValue("@Ten", txtTenKH.Text.Trim());
                    cmd.Parameters.AddWithValue("@Gioi", radNam.Checked ? "Nam" : "Nữ");
                    cmd.Parameters.AddWithValue("@Id", selectedCustomerId.Value);
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Cập nhật thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadKhachHang();
                        ResetInputs();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy bản ghi để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng để xóa");
                return;
            }
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Xóa chi tiết hóa đơn trước
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"DELETE FROM ChiTietHoaDon WHERE HoaDonId IN (SELECT Id FROM HoaDon WHERE CustomerId = @CustomerId)";
                        cmd.Parameters.AddWithValue("@CustomerId", selectedCustomerId.Value);
                        cmd.ExecuteNonQuery();
                    }
                    // Xóa hóa đơn
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "DELETE FROM HoaDon WHERE CustomerId = @CustomerId";
                        cmd.Parameters.AddWithValue("@CustomerId", selectedCustomerId.Value);
                        cmd.ExecuteNonQuery();
                    }
                    // Xóa khách hàng
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "DELETE FROM Customers WHERE Id=@Id";
                        cmd.Parameters.AddWithValue("@Id", selectedCustomerId.Value);
                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            MessageBox.Show("Xóa thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadKhachHang();
                            ResetInputs();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy bản ghi để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvKhachHang.Rows[e.RowIndex];
            // Nếu là dòng trống thì reset input
            if (row.Cells[0].Value == null || string.IsNullOrWhiteSpace(row.Cells[0].Value.ToString()))
            {
                ResetInputs();
                selectedCustomerId = null;
                return;
            }
            selectedCustomerId = Convert.ToInt32(row.Cells[0].Value);
            txtTenKH.Text = row.Cells[1].Value?.ToString() ?? "";
            txtSDT.Text = row.Cells[3].Value?.ToString() ?? "";
            string gt = row.Cells[2].Value?.ToString();
            if (gt == "Nam") radNam.Checked = true;
            else radNu.Checked = true;
        }
    }
}
