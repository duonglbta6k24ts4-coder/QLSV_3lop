
using System;
using System.Drawing;
using System.Windows.Forms;
using BLL.DTO;
using BLL.Services;

namespace Baitapbuoi04
{
    public partial class Form1 : Form
    {
        // Khởi tạo Service
        private readonly StudentService studentService = new StudentService();
        private readonly ClassService classService = new ClassService();

        // Các điều khiển giao diện
        private TextBox txtHoTen = new TextBox();
        private TextBox txtDiem = new TextBox();
        private TextBox txtTenLop = new TextBox();

        private ComboBox cboLop = new ComboBox();

        private Button btnThem = new Button();
        private Button btnSua = new Button();
        private Button btnXoa = new Button();
        private Button btnTaiLai = new Button();
        private Button btnLocLop = new Button();
        private Button btnThemLop = new Button();

        private DataGridView dgvSinhVien = new DataGridView();
        private Label lblTrangThai = new Label();

        private int? maSinhVienChon = null;

        public Form1()
        {
            InitializeComponent();
            TaoGiaoDien();

            Load += Form1_Load;

            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnTaiLai.Click += btnTaiLai_Click;
            btnLocLop.Click += btnLocLop_Click;
            btnThemLop.Click += btnThemLop_Click;

            dgvSinhVien.SelectionChanged += dgvSinhVien_SelectionChanged;
        }

        // ================= GIAO DIỆN =================

        private void TaoGiaoDien()
        {
            Text = "QUẢN LÝ SINH VIÊN VÀ LỚP HỌC";
            Size = new Size(1000, 680);
            StartPosition = FormStartPosition.CenterScreen;

            ThemLabel("QUẢN LÝ SINH VIÊN", 350, 20, 18, true);

            ThemLabel("Họ tên:", 40, 80);
            txtHoTen.SetBounds(130, 75, 250, 30);

            ThemLabel("Điểm:", 40, 120);
            txtDiem.SetBounds(130, 115, 250, 30);

            ThemLabel("Lớp:", 40, 160);
            cboLop.SetBounds(130, 155, 250, 30);
            cboLop.DropDownStyle = ComboBoxStyle.DropDownList;

            Button[] dsNut =
            {
                btnThem, btnSua, btnXoa,
                btnTaiLai, btnLocLop
            };

            string[] tenNut =
            {
                "Thêm", "Sửa", "Xóa",
                "Tải lại", "Lọc theo lớp"
            };

            for (int i = 0; i < dsNut.Length; i++)
            {
                dsNut[i].Text = tenNut[i];
                dsNut[i].SetBounds(40 + i * 155, 205, 135, 35);
            }

            ThemLabel("THÊM LỚP HỌC", 40, 265, 11, true);

            ThemLabel("Tên lớp:", 40, 305);
            txtTenLop.SetBounds(130, 300, 250, 30);

            btnThemLop.Text = "Thêm lớp";
            btnThemLop.SetBounds(400, 298, 120, 35);

            dgvSinhVien.SetBounds(40, 355, 900, 220);
            dgvSinhVien.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.AllowUserToAddRows = false;

            lblTrangThai.SetBounds(40, 590, 900, 30);
            lblTrangThai.Text = "Sẵn sàng";

            Controls.AddRange(new Control[]
            {
                txtHoTen, txtDiem, cboLop,
                btnThem, btnSua, btnXoa,
                btnTaiLai, btnLocLop,
                txtTenLop, btnThemLop,
                dgvSinhVien, lblTrangThai
            });
        }

        private void ThemLabel(
            string noiDung, int x, int y,
            int coChu = 10, bool inDam = false)
        {
            Label lbl = new Label
            {
                Text = noiDung,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font(
                    "Arial",
                    coChu,
                    inDam ? FontStyle.Bold : FontStyle.Regular)
            };

            Controls.Add(lbl);
        }

        // ================= TẢI DỮ LIỆU =================

        private void Form1_Load(object sender, EventArgs e)
        {
            TaiDanhSachLop();
            TaiDanhSach();
        }

        private void TaiDanhSachLop()
        {
            try
            {
                cboLop.DataSource = classService.GetAll();
                cboLop.DisplayMember = "Name";
                cboLop.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                ThongBaoLoi(ex);
            }
        }

        private void TaiDanhSach()
        {
            try
            {
                var danhSach = studentService.GetAll();

                dgvSinhVien.DataSource = null;
                dgvSinhVien.DataSource = danhSach;

                DinhDangBang();
                lblTrangThai.Text =
                    $"Đã tải {danhSach.Count} sinh viên.";
            }
            catch (Exception ex)
            {
                ThongBaoLoi(ex);
            }
        }

