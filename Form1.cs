using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;

namespace KiemtraGiuaKi
{
    public partial class Form1 : Form
    {
        private List<NHANVIEN> _employees;
        private bool _isTyping;
        private bool _suppressSelectionHandling;
        public Form1()
        {
            InitializeComponent();

            this.groupBox2.Enabled = true;

            this.cmbcongty.DropDownStyle = ComboBoxStyle.DropDownList;
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.SelectionChanged += DataGridView1_SelectionChanged;
            this.txtcccd.Enter += (s, e) => _isTyping = true;
            this.txtcccd.Leave += (s, e) => _isTyping = false;

            var btnFind = this.Controls.Find("btnfind", true).FirstOrDefault() as Button;
            if (btnFind != null)
            {
                btnFind.Click += BtnFind_Click;
            }
            var btnUpdate = this.Controls.Find("btnupdate", true).FirstOrDefault() as Button;
            if (btnUpdate != null)
            {
                btnUpdate.Click += BtnUpdate_Click;
            }

            try
            {
                this.danhSáchNhânViênDươngTínhToolStripMenuItem.Click += DanhSachDuongTinh_Click;
            }
            catch
            {
            }

            LoadDataFromDb();
        }

        private void LoadDataFromDb()
        {
            try
            {
                using (var ctx = new Model1())
                {
                    Debug.WriteLine("Connection string: " + ctx.Database.Connection.ConnectionString);
                    ctx.Database.Log = s => Debug.WriteLine(s);

                    if (!ctx.Database.Exists())
                    {
                        MessageBox.Show("Không thể kết nối tới database. Kiểm tra connection string trong App.config.", "Kết nối thất bại");
                        return;
                    }

                    _suppressSelectionHandling = true;

                    _employees = ctx.NHANVIENs.AsNoTracking().ToList();
                    var companies = ctx.CONGTies.AsNoTracking().ToList();
                    cmbcongty.DataSource = companies;
                    cmbcongty.DisplayMember = "TenCty";
                    cmbcongty.ValueMember = "MaCty";

                    if (cmbcongty.Items.Count > 1)
                    {
                        cmbcongty.SelectedIndex = 1;
                    }
                    else if (cmbcongty.Items.Count > 0)
                    {
                        cmbcongty.SelectedIndex = 0;
                    }
                    else
                    {
                        cmbcongty.SelectedIndex = -1;
                    }

                    dataGridView1.Rows.Clear();
                    foreach (var emp in _employees)
                    {
                        var resultText = emp.AmTinh ? "Âm Tính" : "+";
                        var rowIndex = dataGridView1.Rows.Add(emp.ID, emp.HoTen, emp.SoLanXN, resultText);
                        dataGridView1.Rows[rowIndex].Tag = emp;
                    }
                    if (dataGridView1.Rows.Count > 0)
                    {
                        dataGridView1.Rows[0].Selected = true;
                    }
                    txtcccd.Text = string.Empty;
                    _suppressSelectionHandling = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi truy vấn");
            }
        }

        private void DataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (_isTyping || _suppressSelectionHandling)
                return;

            if (dataGridView1.SelectedRows.Count == 0)
                return;

            var row = dataGridView1.SelectedRows[0];
            var emp = row.Tag as NHANVIEN;
            if (emp == null)
                return;

            FillDetailControls(emp);
        }

        private void FillDetailControls(NHANVIEN emp)
        {
            txtcccd.Text = emp.ID ?? string.Empty;
            txthoten.Text = emp.HoTen ?? string.Empty;
            txtslxn.Text = emp.SoLanXN.ToString();
            rbamtinh.Checked = emp.AmTinh;
            rbduongtinh.Checked = !emp.AmTinh;
            if (!string.IsNullOrEmpty(emp.MaCty))
            {
                cmbcongty.SelectedValue = emp.MaCty;
            }
            else
            {
                cmbcongty.SelectedIndex = -1;
            }
        }

