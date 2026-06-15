using System;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class frmMain : Form
    {
        public frmMain() { InitializeComponent(); }

        private void frmMain_Load(object sender, EventArgs e)
        {
            LoadDashboard();
        }

        void LoadDashboard()
        {
            try
            {
                object dangMuon = KetNoi.ExecuteScalar(
                    "SELECT COUNT(*) FROM PhieuMuon WHERE RTRIM(trangThai) = N'Đang mượn'");
                lblDangMuon.Text = "Đang mượn: " + Convert.ToInt32(dangMuon);

                object quaHan = KetNoi.ExecuteScalar(
                    "SELECT COUNT(*) FROM PhieuMuon " +
                    "WHERE RTRIM(trangThai) = N'Đang mượn' " +
                    "AND CAST(ngayHenTra AS DATE) < CAST(GETDATE() AS DATE)");
                lblQuaHan.Text = "Quá hạn: " + Convert.ToInt32(quaHan);

                // Sửa lại: chỉ tính phiếu ĐÃ TRẢ nhưng chưa nộp phạt
                object phi = KetNoi.ExecuteScalar(
                    @"SELECT ISNULL(SUM(pp.soTienPhat), 0)
              FROM PhiPhat pp
              JOIN PhieuMuon pm ON pp.maPhieu = pm.maPhieu
              WHERE RTRIM(pp.trangThaiNop) = N'Chưa nộp'
              AND   RTRIM(pm.trangThai)    = N'Đã trả'");
                lblPhiPhat.Text = "Phí phạt chưa thu: " +
                    Convert.ToDecimal(phi).ToString("N0") + " VNĐ";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi dashboard: " + ex.Message);
            }
        }

        private void btnDocGia_Click(object sender, EventArgs e)
        {
            this.Hide();
            new frmDocGia().ShowDialog();
            this.Show();
            LoadDashboard();
        }

        private void btnSach_Click(object sender, EventArgs e)
        {
            this.Hide();
            new frmSach().ShowDialog();
            this.Show();
            LoadDashboard();
        }

        private void btnMuonTra_Click(object sender, EventArgs e)
        {
            this.Hide();
            new frmPhieuMuon().ShowDialog();
            this.Show();
            LoadDashboard();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            this.Hide();
            new frmTimKiem().ShowDialog();
            this.Show();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            this.Hide();
            new frmThongKe().ShowDialog();
            this.Show();
            LoadDashboard();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
                new frmDangNhap().Show();
            }
        }

        private void lblDangMuon_Click(object sender, EventArgs e)
        {

        }

        private void lblQuaHan_Click(object sender, EventArgs e)
        {

        }

        private void lblPhiPhat_Click(object sender, EventArgs e)
        {

        }
            private void btnTatKiosk_Click(object sender, EventArgs e)
        {
            // Tìm process KioskThuVien đang chạy và kill
            var processes = System.Diagnostics.Process.GetProcessesByName("KioskThuVien");
            if (processes.Length == 0)
            {
                MessageBox.Show("Kiosk không đang chạy!");
                return;
            }

            if (MessageBox.Show("Xác nhận tắt Kiosk?", "Xác nhận",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                foreach (var p in processes)
                    p.Kill();
                MessageBox.Show("Đã tắt Kiosk!");
            }
        }
    }
}