        private void DinhDangBang()
        {
            if (dgvSinhVien.Columns.Count == 0)
                return;

            dgvSinhVien.Columns["Id"].HeaderText = "Mã sinh viên";
            dgvSinhVien.Columns["FullName"].HeaderText = "Họ tên";
            dgvSinhVien.Columns["Grade"].HeaderText = "Điểm";
            dgvSinhVien.Columns["ClassId"].Visible = false;
            dgvSinhVien.Columns["ClassName"].HeaderText = "Tên lớp";
        }

        // ================= THÊM LỚP =================

        private void btnThemLop_Click(object sender, EventArgs e)
        {
            try
            {
                classService.Add(new ClassDTO
                {
                    Name = txtTenLop.Text.Trim()
                });

                txtTenLop.Clear();
                TaiDanhSachLop();

                lblTrangThai.Text = "Thêm lớp thành công!";
            }
            catch (Exception ex)
            {
                ThongBaoLoi(ex);
            }
        }

        // ================= THÊM SINH VIÊN =================

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (!KiemTraDuLieu(out double diem))
                    return;

                studentService.Add(new StudentDTO
                {
                    FullName = txtHoTen.Text.Trim(),
                    Grade = diem,
                    ClassId = Convert.ToInt32(cboLop.SelectedValue)
                });

                LamMoiNhapLieu();
                TaiDanhSach();

                lblTrangThai.Text = "Thêm sinh viên thành công!";
            }
            catch (Exception ex)
            {
                ThongBaoLoi(ex);
            }
        }

        // ================= SỬA SINH VIÊN =================

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (maSinhVienChon == null)
                {
                    MessageBox.Show("Vui lòng chọn sinh viên!");
                    return;
                }

                if (!KiemTraDuLieu(out double diem))
                    return;

                studentService.Update(new StudentDTO
                {
                    Id = maSinhVienChon.Value,
                    FullName = txtHoTen.Text.Trim(),
                    Grade = diem,
                    ClassId = Convert.ToInt32(cboLop.SelectedValue)
                });

                TaiDanhSach();
                lblTrangThai.Text = "Cập nhật thành công!";
            }
            catch (Exception ex)
            {
                ThongBaoLoi(ex);
            }
        }

        // ================= XÓA SINH VIÊN =================

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maSinhVienChon == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên!");
                return;
            }

            DialogResult ketQua = MessageBox.Show(
                "Bạn có chắc muốn xóa sinh viên?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQua != DialogResult.Yes)
                return;

            try
            {
                studentService.Delete(maSinhVienChon.Value);

                LamMoiNhapLieu();
                TaiDanhSach();

                lblTrangThai.Text = "Xóa thành công!";
            }
            catch (Exception ex)
            {
                ThongBaoLoi(ex);
            }
        }

        // ================= LỌC THEO LỚP =================

        private void btnLocLop_Click(object sender, EventArgs e)
        {
            if (cboLop.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn lớp!");
                return;
            }

            try
            {
                int maLop = Convert.ToInt32(cboLop.SelectedValue);
                var ketQua = studentService.GetByClass(maLop);

                dgvSinhVien.DataSource = null;
                dgvSinhVien.DataSource = ketQua;

                DinhDangBang();

                lblTrangThai.Text =
                    $"Tìm thấy {ketQua.Count} sinh viên.";
            }
            catch (Exception ex)
            {
                ThongBaoLoi(ex);
            }
        }

        // ================= TẢI LẠI =================

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            LamMoiNhapLieu();
            TaiDanhSachLop();
            TaiDanhSach();
        }

        // ================= CHỌN SINH VIÊN =================

        private void dgvSinhVien_SelectionChanged(
            object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem
                is StudentDTO sv)
            {
                maSinhVienChon = sv.Id;
                txtHoTen.Text = sv.FullName;
                txtDiem.Text = sv.Grade.ToString();
                cboLop.SelectedValue = sv.ClassId;
            }
        }

        // ================= HÀM HỖ TRỢ =================

        private bool KiemTraDuLieu(out double diem)
        {
            diem = 0;

            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                return false;
            }

            if (!double.TryParse(txtDiem.Text, out diem)
                || diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm phải từ 0 đến 10!");
                return false;
            }

            if (cboLop.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn lớp!");
                return false;
            }

            return true;
        }

        private void LamMoiNhapLieu()
        {
            maSinhVienChon = null;

            txtHoTen.Clear();
            txtDiem.Clear();

            dgvSinhVien.ClearSelection();
        }

        private void ThongBaoLoi(Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "Thông báo lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
