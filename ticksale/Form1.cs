using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ticketsale; // Đảm bảo using đúng namespace chứa frmKhachHang

namespace ticksale
{
    public partial class frmMain : Form
    {
        private bool isAdmin = false;
        private frmKhachHang frmKhachHangChild;
        private frmReportVe frmReportVeChild;

        public frmMain()
        {
            InitializeComponent();
            quảnLýBánVéToolStripMenuItem.Click += QuảnLýBánVéToolStripMenuItem_Click;
            thoátToolStripMenuItem.Click += ThoatToolStripMenuItem_Click;
            đăngNhậpToolStripMenuItem.Click += DangNhapToolStripMenuItem_Click;
            đăngKýToolStripMenuItem.Click += đăngKýToolStripMenuItem_Click;
            quảnLýKháchHàngToolStripMenuItem.Click += quảnLýKháchHàngToolStripMenuItem_Click;
            // Vô hiệu hóa các menu chức năng khi chưa đăng nhập
            quảnLýBánVéToolStripMenuItem.Enabled = false;
            báoCáoThốngKêToolStripMenuItem.Enabled = false;
        }

        private void DangNhapToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var login = new LoginForm())
            {
                if (login.ShowDialog(this) == DialogResult.OK && login.IsLoginSuccess)
                {
                    isAdmin = login.IsAdmin;
                    MessageBox.Show(isAdmin ? "Đăng nhập quản trị thành công!" : "Đăng nhập khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Kích hoạt các menu chức năng sau khi đăng nhập
                    quảnLýBánVéToolStripMenuItem.Enabled = true;
                    báoCáoThốngKêToolStripMenuItem.Enabled = true;
                }
            }
        }

        private void QuảnLýBánVéToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm2();
        }

        private void OpenForm2()
        {
            // Kiểm tra nếu đã có Form2 đang mở thì kích hoạt
            foreach (Form child in this.MdiChildren)
            {
                if (child is Form2)
                {
                    child.Activate();
                    return;
                }
            }
            // Nếu chưa có thì mở mới
            Form2 f2 = new Form2(isAdmin);
            f2.MdiParent = this;
            f2.Show();
        }

        private void ThoatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void đăngKýToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var registerForm = new RegisterForm();
            registerForm.ShowDialog();
        }

        private void quảnLýKháchHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Kiểm tra quyền admin trước khi tạo form
            if (!isAdmin)
            {
                MessageBox.Show("Chỉ tài khoản Admin mới được truy cập chức năng này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Chỉ mở một form khách hàng và truyền quyền admin
            if (frmKhachHangChild == null || frmKhachHangChild.IsDisposed)
            {
                frmKhachHangChild = new frmKhachHang(isAdmin);
                frmKhachHangChild.MdiParent = this;
                frmKhachHangChild.Show();
                frmKhachHangChild.FormClosed += (s, args) => frmKhachHangChild = null;
            }
            else
            {
                frmKhachHangChild.Activate();
            }
        }

        private void báoCáoThốngKêToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (frmReportVeChild == null || frmReportVeChild.IsDisposed)
            {
                frmReportVeChild = new frmReportVe();
                frmReportVeChild.MdiParent = this;
                frmReportVeChild.Show();   
            }
            else
            {
                frmReportVeChild.Activate();
            }
        }
    }
}
