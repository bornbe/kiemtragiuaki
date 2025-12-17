namespace KiemtraGiuaKi
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnfind = new System.Windows.Forms.Button();
            this.txtcccd = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SoLanXN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AmTinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cmbcongty = new System.Windows.Forms.ComboBox();
            this.rbduongtinh = new System.Windows.Forms.RadioButton();
            this.rbamtinh = new System.Windows.Forms.RadioButton();
            this.txtslxn = new System.Windows.Forms.TextBox();
            this.txthoten = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnupdate = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.chứcNăngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.danhSáchNhânViênDươngTínhToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.danhSáchCTYĐaTestTheoYCToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.xuấtBáoCáoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnfind);
            this.groupBox1.Controls.Add(this.txtcccd);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(12, 83);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(375, 75);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông Tin nhân viên";
            // 
            // btnfind
            // 
            this.btnfind.Location = new System.Drawing.Point(294, 35);
            this.btnfind.Name = "btnfind";
            this.btnfind.Size = new System.Drawing.Size(75, 23);
            this.btnfind.TabIndex = 2;
            this.btnfind.Text = "tìm";
            this.btnfind.UseVisualStyleBackColor = true;
            // 
            // txtcccd
            // 
            this.txtcccd.Location = new System.Drawing.Point(107, 32);
            this.txtcccd.Name = "txtcccd";
            this.txtcccd.Size = new System.Drawing.Size(175, 22);
            this.txtcccd.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 35);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 16);
            this.label2.TabIndex = 0;
            this.label2.Text = "CCCD/CMND: ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(395, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(323, 36);
            this.label1.TabIndex = 1;
            this.label1.Text = "Thông Tin xét nghiệm";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID,
            this.HoTen,
            this.SoLanXN,
            this.AmTinh});
            this.dataGridView1.Location = new System.Drawing.Point(393, 83);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(700, 395);
            this.dataGridView1.TabIndex = 2;
            // 
            // ID
            // 
            this.ID.HeaderText = "CCCD/CMND";
            this.ID.MinimumWidth = 6;
            this.ID.Name = "ID";
            this.ID.Width = 125;
            // 
            // HoTen
            // 
            this.HoTen.HeaderText = "Họ Tên";
            this.HoTen.MinimumWidth = 6;
            this.HoTen.Name = "HoTen";
            this.HoTen.Width = 125;
            // 
            // SoLanXN
            // 
            this.SoLanXN.HeaderText = "Số lần XN";
            this.SoLanXN.MinimumWidth = 6;
            this.SoLanXN.Name = "SoLanXN";
            this.SoLanXN.Width = 125;
            // 
            // AmTinh
            // 
            this.AmTinh.HeaderText = "Kết quả";
            this.AmTinh.MinimumWidth = 6;
            this.AmTinh.Name = "AmTinh";
            this.AmTinh.Width = 125;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cmbcongty);
            this.groupBox2.Controls.Add(this.rbduongtinh);
            this.groupBox2.Controls.Add(this.rbamtinh);
            this.groupBox2.Controls.Add(this.txtslxn);
            this.groupBox2.Controls.Add(this.txthoten);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Location = new System.Drawing.Point(12, 189);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(375, 289);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Thông tin xét nghiệm";
            // 
            // cmbcongty
            // 
            this.cmbcongty.FormattingEnabled = true;
            this.cmbcongty.Items.AddRange(new object[] {
            "HI TECH WIRES ASIA",
            "SẢN  XUẤT THƯƠNG MẠI DƯỢC PHẨM THÀNH NAM",
            "VISION INTERNATIONAL"});
            this.cmbcongty.Location = new System.Drawing.Point(100, 200);
            this.cmbcongty.Name = "cmbcongty";
            this.cmbcongty.Size = new System.Drawing.Size(178, 24);
            this.cmbcongty.TabIndex = 3;
            // 
            // rbduongtinh
            // 
            this.rbduongtinh.AutoSize = true;
            this.rbduongtinh.Location = new System.Drawing.Point(100, 150);
            this.rbduongtinh.Name = "rbduongtinh";
            this.rbduongtinh.Size = new System.Drawing.Size(91, 20);
            this.rbduongtinh.TabIndex = 2;
            this.rbduongtinh.Text = "Dương tính";
            this.rbduongtinh.UseVisualStyleBackColor = true;
            // 
            // rbamtinh
            // 
            this.rbamtinh.AutoSize = true;
            this.rbamtinh.Checked = true;
            this.rbamtinh.Location = new System.Drawing.Point(100, 120);
            this.rbamtinh.Name = "rbamtinh";
            this.rbamtinh.Size = new System.Drawing.Size(71, 20);
            this.rbamtinh.TabIndex = 2;
            this.rbamtinh.TabStop = true;
            this.rbamtinh.Text = "Âm tính";
            this.rbamtinh.UseVisualStyleBackColor = true;
            // 
            // txtslxn
            // 
            this.txtslxn.Location = new System.Drawing.Point(100, 80);
            this.txtslxn.Name = "txtslxn";
            this.txtslxn.Size = new System.Drawing.Size(71, 22);
            this.txtslxn.TabIndex = 1;
            this.txtslxn.Text = "1";
            this.txtslxn.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txthoten
            // 
            this.txthoten.Location = new System.Drawing.Point(100, 36);
            this.txthoten.Name = "txthoten";
            this.txthoten.Size = new System.Drawing.Size(178, 22);
            this.txthoten.TabIndex = 1;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(7, 200);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(55, 16);
            this.label6.TabIndex = 0;
            this.label6.Text = "Công ty:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(7, 120);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(55, 16);
            this.label5.TabIndex = 0;
            this.label5.Text = "Kết quả:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(7, 80);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(44, 16);
            this.label4.TabIndex = 0;
            this.label4.Text = "SLXN:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(7, 40);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 16);
            this.label3.TabIndex = 0;
            this.label3.Text = "Họ Tên:";
            // 
            // btnupdate
            // 
            this.btnupdate.Location = new System.Drawing.Point(203, 484);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(75, 23);
            this.btnupdate.TabIndex = 4;
            this.btnupdate.Text = "Cập nhật";
            this.btnupdate.UseVisualStyleBackColor = true;
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.chứcNăngToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1109, 28);
            this.menuStrip1.TabIndex = 4;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // chứcNăngToolStripMenuItem
            // 
            this.chứcNăngToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.danhSáchNhânViênDươngTínhToolStripMenuItem,
            this.danhSáchCTYĐaTestTheoYCToolStripMenuItem,
            this.toolStripSeparator1,
            this.xuấtBáoCáoToolStripMenuItem});
            this.chứcNăngToolStripMenuItem.Name = "chứcNăngToolStripMenuItem";
            this.chứcNăngToolStripMenuItem.Size = new System.Drawing.Size(93, 24);
            this.chứcNăngToolStripMenuItem.Text = "Chức năng";
            // 
            // danhSáchNhânViênDươngTínhToolStripMenuItem
            // 
            this.danhSáchNhânViênDươngTínhToolStripMenuItem.Name = "danhSáchNhânViênDươngTínhToolStripMenuItem";
            this.danhSáchNhânViênDươngTínhToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.danhSáchNhânViênDươngTínhToolStripMenuItem.Size = new System.Drawing.Size(328, 26);
            this.danhSáchNhânViênDươngTínhToolStripMenuItem.Text = "Danh sách nhân viên dương tính";
            // 
            // danhSáchCTYĐaTestTheoYCToolStripMenuItem
            // 
            this.danhSáchCTYĐaTestTheoYCToolStripMenuItem.Name = "danhSáchCTYĐaTestTheoYCToolStripMenuItem";
            this.danhSáchCTYĐaTestTheoYCToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F2;
            this.danhSáchCTYĐaTestTheoYCToolStripMenuItem.Size = new System.Drawing.Size(328, 26);
            this.danhSáchCTYĐaTestTheoYCToolStripMenuItem.Text = "Danh sách CTY đa test theo Y/C";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(325, 6);
            // 
            // xuấtBáoCáoToolStripMenuItem
            // 
            this.xuấtBáoCáoToolStripMenuItem.Name = "xuấtBáoCáoToolStripMenuItem";
            this.xuấtBáoCáoToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Right)));
            this.xuấtBáoCáoToolStripMenuItem.Size = new System.Drawing.Size(328, 26);
            this.xuấtBáoCáoToolStripMenuItem.Text = "Xuất Báo Cáo";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1109, 553);
            this.Controls.Add(this.btnupdate);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Quản lý xét nghiệm";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn HoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn SoLanXN;
        private System.Windows.Forms.DataGridViewTextBoxColumn AmTinh;
        private System.Windows.Forms.TextBox txtcccd;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox cmbcongty;
        private System.Windows.Forms.RadioButton rbduongtinh;
        private System.Windows.Forms.RadioButton rbamtinh;
        private System.Windows.Forms.TextBox txtslxn;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem chứcNăngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem danhSáchNhânViênDươngTínhToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem danhSáchCTYĐaTestTheoYCToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem xuấtBáoCáoToolStripMenuItem;
        private System.Windows.Forms.Button btnfind;
        private System.Windows.Forms.TextBox txthoten;
    }
}

