using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class frmDocGia : Form
    {
        public frmDocGia() { InitializeComponent(); }

        private void frmDocGia_Load(object sender, EventArgs e)
        {
            CauHinhGrid();
            LoadDuLieu();

            // ── Giới hạn ngày sinh: 6 - 100 tuổi ──────────
            dtpNgaySinh.MinDate = DateTime.Today.AddYears(-100);
            dtpNgaySinh.MaxDate = DateTime.Today.AddYears(-18);
            dtpNgaySinh.Value = DateTime.Today.AddYears(-20);

            // ── Ngày đăng ký: từ hôm nay trở đi ───────────
            dtpNgayDangKy.MinDate = DateTime.Today;
            dtpNgayDangKy.MaxDate = DateTime.Today.AddYears(10);
            dtpNgayDangKy.Value = DateTime.Today;
        }

        void CauHinhGrid()
        {
            dgvDanhSach.ReadOnly = true;
            dgvDanhSach.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDanhSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDanhSach.AllowUserToAddRows = false;
            dgvDanhSach.MultiSelect = false;
        }

        void LoadDuLieu(string tuKhoa = "")
        {
            // Sử dụng RTRIM để Grid hiển thị mã sạch, không chứa khoảng trắng thừa của NCHAR(10)
            string sql = @"SELECT RTRIM(maDocGia) AS [Mã ĐG],
                           hoTen AS [Họ tên],
                           loaiDocGia AS [Loại],
                           soDienThoai AS [SĐT],
                           ngayDangKy AS [Ngày ĐK]
                           FROM DocGia
                           WHERE hoTen LIKE @tk OR maDocGia LIKE @tk
                           ORDER BY maDocGia";
            dgvDanhSach.DataSource = KetNoi.GetDataTable(sql,
                new[] { new SqlParameter("@tk", "%" + tuKhoa + "%") });
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            LoadDuLieu(txtTimKiem.Text);
        }

        private void dgvDanhSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string ma = dgvDanhSach.Rows[e.RowIndex].Cells[0].Value.ToString().Trim();

            DataTable dt = KetNoi.GetDataTable(
                "SELECT * FROM DocGia WHERE maDocGia=@ma",
                new[] { new SqlParameter("@ma", ma) });

            if (dt.Rows.Count == 0) return;
            DataRow r = dt.Rows[0];

            txtMaDocGia.Text = r["maDocGia"].ToString().Trim();
            txtHoTen.Text = r["hoTen"].ToString();
            txtCMND.Text = r["cmnd"].ToString();
            txtDiaChi.Text = r["diaChi"].ToString();
            cboGioiTinh.Text = r["gioiTinh"].ToString().Trim();
            txtSDT.Text = r["soDienThoai"].ToString();
            txtEmail.Text = r["email"].ToString();
            cboLoaiDocGia.Text = r["loaiDocGia"].ToString().Trim();

            if (r["ngaySinh"] != DBNull.Value)
                dtpNgaySinh.Value = Convert.ToDateTime(r["ngaySinh"]);
            if (r["ngayDangKy"] != DBNull.Value)
                dtpNgayDangKy.Value = Convert.ToDateTime(r["ngayDangKy"]);
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtMaDocGia.Text.Trim() == "" || txtHoTen.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập Mã và Họ tên!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Giải pháp an toàn nhất: Viết tường minh danh sách cột nhận dữ liệu để không bị lệch thứ tự mảng
            string sql = @"INSERT INTO DocGia (maDocGia, hoTen, cmnd, diaChi, gioiTinh, ngaySinh, soDienThoai, email, ngayDangKy, ngayHetHan, loaiDocGia)
                           VALUES (@ma, @ten, @cmnd, @diachi, @gt, @ns, @sdt, @email, @ngaydk, NULL, @loai)";
            try
            {
                int kq = KetNoi.ExecuteNonQuery(sql, TaoBangThamSo(true)); // Truyền true để tự bù trống cho NCHAR(10)
                if (kq > 0)
                {
                    MessageBox.Show("Thêm độc giả mới thành công!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDuLieu();
                    XoaInput();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể thêm độc giả! Lỗi hệ thống: " + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaDocGia.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng chọn độc giả từ danh sách cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Thêm RTRIM(maDocGia) để ép SQL Server gọt khoảng trắng khi so khớp khóa chính
            string sql = @"UPDATE DocGia SET hoTen=@ten, cmnd=@cmnd,
                           diaChi=@diachi, gioiTinh=@gt, ngaySinh=@ns,
                           soDienThoai=@sdt, email=@email,
                           ngayDangKy=@ngaydk, loaiDocGia=@loai
                           WHERE RTRIM(maDocGia)=@ma";
            try
            {
                int kq = KetNoi.ExecuteNonQuery(sql, TaoBangThamSo(false));
                if (kq > 0)
                {
                    MessageBox.Show("Cập nhật thông tin thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDuLieu();
                    XoaInput();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy độc giả có mã này để chỉnh sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaDocGia.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng chọn độc giả cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa độc giả " + txtHoTen.Text.Trim() + " không?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    // Thêm RTRIM để xử lý dứt điểm kiểu NCHAR(10) khi thực thi lệnh xóa
                    int kq = KetNoi.ExecuteNonQuery(
                        "DELETE FROM DocGia WHERE RTRIM(maDocGia)=@ma",
                        new[] { new SqlParameter("@ma", txtMaDocGia.Text.Trim()) });

                    if (kq > 0)
                    {
                        MessageBox.Show("Xóa độc giả thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDuLieu();
                        XoaInput();
                    }
                }
                catch
                {
                    MessageBox.Show("Không thể xóa độc giả này! Độc giả đang nằm trong danh sách mượn sách hoặc phí phạt.", "Lỗi ràng buộc dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadDuLieu();
            XoaInput();
        }

        // Hàm tạo tham số thông minh: Tự động nhận diện nút bấm để xử lý chuỗi NCHAR(10) cho mã độc giả
        SqlParameter[] TaoBangThamSo(bool laNutThem)
        {
            string maXuLy = laNutThem ? txtMaDocGia.Text.Trim().PadRight(10) : txtMaDocGia.Text.Trim();

            return new SqlParameter[] {
                new SqlParameter("@ma",     maXuLy),
                new SqlParameter("@ten",    txtHoTen.Text.Trim()),
                new SqlParameter("@cmnd",   txtCMND.Text.Trim()),
                new SqlParameter("@diachi", txtDiaChi.Text.Trim()),
                new SqlParameter("@gt",     cboGioiTinh.Text),
                new SqlParameter("@ns",     dtpNgaySinh.Value.Date),
                new SqlParameter("@sdt",    txtSDT.Text.Trim()),
                new SqlParameter("@email",  txtEmail.Text.Trim()),
                new SqlParameter("@ngaydk", dtpNgayDangKy.Value.Date),
                new SqlParameter("@loai",   cboLoaiDocGia.Text)
            };
        }

        void XoaInput()
        {
            txtMaDocGia.Clear(); txtHoTen.Clear(); txtCMND.Clear();
            txtDiaChi.Clear(); txtSDT.Clear(); txtEmail.Clear();
            cboGioiTinh.SelectedIndex = -1;
            cboLoaiDocGia.SelectedIndex = -1;

            // Reset trong khoảng hợp lệ
            dtpNgaySinh.Value = DateTime.Today.AddYears(-20);
            dtpNgayDangKy.Value = DateTime.Today;

            txtMaDocGia.Focus();
        }
    }
}