using System;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ticksale
{
    public partial class AddAreaForm : Form
    {
        public string AreaName { get; private set; }
        public string AreaCode { get; private set; }
        public List<string> ExistingAreas { get; set; } = new List<string>();

        private TextBox txtName;
        private TextBox txtCode;
        private Button btnAdd;
        private Button btnClose;
        private Label lblName;
        private Label label1;
        private Label lblCode;

        public AddAreaForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblName = new System.Windows.Forms.Label();
            this.lblCode = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(149, 65);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(150, 20);
            this.txtName.TabIndex = 1;
            // 
            // txtCode
            // 
            this.txtCode.Location = new System.Drawing.Point(149, 95);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(150, 20);
            this.txtCode.TabIndex = 2;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(89, 133);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 23);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Text = "Them";
            this.btnAdd.Click += new System.EventHandler(this.BtnAdd_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(199, 133);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Thoat";
            this.btnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // lblName
            // 
            this.lblName.Location = new System.Drawing.Point(61, 68);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(80, 20);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Ten khu vuc:";
            // 
            // lblCode
            // 
            this.lblCode.Location = new System.Drawing.Point(61, 98);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(80, 20);
            this.lblCode.TabIndex = 2;
            this.lblCode.Text = "Ma khu vuc:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.Location = new System.Drawing.Point(134, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 17);
            this.label1.TabIndex = 6;
            this.label1.Text = "Quan ly khu vuc";
            // 
            // AddAreaForm
            // 
            this.ClientSize = new System.Drawing.Size(385, 203);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblCode);
            this.Controls.Add(this.txtCode);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnClose);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "AddAreaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Them khu vuc";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtCode.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên và mã khu vực.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtCode.Text.Any(c => !char.IsDigit(c)))
            {
                MessageBox.Show("Mã khu vực chư được nhập số, không được chứa ký tự chữ.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtName.Text.Any(char.IsDigit))
            {
                MessageBox.Show("Tên khu vực không được chứa ký tự số.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string newCode = txtCode.Text.Trim();
            string newName = txtName.Text.Trim();
            foreach (var area in ExistingAreas)
            {
                var parts = area.Split(new[] { " - " }, StringSplitOptions.None);
                if (parts.Length == 2)
                {
                    if (parts[0] == newCode)
                    {
                        MessageBox.Show("Ma khu vuc da ton tai.", "Loi nhap lieu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (parts[1].Equals(newName, StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("Ten khu vuc đa ton tai.", "Loi nhap lieu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }
            AreaName = newName;
            AreaCode = newCode;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
