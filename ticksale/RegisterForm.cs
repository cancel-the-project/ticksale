using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ticksale
{
    public partial class RegisterForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;
        private Button btnRegister;
        private Label lblUsername;
        private Label lblPassword;
        private Label lblConfirmPassword;

        public RegisterForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.txtUsername = new TextBox();
            this.txtPassword = new TextBox();
            this.txtConfirmPassword = new TextBox();
            this.btnRegister = new Button();
            this.lblUsername = new Label();
            this.lblPassword = new Label();
            this.lblConfirmPassword = new Label();

            this.SuspendLayout();

            // lblUsername
            this.lblUsername.Text = "Tên tài khoản:";
            this.lblUsername.Location = new System.Drawing.Point(20, 20);
            this.lblUsername.Size = new System.Drawing.Size(100, 20);

            // txtUsername
            this.txtUsername.Location = new System.Drawing.Point(130, 20);
            this.txtUsername.Size = new System.Drawing.Size(150, 20);

            // lblPassword
            this.lblPassword.Text = "Mật khẩu:";
            this.lblPassword.Location = new System.Drawing.Point(20, 60);
            this.lblPassword.Size = new System.Drawing.Size(100, 20);

            // txtPassword
            this.txtPassword.Location = new System.Drawing.Point(130, 60);
            this.txtPassword.Size = new System.Drawing.Size(150, 20);
            this.txtPassword.PasswordChar = '*';

            // lblConfirmPassword
            this.lblConfirmPassword.Text = "Xác nhận mật khẩu:";
            this.lblConfirmPassword.Location = new System.Drawing.Point(20, 100);
            this.lblConfirmPassword.Size = new System.Drawing.Size(110, 20);

            // txtConfirmPassword
            this.txtConfirmPassword.Location = new System.Drawing.Point(130, 100);
            this.txtConfirmPassword.Size = new System.Drawing.Size(150, 20);
            this.txtConfirmPassword.PasswordChar = '*';

            // btnRegister
            this.btnRegister.Text = "Xác nhận đăng ký";
            this.btnRegister.Location = new System.Drawing.Point(130, 140);
            this.btnRegister.Size = new System.Drawing.Size(120, 30);
            this.btnRegister.Click += new EventHandler(this.BtnRegister_Click);

            // RegisterForm
            this.ClientSize = new System.Drawing.Size(320, 200);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblConfirmPassword);
            this.Controls.Add(this.txtConfirmPassword);
            this.Controls.Add(this.btnRegister);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Đăng ký tài khoản";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();

            if (username == "" || password == "" || confirmPassword == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!");
                return;
            }

            string connectionString = @"Server=DESKTOP-401B6OP\SQLEXPRESSS;Database=QLBanVe;Integrated Security=True;";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                // Kiểm tra tài khoản đã tồn tại chưa
                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username=@Username";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@Username", username);
                    int count = (int)checkCmd.ExecuteScalar();
                    if (count > 0)
                    {
                        MessageBox.Show("Tên tài khoản này đã được sử dụng. Vui lòng chọn tên khác!");
                        return;
                    }
                }

                // Thêm tài khoản mới
                string insertQuery = "INSERT INTO Users (Username, Password, Role) VALUES (@Username, @Password, 'User')";
                using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                {
                    insertCmd.Parameters.AddWithValue("@Username", username);
                    insertCmd.Parameters.AddWithValue("@Password", password);
                    int rows = insertCmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Đăng ký thành công!");
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Đăng ký thất bại!");
                    }
                }
            }
        }
    }
}
