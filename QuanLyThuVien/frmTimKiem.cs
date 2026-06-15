using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class frmTimKiem : Form
    {
        public frmTimKiem() { InitializeComponent(); }

        private void frmTimKiem_Load(object sender, EventArgs e)
        {
            foreach (DataGridView dgv in new[] { dgvKetQua, dgvLichSu })
            {
                dgv.ReadOnly = true;
                dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgv.AllowUserToAddRows = false;
            }
            cboLoaiTim.SelectedIndex = 0;
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string tk = "%" + txtTuKhoa.Text + "%";

            switch (cboLoaiTim.SelectedIndex)
            {
                case 0:
                    dgvKetQua.DataSource = KetNoi.GetDataTable(
                        @"SELECT maDocGia AS [Mã], hoTen AS [Họ tên],
                          loaiDocGia AS [Loại], soDienThoai AS [SĐT],
                          ngayDangKy AS [Ngày ĐK]
                          FROM DocGia
                          WHERE hoTen LIKE @tk OR maDocGia LIKE @tk",
                        new[] { new SqlParameter("@tk", tk) });
                    break;
                case 1:
                    dgvKetQua.DataSource = KetNoi.GetDataTable(
                        @"SELECT maSach AS [Mã], tenSach AS [Tên sách],
                          tacGia AS [Tác giả], theLoai AS [Thể loại],
                          soLuongCon AS [Còn lại]
                          FROM Sach
                          WHERE tenSach LIKE @tk OR tacGia LIKE @tk
                          OR theLoai LIKE @tk OR maSach LIKE @tk",
                        new[] { new SqlParameter("@tk", tk) });
                    break;
                case 2:
                    dgvKetQua.DataSource = KetNoi.GetDataTable(
                        @"SELECT pm.maPhieu AS [Mã phiếu],
                          dg.hoTen AS [Độc giả], s.tenSach AS [Tên sách],
                          pm.ngayMuon AS [Ngày mượn],
                          pm.ngayHenTra AS [Hẹn trả],
                          pm.trangThai AS [Trạng thái]
                          FROM PhieuMuon pm
                          JOIN DocGia dg ON pm.maDocGia=dg.maDocGia
                          JOIN ChiTietMuon ct ON pm.maPhieu=ct.maPhieu
                          JOIN Sach s ON ct.maSach=s.maSach
                          WHERE pm.maPhieu LIKE @tk OR dg.hoTen LIKE @tk
                          OR s.tenSach LIKE @tk",
                        new[] { new SqlParameter("@tk", tk) });
                    break;
            }

            lblKetQua.Text = dgvKetQua.Rows.Count + " kết quả";
            dgvLichSu.DataSource = null;
        }

        // Click vào độc giả → hiện lịch sử mượn
        private void dgvKetQua_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (cboLoaiTim.SelectedIndex == 0) // Tìm độc giả
            {
                string ma = dgvKetQua.Rows[e.RowIndex].Cells[0].Value.ToString().Trim();
                dgvLichSu.DataSource = KetNoi.GetDataTable(
                    @"SELECT pm.maPhieu AS [Mã phiếu],
              s.tenSach AS [Tên sách],
              pm.ngayMuon AS [Ngày mượn],
              pm.ngayHenTra AS [Hẹn trả],
              pm.ngayTraThuc AS [Ngày trả],
              pm.trangThai AS [Trạng thái]
              FROM PhieuMuon pm
              JOIN ChiTietMuon ct ON pm.maPhieu=ct.maPhieu
              JOIN Sach s ON ct.maSach=s.maSach
              WHERE pm.maDocGia=@ma
              ORDER BY pm.ngayMuon DESC",
                    new[] { new SqlParameter("@ma", ma) });
            }
            else if (cboLoaiTim.SelectedIndex == 2) // Tìm phiếu mượn
            {
                // Click vào phiếu → hiện chi tiết sách trong phiếu đó
                string maPhieu = dgvKetQua.Rows[e.RowIndex].Cells[0].Value.ToString().Trim();
                dgvLichSu.DataSource = KetNoi.GetDataTable(
                    @"SELECT s.maSach AS [Mã sách],
              s.tenSach AS [Tên sách],
              s.tacGia AS [Tác giả],
              ct.soLuongMuon AS [Số lượng]
              FROM ChiTietMuon ct
              JOIN Sach s ON ct.maSach=s.maSach
              WHERE ct.maPhieu=@mp",
                    new[] { new SqlParameter("@mp", maPhieu) });
            }
            else
            {
                dgvLichSu.DataSource = null; // Tìm sách thì không hiện lịch sử
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtTuKhoa.Clear();
            dgvKetQua.DataSource = null;
            dgvLichSu.DataSource = null;
            lblKetQua.Text = "";
        }

        // Nhấn Enter = nhấn Tìm
        private void txtTuKhoa_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) btnTim_Click(sender, e);
        }

        private void cboLoaiTim_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}