        private void BtnFind_Click(object sender, EventArgs e)
        {
            var input = txtcccd.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrEmpty(input) || !input.All(char.IsDigit))
            {
                MessageBox.Show("ID chỉ là  các kí tự số", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtcccd.Focus();
                return;
            }
            if (!(input.Length == 12 || input.Length == 9))
            {
                MessageBox.Show("Vui  lòng nhập CCCD hoặc CMND", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtcccd.Focus();
                return;
            }

            if (_employees == null || _employees.Count == 0)
            {
                MessageBox.Show("Dữ liệu nhân viên rỗng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var emp = _employees.FirstOrDefault(x => string.Equals(x.ID?.Trim(), input, StringComparison.OrdinalIgnoreCase));
            if (emp != null)
            {
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.Tag == emp)
                    {
                        txtcccd.Parent?.Focus();
                        row.Selected = true;
                        dataGridView1.FirstDisplayedScrollingRowIndex = row.Index;

                        FillDetailControls(emp);
                        return;
                    }
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy nhân viên với CCCD/CMND này.", "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.groupBox2.Enabled = true;
                txthoten.Text = string.Empty;
                txtslxn.Text = "1";

                if (cmbcongty.Items.Count > 2)
                {
                    cmbcongty.SelectedIndex = 2;
                }
                else if (cmbcongty.Items.Count > 0)
                {
                    cmbcongty.SelectedIndex = cmbcongty.Items.Count - 1;
                }
                else
                {
                    cmbcongty.SelectedIndex = -1;
                }

                rbamtinh.Checked = true;
                rbduongtinh.Checked = false;
                txthoten.Focus();
            }
        }
        private void DanhSachDuongTinh_Click(object sender, EventArgs e)
        {
            if (_employees == null)
            {
                MessageBox.Show("Dữ liệu nhân viên rỗng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var positives = _employees.Where(x => x != null && !x.AmTinh).ToList(); // AmTinh == false => DƯƠNG TÍNH

            _suppressSelectionHandling = true;
            dataGridView1.Rows.Clear();

            foreach (var emp in positives)
            {
                var resultText = emp.AmTinh ? "Âm Tính" : "+";
                var rowIndex = dataGridView1.Rows.Add(emp.ID, emp.HoTen, emp.SoLanXN, resultText);
                dataGridView1.Rows[rowIndex].Tag = emp;
            }

            if (dataGridView1.Rows.Count > 0)
                dataGridView1.Rows[0].Selected = true;
            else
                MessageBox.Show("Không có nhân viên dương tính.", "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);

            _suppressSelectionHandling = false;
        }
        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            var inputId = txtcccd.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(inputId))
            {
                MessageBox.Show("Vui lòng nhập CCCD/CMND trước khi cập nhật.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtcccd.Focus();
                return;
            }

            var name = txthoten.Text?.Trim() ?? string.Empty;
            int soLan = 1;
            int.TryParse(txtslxn.Text?.Trim(), out soLan);
            var amTinh = rbamtinh.Checked;
            var selectedMaCty = cmbcongty.SelectedValue?.ToString();

            try
            {
                using (var ctx = new Model1())
                {
                    var existing = ctx.NHANVIENs.FirstOrDefault(x => x.ID == inputId);

                    if (existing == null)
                    {
                        var newEmp = new NHANVIEN
                        {
                            ID = inputId,
                            HoTen = name,
                            SoLanXN = soLan,
                            AmTinh = amTinh,
                            MaCty = selectedMaCty ?? string.Empty
                        };
                        ctx.NHANVIENs.Add(newEmp);
                        ctx.SaveChanges();

                        MessageBox.Show("Thêm mới thành công!", "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        existing.HoTen = name;
                        existing.SoLanXN = soLan;
                        existing.AmTinh = amTinh;
                        existing.MaCty = selectedMaCty ?? existing.MaCty;

                        ctx.Entry(existing).State = EntityState.Modified;
                        ctx.SaveChanges();

                        MessageBox.Show("Cập nhật thành công!", "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                LoadDataFromDb();

                ResetToInitialState();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Lỗi khi cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetToInitialState()
        {
            _suppressSelectionHandling = true;

            this.groupBox2.Enabled = false;
            txtcccd.Text = string.Empty;
            txthoten.Text = string.Empty;
            txtslxn.Text = string.Empty;
            rbamtinh.Checked = true;
            rbduongtinh.Checked = false;
            if (cmbcongty.Items.Count > 0)
            {
                cmbcongty.SelectedIndex = 0;
            }
            else
            {
                cmbcongty.SelectedIndex = -1;
            }
            _suppressSelectionHandling = false;
        }
    }
}
