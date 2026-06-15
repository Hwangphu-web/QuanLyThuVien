using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class frmThongKe : Form
    {
        public frmThongKe() { InitializeComponent(); }

        private void frmThongKe_Load(object sender, EventArgs e)
        {
            dgvThongKe.ReadOnly = true;
            dgvThongKe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvThongKe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThongKe.AllowUserToAddRows = false;
            txtThang.Text = DateTime.Now.Month.ToString();
            txtNam.Text = DateTime.Now.Year.ToString();
            cboLoaiBaoCao.SelectedIndex = 0;
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            int thang = int.TryParse(txtThang.Text, out int th) ? th : DateTime.Now.Month;
            int nam = int.TryParse(txtNam.Text, out int n) ? n : DateTime.Now.Year;

            switch (cboLoaiBaoCao.SelectedIndex)
            {
                case 0: // Sách mượn nhiều nhất
                    dgvThongKe.DataSource = KetNoi.GetDataTable(
                        @"SELECT s.tenSach AS [Tên sách],
                  s.tacGia AS [Tác giả], COUNT(*) AS [Lần mượn]
                  FROM ChiTietMuon ct
                  JOIN Sach s ON ct.maSach = s.maSach
                  JOIN PhieuMuon pm ON ct.maPhieu = pm.maPhieu
                  WHERE MONTH(pm.ngayMuon) = @thang
                  AND YEAR(pm.ngayMuon) = @nam
                  GROUP BY s.tenSach, s.tacGia
                  ORDER BY COUNT(*) DESC",
                        new SqlParameter[] {
                    new SqlParameter("@thang", thang),
                    new SqlParameter("@nam",   nam) });
                    lblTong.Text = $"Tháng {thang}/{nam} — {dgvThongKe.Rows.Count} đầu sách";
                    break;

                case 1: // Phí phạt chưa nộp — chỉ hiện phiếu ĐÃ TRẢ nhưng chưa nộp phạt
                    dgvThongKe.DataSource = KetNoi.GetDataTable(
                        @"SELECT dg.hoTen        AS [Họ tên],
                  dg.soDienThoai         AS [SĐT],
                  pp.maPhieu             AS [Mã phiếu],
                  pp.soNgayTre           AS [Ngày trễ],
                  pp.soTienPhat          AS [Tiền phạt],
                  pm.ngayTraThuc         AS [Ngày trả thực]
                  FROM PhiPhat pp
                  JOIN DocGia dg   ON pp.maDocGia = dg.maDocGia
                  JOIN PhieuMuon pm ON pp.maPhieu  = pm.maPhieu
                  WHERE RTRIM(pp.trangThaiNop) = N'Chưa nộp'
                  AND   RTRIM(pm.trangThai)    = N'Đã trả'
                  ORDER BY pp.soTienPhat DESC", null);

                    object chuaNop = KetNoi.ExecuteScalar(
                        @"SELECT ISNULL(SUM(pp.soTienPhat), 0)
                  FROM PhiPhat pp
                  JOIN PhieuMuon pm ON pp.maPhieu = pm.maPhieu
                  WHERE RTRIM(pp.trangThaiNop) = N'Chưa nộp'
                  AND   RTRIM(pm.trangThai)    = N'Đã trả'");
                    lblTong.Text = "Tổng chưa thu: " +
                        Convert.ToDecimal(chuaNop).ToString("N0") + " VNĐ";
                    break;

                case 2: // Đã nộp phạt — chỉ hiện phiếu ĐÃ TRẢ và đã nộp phạt
                    dgvThongKe.DataSource = KetNoi.GetDataTable(
                        @"SELECT dg.hoTen        AS [Họ tên],
                  pp.maPhieu             AS [Mã phiếu],
                  pp.soNgayTre           AS [Ngày trễ],
                  pp.soTienPhat          AS [Tiền phạt],
                  pm.ngayTraThuc         AS [Ngày trả thực]
                  FROM PhiPhat pp
                  JOIN DocGia dg    ON pp.maDocGia = dg.maDocGia
                  JOIN PhieuMuon pm ON pp.maPhieu  = pm.maPhieu
                  WHERE RTRIM(pp.trangThaiNop) = N'Đã nộp'
                  AND   RTRIM(pm.trangThai)    = N'Đã trả'
                  ORDER BY pm.ngayTraThuc DESC", null);

                    object daNop = KetNoi.ExecuteScalar(
                        @"SELECT ISNULL(SUM(pp.soTienPhat), 0)
                  FROM PhiPhat pp
                  JOIN PhieuMuon pm ON pp.maPhieu = pm.maPhieu
                  WHERE RTRIM(pp.trangThaiNop) = N'Đã nộp'
                  AND   RTRIM(pm.trangThai)    = N'Đã trả'");
                    lblTong.Text = "Tổng đã thu: " +
                        Convert.ToDecimal(daNop).ToString("N0") + " VNĐ";
                    break;

                case 3: // Doanh thu theo năm
                    dgvThongKe.DataSource = KetNoi.GetDataTable(
                        @"SELECT MONTH(pm.ngayMuon)          AS [Tháng],
                  COUNT(DISTINCT pm.maPhieu)          AS [Lượt mượn],
                  ISNULL(SUM(pp.soTienPhat), 0)       AS [Phí phạt thu được]
                  FROM PhieuMuon pm
                  LEFT JOIN PhiPhat pp ON pm.maPhieu = pp.maPhieu
                    AND RTRIM(pp.trangThaiNop) = N'Đã nộp'
                    AND RTRIM(pm.trangThai)    = N'Đã trả'
                  WHERE YEAR(pm.ngayMuon) = @nam
                  GROUP BY MONTH(pm.ngayMuon)
                  ORDER BY MONTH(pm.ngayMuon)",
                        new[] { new SqlParameter("@nam", nam) });
                    lblTong.Text = $"Thống kê năm {nam}";
                    break;
            }
        }

        // Đánh dấu đã nộp phạt
        private void btnDanhDaNop_Click(object sender, EventArgs e)
        {
            if (dgvThongKe.SelectedRows.Count == 0)
            { MessageBox.Show("Chọn dòng cần đánh dấu!"); return; }

            // Lấy theo index cột thay vì tên cột
            DataGridViewRow row = dgvThongKe.SelectedRows[0];

            // Tìm cột có chứa mã phiếu — thử từng cột
            string maPhieu = "";
            foreach (DataGridViewCell cell in row.Cells)
            {
                if (cell.Value != null)
                {
                    string val = cell.Value.ToString().Trim();
                    // Mã phiếu thường bắt đầu bằng "PM"
                    if (val.StartsWith("PM"))
                    {
                        maPhieu = val;
                        break;
                    }
                }
            }

            if (maPhieu == "")
            {
                MessageBox.Show("Không tìm thấy mã phiếu!\n" +
                    "Vui lòng chọn báo cáo 'Phí phạt chưa nộp' trước.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Xác nhận đã nộp phí phạt phiếu: " + maPhieu + "?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                == DialogResult.Yes)
            {
                try
                {
                    KetNoi.ExecuteNonQuery(
                        "UPDATE PhiPhat SET trangThaiNop=N'Đã nộp' WHERE maPhieu=@mp",
                        new[] { new SqlParameter("@mp", maPhieu) });
                    MessageBox.Show("Cập nhật thành công!");
                    btnXem_Click(sender, e); // Load lại
                }
                catch (Exception ex)
                { MessageBox.Show("Lỗi: " + ex.Message); }
            }
        }
    }
}