using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ticksale
{
    public partial class Form2 : Form
    {
        // Lưu danh sách các button ghế và trạng thái chọn
        private Dictionary<Button, int> seatButtons = new Dictionary<Button, int>();
        private HashSet<Button> selectedSeats = new HashSet<Button>();
        private Color defaultSeatColor;

        // Mapping mã hóa đơn -> danh sách số ghế đã mua
        private Dictionary<string, List<string>> orderSeats = new Dictionary<string, List<string>>();
        // Mapping mã hóa đơn -> khu vực đã chọn
        private Dictionary<string, string> orderAreas = new Dictionary<string, string>();

        private bool isAdmin;
        private string connectionString = @"Server=DESKTOP-401B6OP\SQLEXPRESSS;Database=QLBanVe;Integrated Security=True;";

        public Form2(bool isAdmin = false)
        {
            InitializeComponent();
            this.isAdmin = isAdmin;
            InitSeatButtons();
            button1.Click += Button1_Click;
            button2.Click += Button2_Click;
            button3.Click += Button3_Click;
            button24.Click += Button24_Click;
            dataGridView1.CellDoubleClick += DataGridView1_CellDoubleClick;
            dataGridView1.ReadOnly = !isAdmin;
            dataGridView1.ReadOnly = isAdmin;
            EnsureDatabaseTables();
            LoadKhachHangToGrid();
        }

        private void InitSeatButtons()
        {
            seatButtons.Clear(); // Thêm dòng này để tránh trùng key

            // Gán các button ghế vào dictionary với giá tương ứng
            seatButtons.Add(button4, 100000); // 1
            seatButtons.Add(button6, 100000); // 2
            seatButtons.Add(button5, 100000); // 3
            seatButtons.Add(button7, 100000); // 4
            seatButtons.Add(button8, 100000); // 5

            seatButtons.Add(button13, 110000); // 6
            seatButtons.Add(button11, 110000); // 7
            seatButtons.Add(button12, 110000); // 8
            seatButtons.Add(button10, 110000); // 9
            seatButtons.Add(button9, 110000); // 10

            seatButtons.Add(button18, 120000); // 11
            seatButtons.Add(button16, 120000); // 12
            seatButtons.Add(button17, 120000); // 13
            seatButtons.Add(button15, 120000); // 14
            seatButtons.Add(button14, 120000); // 15

            seatButtons.Add(button23, 130000); // 16
            seatButtons.Add(button21, 130000); // 17
            seatButtons.Add(button22, 130000); // 18
            seatButtons.Add(button20, 130000); // 19
            seatButtons.Add(button19, 130000); // 20

            // Lưu màu mặc định
            if (seatButtons.Count > 0)
                defaultSeatColor = seatButtons.Keys.First().BackColor;

            // Lấy danh sách ghế đã mua từ database
            HashSet<string> boughtSeats = new HashSet<string>();
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT SoGhe FROM ChiTietHoaDon";
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        boughtSeats.Add(reader["SoGhe"].ToString());
                    }
                }
            }

            foreach (var btn in seatButtons.Keys)
            {
                // Loại bỏ sự kiện click cũ để tránh bị gán nhiều lần
                btn.Click -= SeatButton_Click;

                if (boughtSeats.Contains(btn.Text))
                {
                    btn.Enabled = false;
                    btn.BackColor = Color.Gray;
                }
                else
                {
                    btn.Enabled = true;
                    btn.BackColor = defaultSeatColor;
                    btn.Click += SeatButton_Click;
                }
            }

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void SeatButton_Click(object sender, EventArgs e)
        {
            var btn = sender as Button;
            if (btn == null) return;

            if (selectedSeats.Contains(btn))
            {
                // Bỏ chọn
                btn.BackColor = defaultSeatColor;
                selectedSeats.Remove(btn);
            }
            else
            {
                // Chọn
                btn.BackColor = Color.Lime;
                selectedSeats.Add(btn);
            }
            UpdateTotalPrice();
        }

        private void UpdateTotalPrice()
        {
            int total = selectedSeats.Sum(b => seatButtons[b]);
            textBox1.Text = total.ToString("N0");
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            if (selectedSeats.Count == 0)
            {
                MessageBox.Show("Bạn chưa chọn ghế nào.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string ten = textBox2.Text.Trim();
            string sdt = textBox3.Text.Trim();
            string gioitinh = radioButton1.Checked ? "Nam" : (radioButton2.Checked ? "Nữ" : "");
            string khuVuc = comboBox1.SelectedItem != null ? comboBox1.SelectedItem.ToString() : "";
            if (string.IsNullOrEmpty(ten) || string.IsNullOrEmpty(sdt) || string.IsNullOrEmpty(gioitinh) || string.IsNullOrEmpty(khuVuc))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin khách hàng và chọn khu vực.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (ten.Any(char.IsDigit))
            {
                MessageBox.Show("Tên khách hàng không được chứa số.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (sdt.Length != 10 || !sdt.All(char.IsDigit))
            {
                MessageBox.Show("Số điện thoại phải gồm đúng 10 chữ số.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Kiểm tra số điện thoại trùng
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;
                string existingPhone = row.Cells["column2"].Value?.ToString();
                if (existingPhone == sdt)
                {
                    MessageBox.Show("Số điện thoại đã tồn tại.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            var seatNumbers = selectedSeats.Select(b => b.Text).OrderBy(x => int.Parse(x)).ToList();
            int total = selectedSeats.Sum(b => seatButtons[b]);
            string maHoaDon = Guid.NewGuid().ToString().Substring(0, 8);

            // Kiểm tra ghế đã mua trước khi lưu
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = conn.CreateCommand())
            {
                conn.Open();
                foreach (var seat in seatNumbers)
                {
                    cmd.CommandText = "SELECT COUNT(*) FROM ChiTietHoaDon WHERE SoGhe = @SoGhe";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@SoGhe", seat);
                    int count = (int)cmd.ExecuteScalar();
                    if (count > 0)
                    {
                        MessageBox.Show($"Ghế số {seat} đã được mua. Vui lòng chọn ghế khác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }

            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // 1. Thêm khách hàng (Customers)
                    int customerId = -1;
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "INSERT INTO Customers (Ten, Gioi, SDT) OUTPUT INSERTED.Id VALUES (@Ten, @Gioi, @SDT)";
                        cmd.Parameters.AddWithValue("@Ten", ten);
                        cmd.Parameters.AddWithValue("@Gioi", gioitinh);
                        cmd.Parameters.AddWithValue("@SDT", sdt);
                        customerId = (int)cmd.ExecuteScalar();
                    }
                    // 2. Thêm hóa đơn (HoaDon)
                    int hoaDonId = -1;
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "INSERT INTO HoaDon (MaHoaDon, CustomerId, KhuVuc, TongTien) OUTPUT INSERTED.Id VALUES (@MaHoaDon, @CustomerId, @KhuVuc, @TongTien)";
                        cmd.Parameters.AddWithValue("@MaHoaDon", maHoaDon);
                        cmd.Parameters.AddWithValue("@CustomerId", customerId);
                        cmd.Parameters.AddWithValue("@KhuVuc", khuVuc);
                        cmd.Parameters.AddWithValue("@TongTien", total);
                        hoaDonId = (int)cmd.ExecuteScalar();
                    }
                    // 3. Thêm chi tiết hóa đơn (ChiTietHoaDon)
                    foreach (var seat in seatNumbers)
                    {
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.CommandText = "INSERT INTO ChiTietHoaDon (HoaDonId, SoGhe, GiaVe) VALUES (@HoaDonId, @SoGhe, @GiaVe)";
                            cmd.Parameters.AddWithValue("@HoaDonId", hoaDonId);
                            cmd.Parameters.AddWithValue("@SoGhe", seat);
                            cmd.Parameters.AddWithValue("@GiaVe", seatButtons.First(x => x.Key.Text == seat).Value);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                MessageBox.Show("Lưu thông tin thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Reset controls
                textBox2.Text = "";
                textBox3.Text = "";
                radioButton1.Checked = false;
                radioButton2.Checked = false;
                comboBox1.SelectedIndex = -1;
                foreach (var btn in selectedSeats.ToList())
                {
                    btn.BackColor = defaultSeatColor;
                }
                selectedSeats.Clear();
                UpdateTotalPrice();
                // Refresh DataGridView
                LoadKhachHangToGrid();
                // Cập nhật lại trạng thái ghế đã mua
                InitSeatButtons();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu thông tin: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadKhachHangToGrid()
        {
            dataGridView1.Rows.Clear();
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"SELECT hd.MaHoaDon, c.Ten, c.Gioi, c.SDT, hd.TongTien FROM HoaDon hd JOIN Customers c ON hd.CustomerId = c.Id ORDER BY hd.Id DESC";
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        dataGridView1.Rows.Add(reader["MaHoaDon"], reader["Ten"], reader["Gioi"], reader["SDT"], ((decimal)reader["TongTien"]).ToString("N0", CultureInfo.CurrentCulture));
                    }
                }
            }
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            foreach (var btn in selectedSeats.ToList())
            {
                btn.BackColor = defaultSeatColor;
            }
            selectedSeats.Clear();
            UpdateTotalPrice();
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Button24_Click(object sender, EventArgs e)
        {
            using (var f = new AddAreaForm())
            {
                f.ExistingAreas = comboBox1.Items.Cast<string>().ToList();
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    // Thêm khu vực vào comboBox1, hiển thị "Mã - Tên"
                    string item = $"{f.AreaCode} - {f.AreaName}";
                    if (!comboBox1.Items.Contains(item))
                        comboBox1.Items.Add(item);
                }
            }
        }

        private void DataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dataGridView1.Rows[e.RowIndex];
            string maHoaDon = row.Cells["Column4"].Value?.ToString();
            string ten = row.Cells["column1"].Value?.ToString();
            string gioi = row.Cells["Column5"].Value?.ToString();
            string sdt = row.Cells["column2"].Value?.ToString();
            string tongTien = row.Cells["Column3"].Value?.ToString();
            // Ghế đã mua: lấy từ mapping
            string ghe = orderSeats.ContainsKey(maHoaDon) ? string.Join(", ", orderSeats[maHoaDon]) : "Không xác định";
            // Khu vực đã chọn: lấy từ mapping
            string khuVuc = orderAreas.ContainsKey(maHoaDon) ? orderAreas[maHoaDon] : "Không xác định";
            // Thay thế dòng mở TicketInfoForm bằng constructor mới chỉ nhận mã hóa đơn
            var infoForm = new TicketInfoForm(maHoaDon);
            infoForm.ShowDialog(this);
        }

        private void EnsureDatabaseTables()
        {
            string sql = @"
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Customers' AND xtype='U')
CREATE TABLE Customers (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Ten NVARCHAR(200),
    Gioi NVARCHAR(10),
    SDT NVARCHAR(20)
)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='HoaDon' AND xtype='U')
CREATE TABLE HoaDon (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    MaHoaDon NVARCHAR(50),
    CustomerId INT FOREIGN KEY REFERENCES Customers(Id),
    KhuVuc NVARCHAR(100),
    TongTien DECIMAL(18,2)
)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ChiTietHoaDon' AND xtype='U')
CREATE TABLE ChiTietHoaDon (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    HoaDonId INT FOREIGN KEY REFERENCES HoaDon(Id),
    SoGhe NVARCHAR(10),
    GiaVe INT
)
";
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
