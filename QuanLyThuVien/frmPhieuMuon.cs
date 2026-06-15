using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;


namespace QuanLyThuVien
{
    public partial class frmPhieuMuon : Form

    {
        private string _maPhieuDangChon = "";
        private DataRow _dataPhieuIn = null;
        private DataTable _dataSachInPhieu = null;
        private System.Windows.Forms.Timer _timerRefresh;
        private int _soPhieuCu = 0; // theo dõi số phiếu để phát hiện phiếu mới
        // ─────────────────────────────────────────────
        //  KHỞI TẠO
        // ─────────────────────────────────────────────
        public frmPhieuMuon()
        {
            InitializeComponent();
        }

        private void frmPhieuMuon_Load(object sender, EventArgs e)
        {
            // Cấu hình DataGridView
            dgvPhieu.ReadOnly = true;
            dgvPhieu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhieu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhieu.AllowUserToAddRows = false;
            dgvPhieu.MultiSelect = false;
            dgvPhieu.BackgroundColor = Color.White;
            dgvPhieu.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
            dgvPhieu.RowHeadersVisible = false;
            dgvPhieu.GridColor = Color.LightSteelBlue;

            // Cấu hình ComboBox lọc
            cboLoc.Items.Clear();
            cboLoc.Items.Add("-- Tất cả --");
            cboLoc.Items.Add("Đang mượn");
            cboLoc.Items.Add("Đã trả");
            cboLoc.Items.Add("Quá hạn");
            cboLoc.SelectedIndex = 0;

            // Ngày mặc định
            dtpNgayMuon.Value = DateTime.Today;
            dtpNgayHen.Value = DateTime.Today.AddDays(14);

            // Reset label
            ResetLabelMuon();
            ResetLabelTra();

            // Tạo mã & load dữ liệu
            TaoMaPhieuTuDong();
            LoadDanhSach();
            cboLoc.SelectedIndex = 0;
            LoadDanhSach();

            // Timer tự refresh 30 giây/lần
            Timer timer = new Timer();
            timer.Interval = 30000;
            timer.Tick += (s, ev) => LoadDanhSach(
                cboLoc.SelectedIndex <= 0 ? "" : cboLoc.Text);
            timer.Start();
            _timerRefresh = new System.Windows.Forms.Timer();
            _timerRefresh.Interval = 5000; // 5 giây/lần
            _timerRefresh.Tick += TimerRefresh_Tick;
            _timerRefresh.Start();

            // Lưu số phiếu hiện tại làm mốc
            _soPhieuCu = LayTongSoPhieu();
        }

        private void frmPhieuMuon_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Dừng timer khi đóng form
            _timerRefresh?.Stop();
            _timerRefresh?.Dispose();

        }

        // ─────────────────────────────────────────────
        //  HELPER: TẠO MÃ PHIẾU TỰ ĐỘNG
        // ─────────────────────────────────────────────
        void TaoMaPhieuTuDong()
        {
            try
            {
                object obj = KetNoi.ExecuteScalar(
                    "SELECT ISNULL(MAX(CAST(SUBSTRING(maPhieu,7,4) AS INT)),0)+1 " +
                    "FROM PhieuMuon WHERE maPhieu LIKE 'PM" + DateTime.Now.Year + "%'");

                int stt = obj != null ? Convert.ToInt32(obj) : 1;
                txtMaPhieu.Text = "PM" + DateTime.Now.Year + stt.ToString().PadLeft(4, '0');
            }
            catch
            {
                txtMaPhieu.Text = "PM" + DateTime.Now.Year + "0001";
            }
        }

        // ─────────────────────────────────────────────
        //  HELPER: LOAD DANH SÁCH PHIẾU
        // ─────────────────────────────────────────────
        void LoadDanhSach(string trangThai = "")
        {
            try
            {
                string sql = @"
                    SELECT
                        pm.maPhieu        AS [Mã phiếu],
                        dg.hoTen          AS [Độc giả],
                        s.tenSach         AS [Tên sách],
                        CONVERT(varchar,pm.ngayMuon,103)   AS [Ngày mượn],
                        CONVERT(varchar,pm.ngayHenTra,103) AS [Hẹn trả],
                        CASE
                            WHEN pm.trangThai = N'Đang mượn'
                             AND CAST(GETDATE() AS DATE) > pm.ngayHenTra
                            THEN N'Quá hạn'
                            ELSE pm.trangThai
                        END AS [Trạng thái]
                    FROM PhieuMuon pm
                    JOIN DocGia       dg ON pm.maDocGia = dg.maDocGia
                    JOIN ChiTietMuon  ct ON pm.maPhieu  = ct.maPhieu
                    JOIN Sach          s ON ct.maSach   = s.maSach
                    WHERE @tt = '' OR pm.trangThai = @tt
                       OR (@tt = N'Quá hạn'
                           AND pm.trangThai = N'Đang mượn'
                           AND CAST(GETDATE() AS DATE) > pm.ngayHenTra)
                    ORDER BY pm.ngayMuon DESC";

                dgvPhieu.DataSource = KetNoi.GetDataTable(sql,
                    new[] { new SqlParameter("@tt", trangThai) });

                // Tô màu cột Trạng thái
                ToMauTrangThai();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void ToMauTrangThai()
        {
            if (dgvPhieu.Columns["Trạng thái"] == null) return;
            int colIdx = dgvPhieu.Columns["Trạng thái"].Index;
            foreach (DataGridViewRow row in dgvPhieu.Rows)
            {
                string tt = row.Cells[colIdx].Value?.ToString() ?? "";
                row.Cells[colIdx].Style.ForeColor =
                    tt == "Đã trả" ? Color.Green :
                    tt == "Quá hạn" ? Color.Red :
                    tt == "Đang mượn" ? Color.DarkOrange : Color.Black;
                row.Cells[colIdx].Style.Font = new Font("Arial", 9, FontStyle.Bold);
            }
        }

        // ─────────────────────────────────────────────
        //  HELPER: RESET LABELS
        // ─────────────────────────────────────────────
        void ResetLabelMuon()
        {
            lblTenDocGia.Text = "";
            lblTenSach.Text = "";
        }

        void ResetLabelTra()
        {
            lblNgayHen.Text = "Hẹn trả: --";
            lblSoNgayTre.Text = "Số ngày trễ: --";
            lblPhiPhat.Text = "Phí phạt: 0 VNĐ";
            lblPhiPhat.ForeColor = Color.Black;
        }

        void XoaInputMuon()
        {
            txtMaDocGia.Clear();
            txtMaSach.Clear();
            ResetLabelMuon();
            dtpNgayMuon.Value = DateTime.Today;
            dtpNgayHen.Value = DateTime.Today.AddDays(14);
        }

        void XoaInputTra()
        {
            txtMaPhieuTra.Clear();
            ResetLabelTra();
        }

        // ─────────────────────────────────────────────
        //  PHẦN LẬP PHIẾU MƯỢN
        // ─────────────────────────────────────────────

        /// <summary>Tìm tên độc giả khi rời khỏi txtMaDocGia</summary>
        private void txtMaDocGia_Leave(object sender, EventArgs e)
        {
            string ma = txtMaDocGia.Text.Trim();
            if (ma == "") { lblTenDocGia.Text = ""; return; }

            try
            {
                object ten = KetNoi.ExecuteScalar(
                    "SELECT hoTen FROM DocGia WHERE maDocGia = @ma",
                    new[] { new SqlParameter("@ma", ma) });

                if (ten != null && ten != DBNull.Value)
                {
                    lblTenDocGia.Text = ten.ToString();
                    lblTenDocGia.ForeColor = Color.DarkGreen;
                }
                else
                {
                    lblTenDocGia.Text = "⚠ Không tìm thấy độc giả!";
                    lblTenDocGia.ForeColor = Color.Red;
                }
            }
            catch (Exception ex)
            {
                lblTenDocGia.Text = "Lỗi: " + ex.Message;
                lblTenDocGia.ForeColor = Color.Red;
            }
        }

        /// <summary>Tìm tên sách khi rời khỏi txtMaSach</summary>
        private void txtMaSach_Leave(object sender, EventArgs e)
        {
            string ma = txtMaSach.Text.Trim();
            if (ma == "") { lblTenSach.Text = ""; return; }

            try
            {
                DataTable dt = KetNoi.GetDataTable(
                    "SELECT tenSach, soLuongCon FROM Sach WHERE maSach = @ma",
                    new[] { new SqlParameter("@ma", ma) });

                if (dt.Rows.Count > 0)
                {
                    int con = Convert.ToInt32(dt.Rows[0]["soLuongCon"]);
                    string tenSach = dt.Rows[0]["tenSach"].ToString();

                    if (con <= 0)
                    {
                        lblTenSach.Text = tenSach + " [HẾT SÁCH]";
                        lblTenSach.ForeColor = Color.Red;
                    }
                    else
                    {
                        lblTenSach.Text = tenSach + $" [Còn: {con}]";
                        lblTenSach.ForeColor = Color.DarkGreen;
                    }
                }
                else
                {
                    lblTenSach.Text = "⚠ Không tìm thấy sách!";
                    lblTenSach.ForeColor = Color.Red;
                }
            }
            catch (Exception ex)
            {
                lblTenSach.Text = "Lỗi: " + ex.Message;
                lblTenSach.ForeColor = Color.Red;
            }
        }

        private void btnTimDG_Click(object sender, EventArgs e)
        {
            txtMaDocGia_Leave(sender, e);
        }

        private void btnTimSach_Click(object sender, EventArgs e)
        {
            txtMaSach_Leave(sender, e);
        }

        /// <summary>
        /// Nút LẬP PHIẾU — kiểm tra hợp lệ, thêm PhieuMuon + ChiTietMuon, cập nhật tồn kho
        /// </summary>
        private void btnLapPhieu_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra nhập đủ
            if (txtMaPhieu.Text.Trim() == "" ||
                txtMaDocGia.Text.Trim() == "" ||
                txtMaSach.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ: Mã phiếu, Mã độc giả, Mã sách!",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Kiểm tra ngày hợp lệ
            if (dtpNgayHen.Value.Date <= dtpNgayMuon.Value.Date)
            {
                MessageBox.Show("Ngày hẹn trả phải sau ngày mượn!",
                    "Ngày không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Kiểm tra độc giả tồn tại
            object tenDG = KetNoi.ExecuteScalar(
                "SELECT hoTen FROM DocGia WHERE maDocGia=@ma",
                new[] { new SqlParameter("@ma", txtMaDocGia.Text.Trim()) });
            if (tenDG == null || tenDG == DBNull.Value)
            {
                MessageBox.Show("Mã độc giả không tồn tại trong hệ thống!",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMaDocGia.Focus();
                return;
            }

            // 4. Kiểm tra sách còn không
            object con = KetNoi.ExecuteScalar(
                "SELECT soLuongCon FROM Sach WHERE maSach=@ma",
                new[] { new SqlParameter("@ma", txtMaSach.Text.Trim()) });
            if (con == null || con == DBNull.Value)
            {
                MessageBox.Show("Mã sách không tồn tại trong hệ thống!",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMaSach.Focus();
                return;
            }
            if (Convert.ToInt32(con) <= 0)
            {
                MessageBox.Show("Sách đã hết trong kho! Không thể lập phiếu.",
                    "Hết sách", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 5. Kiểm tra nợ phạt chưa nộp
            object noPhat = KetNoi.ExecuteScalar(
                "SELECT COUNT(*) FROM PhiPhat WHERE maDocGia=@ma AND trangThaiNop=N'Chưa nộp'",
                new[] { new SqlParameter("@ma", txtMaDocGia.Text.Trim()) });
            if (Convert.ToInt32(noPhat) > 0)
            {
                MessageBox.Show(
                    "Độc giả đang có phí phạt chưa nộp!\nVui lòng thanh toán trước khi mượn sách mới.",
                    "Nợ phạt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 6. Kiểm tra mã phiếu chưa tồn tại
            object existPhieu = KetNoi.ExecuteScalar(
                "SELECT COUNT(*) FROM PhieuMuon WHERE maPhieu=@mp",
                new[] { new SqlParameter("@mp", txtMaPhieu.Text.Trim()) });
            if (Convert.ToInt32(existPhieu) > 0)
            {
                MessageBox.Show("Mã phiếu đã tồn tại! Hệ thống sẽ tự tạo mã mới.",
                    "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TaoMaPhieuTuDong();
                return;
            }

            // 7. Xác nhận lập phiếu
            string thongTinXacNhan =
                $"Xác nhận lập phiếu mượn?\n\n" +
                $"Mã phiếu : {txtMaPhieu.Text.Trim()}\n" +
                $"Độc giả  : {lblTenDocGia.Text}\n" +
                $"Sách     : {lblTenSach.Text}\n" +
                $"Ngày mượn: {dtpNgayMuon.Value:dd/MM/yyyy}\n" +
                $"Hẹn trả  : {dtpNgayHen.Value:dd/MM/yyyy}";

            DialogResult confirm = MessageBox.Show(thongTinXacNhan, "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            // 8. Thực hiện lưu
            try
            {
                // Thêm phiếu mượn
                KetNoi.ExecuteNonQuery(
                    @"INSERT INTO PhieuMuon (maPhieu, maDocGia, ngayMuon, ngayHenTra, ngayTraThuc, trangThai)
                      VALUES (@mp, @mdg, @nm, @nht, NULL, N'Đang mượn')",
                    new SqlParameter[]
                    {
                        new SqlParameter("@mp",  txtMaPhieu.Text.Trim()),
                        new SqlParameter("@mdg", txtMaDocGia.Text.Trim()),
                        new SqlParameter("@nm",  dtpNgayMuon.Value.Date),
                        new SqlParameter("@nht", dtpNgayHen.Value.Date)
                    });

                // Thêm chi tiết mượn
                KetNoi.ExecuteNonQuery(
                    "INSERT INTO ChiTietMuon (maPhieu, maSach, soLuongMuon) VALUES (@mp, @ms, 1)",
                    new SqlParameter[]
                    {
                        new SqlParameter("@mp", txtMaPhieu.Text.Trim()),
                        new SqlParameter("@ms", txtMaSach.Text.Trim())
                    });

                // Trừ tồn kho
                KetNoi.ExecuteNonQuery(
                    "UPDATE Sach SET soLuongCon = soLuongCon - 1 WHERE maSach = @ms",
                    new[] { new SqlParameter("@ms", txtMaSach.Text.Trim()) });

                MessageBox.Show(
                    $"✔ Lập phiếu mượn thành công!\nMã phiếu: {txtMaPhieu.Text.Trim()}",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadDanhSach();
                XoaInputMuon();
                TaoMaPhieuTuDong();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu phiếu: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────────────────────────────
        //  PHẦN TRẢ SÁCH
        // ─────────────────────────────────────────────

        /// <summary>Tìm phiếu và tính phí phạt</summary>
        private void btnTimPhieu_Click(object sender, EventArgs e)
        {
            string maPhieu = txtMaPhieuTra.Text.Trim();
            if (maPhieu == "") return;

            try
            {
                DataTable dt = KetNoi.GetDataTable(
                    "SELECT * FROM PhieuMuon WHERE maPhieu=@mp",
                    new[] { new SqlParameter("@mp", maPhieu) });

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy phiếu mượn!");
                    ResetLabelTra();
                    return;
                }

                DataRow r = dt.Rows[0];
                string trangThai = r["trangThai"].ToString().Trim();
                DateTime ngayHen = Convert.ToDateTime(r["ngayHenTra"]);
                string maDocGia = r["maDocGia"].ToString().Trim();
                int soNgayTre = Math.Max(0, (DateTime.Today - ngayHen).Days);
                decimal phiPhat = soNgayTre * 2000m;

                // Lấy tên độc giả
                object tenDG = KetNoi.ExecuteScalar(
                    "SELECT hoTen FROM DocGia WHERE maDocGia=@ma",
                    new[] { new SqlParameter("@ma", maDocGia) });

                lblNgayHen.Text = $"Hẹn trả: {ngayHen:dd/MM/yyyy}  |  Độc giả: {tenDG}";
                lblSoNgayTre.Text = $"Số ngày trễ: {soNgayTre}";
                lblPhiPhat.Text = $"Phí phạt: {phiPhat:N0} VNĐ";

                lblSoNgayTre.ForeColor = soNgayTre > 0 ? Color.Red : Color.Black;
                lblPhiPhat.ForeColor = phiPhat > 0 ? Color.Red : Color.Green;

                if (trangThai == "Đã trả")
                {
                    lblSoNgayTre.Text = "⚠ Phiếu này đã được trả rồi!";
                    lblSoNgayTre.ForeColor = Color.Orange;
                    dgvSachTrongPhieu.DataSource = null;
                    lblDanhSachSach.Text = "Phiếu đã trả — không có sách";
                    return;
                }

                // ── GỌI LOAD SÁCH TRONG PHIẾU ──────────────
                LoadSachTrongPhieu(maPhieu, ngayHen);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        /// <summary>Thực hiện trả sách</summary>
        private void btnTraSach_Click(object sender, EventArgs e)
        {
            string maPhieu = txtMaPhieuTra.Text.Trim();
            if (maPhieu == "")
            {
                MessageBox.Show("Vui lòng nhập mã phiếu cần trả!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataTable dt = KetNoi.GetDataTable(
                    "SELECT * FROM PhieuMuon WHERE maPhieu = @mp",
                    new[] { new SqlParameter("@mp", maPhieu) });

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy phiếu mượn!",
                        "Không tìm thấy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataRow r = dt.Rows[0];
                string trangThai = r["trangThai"].ToString().Trim();

                if (trangThai == "Đã trả")
                {
                    MessageBox.Show("Phiếu này đã được trả rồi!",
                        "Đã trả", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DateTime ngayHen = Convert.ToDateTime(r["ngayHenTra"]);
                string maDocGia = r["maDocGia"].ToString().Trim();
                int soNgayTre = Math.Max(0, (DateTime.Today - ngayHen).Days);
                decimal phiPhat = soNgayTre * 2000m;

                // Xác nhận trả
                string xacNhan =
                    $"Xác nhận trả sách?\n\n" +
                    $"Mã phiếu : {maPhieu}\n" +
                    $"Ngày hẹn : {ngayHen:dd/MM/yyyy}\n" +
                    $"Ngày trả : {DateTime.Today:dd/MM/yyyy}\n" +
                    $"Trễ hạn  : {soNgayTre} ngày\n" +
                    $"Phí phạt : {phiPhat:N0} VNĐ";

                if (MessageBox.Show(xacNhan, "Xác nhận trả sách",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                // Cập nhật trạng thái phiếu
                KetNoi.ExecuteNonQuery(
                    @"UPDATE PhieuMuon
                      SET ngayTraThuc = @ntt, trangThai = N'Đã trả'
                      WHERE maPhieu = @mp",
                    new SqlParameter[]
                    {
                        new SqlParameter("@ntt", DateTime.Today),
                        new SqlParameter("@mp",  maPhieu)
                    });

                // Hoàn lại số lượng sách
                KetNoi.ExecuteNonQuery(
                    @"UPDATE Sach
                      SET soLuongCon = soLuongCon + 1
                      WHERE maSach IN
                          (SELECT maSach FROM ChiTietMuon WHERE maPhieu = @mp)",
                    new[] { new SqlParameter("@mp", maPhieu) });

                // Ghi phí phạt nếu trễ
                if (soNgayTre > 0)
                {
                    KetNoi.ExecuteNonQuery(
                        @"INSERT INTO PhiPhat (maPhieu, maDocGia, soNgayTre, soTienPhat, trangThaiNop)
                          VALUES (@mp, @mdg, @ngay, @tien, N'Chưa nộp')",
                        new SqlParameter[]
                        {
                            new SqlParameter("@mp",   maPhieu),
                            new SqlParameter("@mdg",  maDocGia),
                            new SqlParameter("@ngay", soNgayTre),
                            new SqlParameter("@tien", phiPhat)
                        });

                    MessageBox.Show(
                        $"✔ Trả sách thành công!\n\n" +
                        $"⚠ Trễ {soNgayTre} ngày.\n" +
                        $"Phí phạt: {phiPhat:N0} VNĐ\n" +
                        $"(Đã ghi vào hồ sơ phạt của độc giả)",
                        "Trả sách – Có phí phạt",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        "✔ Trả sách đúng hạn!\nKhông có phí phạt.",
                        "Trả sách thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadDanhSach();
                XoaInputTra();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi trả sách: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────────────────────────────
        //  LỌC DANH SÁCH
        // ─────────────────────────────────────────────
        private void cboLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            string tt = cboLoc.SelectedIndex <= 0 ? "" : cboLoc.Text;
            LoadDanhSach(tt);
        }

        // ─────────────────────────────────────────────
        //  CLICK VÀO DÒNG TRONG GRID → AUTO ĐIỀN TRẢ SÁCH
        // ─────────────────────────────────────────────
        private void dgvPhieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string maPhieu = dgvPhieu.Rows[e.RowIndex].Cells[0].Value.ToString().Trim();

            // Lấy thông tin phiếu
            DataTable dtPhieu = KetNoi.GetDataTable(
                @"SELECT pm.maPhieu, pm.maDocGia, pm.ngayMuon,
                 pm.ngayHenTra, pm.trangThai, dg.hoTen,
                 dg.soDienThoai, dg.loaiDocGia
          FROM PhieuMuon pm
          JOIN DocGia dg ON pm.maDocGia = dg.maDocGia
          WHERE pm.maPhieu = @mp",
                new[] { new SqlParameter("@mp", maPhieu) });

            if (dtPhieu.Rows.Count == 0) return;
            DataRow r = dtPhieu.Rows[0];

            // Lấy tất cả sách trong phiếu
            DataTable dtSach = KetNoi.GetDataTable(
                @"SELECT ct.maSach, s.tenSach, s.viTri
          FROM ChiTietMuon ct
          JOIN Sach s ON ct.maSach = s.maSach
          WHERE ct.maPhieu = @mp",
                new[] { new SqlParameter("@mp", maPhieu) });

            // ── Điền phần LẬP PHIẾU ──────────────────────
            txtMaPhieu.Text = r["maPhieu"].ToString().Trim();
            txtMaDocGia.Text = r["maDocGia"].ToString().Trim();
            lblTenDocGia.Text = r["hoTen"].ToString();

            if (dtSach.Rows.Count == 1)
            {
                txtMaSach.Text = dtSach.Rows[0]["maSach"].ToString().Trim();
                lblTenSach.Text = dtSach.Rows[0]["tenSach"].ToString();
            }
            else if (dtSach.Rows.Count > 1)
            {
                txtMaSach.Text = "(Nhiều sách)";
                string ds = "";
                foreach (DataRow row in dtSach.Rows)
                    ds += row["maSach"].ToString().Trim() +
                          " – " + row["tenSach"].ToString() + "\n";
                lblTenSach.Text = ds.TrimEnd();
            }

            if (r["ngayMuon"] != DBNull.Value)
                dtpNgayMuon.Value = Convert.ToDateTime(r["ngayMuon"]);
            if (r["ngayHenTra"] != DBNull.Value)
                dtpNgayHen.Value = Convert.ToDateTime(r["ngayHenTra"]);

            // ── Điền phần TRẢ SÁCH ───────────────────────
            txtMaPhieuTra.Text = maPhieu;

            DateTime ngayHen = Convert.ToDateTime(r["ngayHenTra"]);
            int soNgayTre = Math.Max(0, (DateTime.Today - ngayHen).Days);
            decimal phiPhat = soNgayTre * 2000;

            lblNgayHen.Text = "Hẹn trả: " + ngayHen.ToString("dd/MM/yyyy") +
                                " | " + r["hoTen"].ToString();
            lblSoNgayTre.Text = "Số ngày trễ: " + soNgayTre;
            lblPhiPhat.Text = "Phí phạt: " + phiPhat.ToString("N0") + " VNĐ";

            lblSoNgayTre.ForeColor = soNgayTre > 0 ?
                System.Drawing.Color.Red : System.Drawing.Color.Black;
            lblPhiPhat.ForeColor = phiPhat > 0 ?
                System.Drawing.Color.Red : System.Drawing.Color.Green;

            // ── Tự lưu để in ngay ────────────────────────
            _maPhieuDangChon = maPhieu;
            _dataSachInPhieu = dtSach;
            _dataPhieuIn = r;

            // Highlight nút In
            btnInPhieu.BackColor = System.Drawing.Color.DodgerBlue;
            btnInPhieu.ForeColor = System.Drawing.Color.White;
            btnInPhieu.Text = $"🖨 In phiếu {maPhieu}";
            txtMaPhieuTra.Text = maPhieu;
            btnTimPhieu_Click(null, null);
        }

        // ─────────────────────────────────────────────
        //  IN PHIẾU
        // ─────────────────────────────────────────────


        // ─────────────────────────────────────────────
        //  PHÍM TẮT: Enter chuyển focus
        // ─────────────────────────────────────────────
        private void txtMaDocGia_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnTimDG_Click(sender, e); txtMaSach.Focus(); }
        }

        private void txtMaSach_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnTimSach_Click(sender, e); dtpNgayMuon.Focus(); }
        }

        private void txtMaPhieuTra_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnTimPhieu_Click(sender, e); }
        }
        private void btnInPhieu_Click1(object sender, EventArgs e)
        {
            if (txtMaPhieu.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập mã phiếu cần in!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable dtPhieu = KetNoi.GetDataTable(
                @"SELECT pm.maPhieu, pm.ngayMuon, pm.ngayHenTra,
          dg.hoTen, dg.soDienThoai, dg.loaiDocGia,
          s.tenSach, s.tacGia, s.nhaXuatBan, pm.trangThai
          FROM PhieuMuon pm
          JOIN DocGia dg ON pm.maDocGia = dg.maDocGia
          JOIN ChiTietMuon ct ON pm.maPhieu = ct.maPhieu
          JOIN Sach s ON ct.maSach = s.maSach
          WHERE pm.maPhieu = @mp",
                new[] { new SqlParameter("@mp", txtMaPhieu.Text.Trim()) });

            if (dtPhieu.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy phiếu mượn!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRow r = dtPhieu.Rows[0];

            // Tạo PrintDocument
            var pd = new System.Drawing.Printing.PrintDocument();

            // Gắn sự kiện vẽ (giữ nguyên logic vẽ của bạn)
            pd.PrintPage += (s2, pe) =>
            {
                Graphics g = pe.Graphics;
                float y = 40;
                Font fTitle = new Font("Times New Roman", 16, FontStyle.Bold);
                Font fHeader = new Font("Times New Roman", 12, FontStyle.Bold);
                Font fNormal = new Font("Times New Roman", 11, FontStyle.Regular);
                Font fSmall = new Font("Times New Roman", 10, FontStyle.Italic);
                Brush bBlack = Brushes.Black;
                Brush bGray = new SolidBrush(Color.FromArgb(80, 80, 80));
                float pageW = pe.PageBounds.Width;
                float leftM = 60;

                // ── Tiêu đề ────────────────────────────────────────────
                string title1 = "TRƯỜNG ĐẠI HỌC KINH DOANH VÀ CÔNG NGHỆ HÀ NỘI";
                string title2 = "HỆ THỐNG QUẢN LÝ THƯ VIỆN";
                string title3 = "PHIẾU MƯỢN SÁCH";

                g.DrawString(title1, fSmall, bGray,
                    (pageW - g.MeasureString(title1, fSmall).Width) / 2, y); y += 20;
                g.DrawString(title2, fHeader, bBlack,
                    (pageW - g.MeasureString(title2, fHeader).Width) / 2, y); y += 25;
                g.DrawLine(Pens.Black, leftM, y, pageW - leftM, y); y += 10;
                g.DrawString(title3, fTitle, bBlack,
                    (pageW - g.MeasureString(title3, fTitle).Width) / 2, y); y += 35;

                // ── Mã phiếu + Ngày ────────────────────────────────────
                string maPhieu = r["maPhieu"].ToString().Trim();
                string ngayMuon = Convert.ToDateTime(r["ngayMuon"]).ToString("dd/MM/yyyy");
                string ngayHen = Convert.ToDateTime(r["ngayHenTra"]).ToString("dd/MM/yyyy");
                string ngayIn = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

                g.DrawString("Mã phiếu: " + maPhieu, fHeader, bBlack, leftM, y);
                g.DrawString("Ngày in: " + ngayIn, fNormal, bBlack, pageW - 260, y); y += 25;
                g.DrawLine(Pens.LightGray, leftM, y, pageW - leftM, y); y += 15;

                // ── Độc giả ────────────────────────────────────────────
                g.DrawString("THÔNG TIN ĐỘC GIẢ", fHeader, bBlack, leftM, y); y += 22;
                g.DrawString("Họ và tên:    " + r["hoTen"], fNormal, bBlack, leftM, y); y += 20;
                g.DrawString("Loại độc giả: " + r["loaiDocGia"], fNormal, bBlack, leftM, y);
                g.DrawString("SĐT: " + r["soDienThoai"], fNormal, bBlack, pageW / 2, y); y += 20;
                g.DrawLine(Pens.LightGray, leftM, y, pageW - leftM, y); y += 15;

                // ── Sách ───────────────────────────────────────────────
                g.DrawString("THÔNG TIN SÁCH MƯỢN", fHeader, bBlack, leftM, y); y += 22;
                g.DrawString("Tên sách:     " + r["tenSach"], fNormal, bBlack, leftM, y); y += 20;
                g.DrawString("Tác giả:      " + r["tacGia"], fNormal, bBlack, leftM, y); y += 20;
                g.DrawString("Nhà xuất bản: " + r["nhaXuatBan"], fNormal, bBlack, leftM, y); y += 20;
                g.DrawLine(Pens.LightGray, leftM, y, pageW - leftM, y); y += 15;

                // ── Thời hạn ───────────────────────────────────────────
                g.DrawString("THỜI HẠN MƯỢN", fHeader, bBlack, leftM, y); y += 22;
                g.DrawString("Ngày mượn:     " + ngayMuon, fNormal, bBlack, leftM, y); y += 20;
                g.DrawString("Hẹn trả trước: " + ngayHen, fNormal, bBlack, leftM, y); y += 20;
                g.DrawString("Phí phạt trả trễ: 2.000 VNĐ / ngày", fSmall, bGray, leftM, y); y += 30;
                g.DrawLine(new Pen(Color.Black, 2), leftM, y, pageW - leftM, y); y += 20;

                // ── Ký tên ─────────────────────────────────────────────
                float col2 = pageW / 2;
                g.DrawString("Độc giả ký tên", fHeader, bBlack, leftM, y);
                g.DrawString("Thủ thư xác nhận", fHeader, bBlack, col2, y); y += 15;
                g.DrawString("(Ký và ghi rõ họ tên)", fSmall, bGray, leftM, y);
                g.DrawString("(Ký và ghi rõ họ tên)", fSmall, bGray, col2, y); y += 70;
                g.DrawLine(Pens.Black, leftM, y, leftM + 180, y);
                g.DrawLine(Pens.Black, col2, y, col2 + 180, y); y += 20;

                g.DrawLine(Pens.LightGray, leftM, y, pageW - leftM, y); y += 10;
                g.DrawString("* Vui lòng trả sách đúng hạn. Quá hạn sẽ bị phạt 2.000đ/ngày.",
                    fSmall, bGray, leftM, y);

                fTitle.Dispose(); fHeader.Dispose(); fNormal.Dispose(); fSmall.Dispose();
            };

            // ── Chọn đường dẫn lưu PDF ──────────────────────────────
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Lưu phiếu mượn PDF";
                sfd.Filter = "PDF files (*.pdf)|*.pdf";
                sfd.FileName = "PhieuMuon_" + txtMaPhieu.Text.Trim() + ".pdf";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                // Dùng Microsoft Print to PDF (có sẵn trên Windows 10/11)
                pd.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                pd.PrinterSettings.PrintToFile = true;
                pd.PrinterSettings.PrintFileName = sfd.FileName;

                try
                {
                    pd.Print();
                    MessageBox.Show("✔ Xuất PDF thành công!\n" + sfd.FileName,
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Mở file PDF luôn
                    System.Diagnostics.Process.Start(sfd.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xuất PDF: " + ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnInPhieu_Click(object sender, EventArgs e)
        {
            if (_maPhieuDangChon == "" || _dataPhieuIn == null)
            {
                MessageBox.Show("Vui lòng click chọn phiếu trong danh sách trước!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRow r = _dataPhieuIn;
            DataTable dtSach = _dataSachInPhieu;

            System.Drawing.Printing.PrintDocument pd =
                new System.Drawing.Printing.PrintDocument();

            pd.PrintPage += (s2, pe) =>
            {
                Graphics g = pe.Graphics;
                float y = 40;
                float pageW = pe.PageBounds.Width;
                float leftM = 60;

                Font fTitle = new Font("Times New Roman", 16, FontStyle.Bold);
                Font fHeader = new Font("Times New Roman", 12, FontStyle.Bold);
                Font fNormal = new Font("Times New Roman", 11);
                Font fSmall = new Font("Times New Roman", 10, FontStyle.Italic);
                Brush bBlack = Brushes.Black;
                Brush bGray = new SolidBrush(System.Drawing.Color.FromArgb(80, 80, 80));

                // ── Tiêu đề ─────────────────────────────────
                string t1 = "TRƯỜNG ĐẠI HỌC KINH DOANH VÀ CÔNG NGHỆ HÀ NỘI";
                string t2 = "HỆ THỐNG QUẢN LÝ THƯ VIỆN";
                string t3 = "PHIẾU MƯỢN SÁCH";

                g.DrawString(t1, fSmall, bGray,
                    (pageW - g.MeasureString(t1, fSmall).Width) / 2, y); y += 20;
                g.DrawString(t2, fHeader, bBlack,
                    (pageW - g.MeasureString(t2, fHeader).Width) / 2, y); y += 22;
                g.DrawLine(Pens.Black, leftM, y, pageW - leftM, y); y += 8;
                g.DrawString(t3, fTitle, bBlack,
                    (pageW - g.MeasureString(t3, fTitle).Width) / 2, y); y += 38;

                // ── Mã phiếu + Ngày in ───────────────────────
                g.DrawString("Mã phiếu: " + _maPhieuDangChon, fHeader, bBlack, leftM, y);
                g.DrawString("Ngày in: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"),
                    fNormal, bBlack, pageW - 240, y); y += 26;
                g.DrawLine(Pens.LightGray, leftM, y, pageW - leftM, y); y += 12;

                // ── Thông tin độc giả ────────────────────────
                g.DrawString("THÔNG TIN ĐỘC GIẢ", fHeader, bBlack, leftM, y); y += 22;
                g.DrawString("Họ và tên:     " + r["hoTen"].ToString(), fNormal, bBlack, leftM, y); y += 20;
                g.DrawString("Loại thẻ:      " + r["loaiDocGia"].ToString().Trim(),
                    fNormal, bBlack, leftM, y);
                g.DrawString("SĐT: " + r["soDienThoai"].ToString(),
                    fNormal, bBlack, pageW / 2, y); y += 20;
                g.DrawLine(Pens.LightGray, leftM, y, pageW - leftM, y); y += 12;

                // ── Danh sách sách mượn ──────────────────────
                g.DrawString($"SÁCH MƯỢN ({dtSach.Rows.Count} cuốn)", fHeader, bBlack, leftM, y); y += 22;

                int stt = 1;
                foreach (DataRow row in dtSach.Rows)
                {
                    g.DrawString(
                        $"  {stt++}. {row["tenSach"]}  —  Kệ: {row["viTri"]}",
                        fNormal, bBlack, leftM, y);
                    y += 20;
                }

                y += 6;
                g.DrawLine(Pens.LightGray, leftM, y, pageW - leftM, y); y += 12;

                // ── Thời hạn ─────────────────────────────────
                g.DrawString("THỜI HẠN MƯỢN", fHeader, bBlack, leftM, y); y += 22;
                g.DrawString("Ngày mượn:     " +
                    Convert.ToDateTime(r["ngayMuon"]).ToString("dd/MM/yyyy"),
                    fNormal, bBlack, leftM, y); y += 20;
                g.DrawString("Hẹn trả trước: " +
                    Convert.ToDateTime(r["ngayHenTra"]).ToString("dd/MM/yyyy"),
                    fNormal, bBlack, leftM, y); y += 20;
                g.DrawString("Phí phạt trả trễ: 2.000 VNĐ / ngày",
                    fSmall, bGray, leftM, y); y += 30;

                g.DrawLine(new Pen(System.Drawing.Color.Black, 2), leftM, y, pageW - leftM, y); y += 20;

                // ── Ký tên ───────────────────────────────────
                float col2 = pageW / 2;
                g.DrawString("Độc giả ký tên", fHeader, bBlack, leftM, y);
                g.DrawString("Thủ thư xác nhận", fHeader, bBlack, col2, y); y += 15;
                g.DrawString("(Ký và ghi rõ họ tên)", fSmall, bGray, leftM, y);
                g.DrawString("(Ký và ghi rõ họ tên)", fSmall, bGray, col2, y); y += 65;
                g.DrawLine(Pens.Black, leftM, y, leftM + 180, y);
                g.DrawLine(Pens.Black, col2, y, col2 + 180, y);

                fTitle.Dispose(); fHeader.Dispose(); fNormal.Dispose(); fSmall.Dispose();
            };

            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = pd;
            preview.Width = 850;
            preview.Height = 650;
            preview.Text = "Xem trước phiếu — " + _maPhieuDangChon;
            preview.ShowDialog();
        }
        int LayTongSoPhieu()
        {
            try
            {
                object count = KetNoi.ExecuteScalar("SELECT COUNT(*) FROM PhieuMuon");
                return Convert.ToInt32(count);
            }
            catch { return 0; }
        }

        private void TimerRefresh_Tick(object sender, EventArgs e)
        {
            int soPhieuMoi = LayTongSoPhieu();

            if (soPhieuMoi > _soPhieuCu)
            {
                // Có phiếu mới từ Kiosk!
                int soPhieuThem = soPhieuMoi - _soPhieuCu;
                _soPhieuCu = soPhieuMoi;

                // Reload danh sách
                string trangThai = cboLoc.SelectedIndex <= 0 ? "" : cboLoc.Text;
                LoadDanhSach(trangThai);

                // Thông báo nhỏ trên tiêu đề form
                this.Text = $"frmPhieuMuon  ← {soPhieuThem} phiếu mới từ Kiosk!";

                // Chớp màu nút để thủ thư chú ý
                NhapNhayThongBao(soPhieuThem);
            }
            else
            {
                // Không có phiếu mới — vẫn reload âm thầm
                string trangThai = cboLoc.SelectedIndex <= 0 ? "" : cboLoc.Text;
                LoadDanhSach(trangThai);
            }
        }

        async void NhapNhayThongBao(int soPhieu)
        {
            // Chớp label thông báo 3 lần
            for (int i = 0; i < 3; i++)
            {
                lblThongBaoMoi.Text = $"⚡ Có {soPhieu} phiếu mới từ Kiosk!";
                lblThongBaoMoi.ForeColor = System.Drawing.Color.Red;
                lblThongBaoMoi.Visible = true;
                await System.Threading.Tasks.Task.Delay(500);

                lblThongBaoMoi.Visible = false;
                await System.Threading.Tasks.Task.Delay(300);
            }
            lblThongBaoMoi.Visible = true;
            lblThongBaoMoi.ForeColor = System.Drawing.Color.DarkGreen;
            lblThongBaoMoi.Text = $"✓ {soPhieu} phiếu mới từ Kiosk — Click để xem";
        }
        // Tìm theo mã phiếu hoặc tên độc giả
        private void txtTimPhieu_TextChanged(object sender, EventArgs e)
        {
            TimPhieu(txtTimPhieu.Text.Trim());
        }

        private void btnTimPhieuMuon_Click(object sender, EventArgs e)
        {
            TimPhieu(txtTimPhieu.Text.Trim());
        }

        private void btnXoaTim_Click(object sender, EventArgs e)
        {
            txtTimPhieu.Clear();
            cboLoc.SelectedIndex = 0;
            LoadDanhSach();
        }

        void TimPhieu(string tuKhoa)
        {
            if (tuKhoa == "")
            {
                // Không có từ khóa → load lại bình thường
                string tt = cboLoc.SelectedIndex <= 0 ? "" : cboLoc.Text;
                LoadDanhSach(tt);
                return;
            }

            string sql = @"SELECT pm.maPhieu AS [Mã phiếu],
                   dg.hoTen AS [Độc giả],
                   s.tenSach AS [Tên sách],
                   pm.ngayMuon AS [Ngày mượn],
                   pm.ngayHenTra AS [Hẹn trả],
                   pm.trangThai AS [Trạng thái]
                   FROM PhieuMuon pm
                   JOIN DocGia dg ON pm.maDocGia = dg.maDocGia
                   JOIN ChiTietMuon ct ON pm.maPhieu = ct.maPhieu
                   JOIN Sach s ON ct.maSach = s.maSach
                   WHERE pm.maPhieu LIKE @tk
                      OR dg.hoTen LIKE @tk
                      OR pm.maDocGia LIKE @tk
                   ORDER BY pm.ngayMuon DESC";

            var dt = KetNoi.GetDataTable(sql,
                new[] { new SqlParameter("@tk", "%" + tuKhoa + "%") });

            dgvPhieu.DataSource = dt;

            // Tô màu trạng thái
            TomauTrangThai();

            // Hiện số kết quả
            lblThongBaoMoi.Text = $"Tìm thấy: {dt.Rows.Count} phiếu";
            lblThongBaoMoi.ForeColor = System.Drawing.Color.DarkBlue;
            lblThongBaoMoi.Visible = true;
        }
        void TomauTrangThai()
        {
            foreach (DataGridViewRow row in dgvPhieu.Rows)
            {
                if (row.Cells["Trạng thái"].Value == null) continue;
                string tt = row.Cells["Trạng thái"].Value.ToString().Trim();
                switch (tt)
                {
                    case "Quá hạn":
                        row.DefaultCellStyle.ForeColor = System.Drawing.Color.Red;
                        row.DefaultCellStyle.Font = new System.Drawing.Font(
                            dgvPhieu.Font, System.Drawing.FontStyle.Bold);
                        break;
                    case "Đang mượn":
                        row.DefaultCellStyle.ForeColor = System.Drawing.Color.DarkBlue;
                        break;
                    case "Đã trả":
                        row.DefaultCellStyle.ForeColor = System.Drawing.Color.Green;
                        break;
                }
            }
        }
        // ══════════════════════════════════════════════
        // TRẢ TỪNG QUYỂN HOẶC TRẢ HẾT
        // ══════════════════════════════════════════════

        // Load sách trong phiếu khi tìm phiếu
        void TimPhieuVaLoadSach(string maPhieu)
        {
            DataTable dt = KetNoi.GetDataTable(
                "SELECT * FROM PhieuMuon WHERE maPhieu=@mp",
                new[] { new SqlParameter("@mp", maPhieu) });

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy phiếu!");
                return;
            }

            DataRow r = dt.Rows[0];

            if (r["trangThai"].ToString().Trim() == "Đã trả")
            {
                MessageBox.Show("Phiếu này đã được trả rồi!");
                return;
            }

            DateTime ngayHen = Convert.ToDateTime(r["ngayHenTra"]);
            string maDocGia = r["maDocGia"].ToString().Trim();
            int soNgayTre = Math.Max(0, (DateTime.Today - ngayHen).Days);
            decimal phiPhat = soNgayTre * 2000;

            // Điền thông tin phiếu
            lblNgayHen.Text = "Hẹn trả: " + ngayHen.ToString("dd/MM/yyyy") +
                                " | Độc giả: " + KetNoi.ExecuteScalar(
                                    "SELECT hoTen FROM DocGia WHERE maDocGia=@ma",
                                    new[] { new SqlParameter("@ma", maDocGia) });
            lblSoNgayTre.Text = "Số ngày trễ: " + soNgayTre;
            lblPhiPhat.Text = "Phí phạt: " + phiPhat.ToString("N0") + " VNĐ";

            lblSoNgayTre.ForeColor = soNgayTre > 0 ?
                System.Drawing.Color.Red : System.Drawing.Color.Black;
            lblPhiPhat.ForeColor = phiPhat > 0 ?
                System.Drawing.Color.Red : System.Drawing.Color.Green;

            // Load danh sách sách trong phiếu
            LoadSachTrongPhieu(maPhieu, ngayHen);
        }


        // Trả sách đã chọn
        void LoadSachTrongPhieu(string maPhieu, DateTime ngayHen)
        {
            int soNgayTre = Math.Max(0, (DateTime.Today - ngayHen).Days);
            decimal phiMoiCuon = soNgayTre * 2000m;

            string sql = @"SELECT
        ct.maSach   AS [Mã sách],
        s.tenSach   AS [Tên sách],
        s.viTri     AS [Kệ]
        FROM ChiTietMuon ct
        JOIN Sach s ON ct.maSach = s.maSach
        WHERE ct.maPhieu = @mp";

            DataTable dt = KetNoi.GetDataTable(sql,
                new[] { new SqlParameter("@mp", maPhieu) });

            if (!dt.Columns.Contains("Ngày trễ"))
                dt.Columns.Add("Ngày trễ", typeof(int));
            if (!dt.Columns.Contains("Phí phạt (đ)"))
                dt.Columns.Add("Phí phạt (đ)", typeof(decimal));

            foreach (DataRow row in dt.Rows)
            {
                row["Ngày trễ"] = soNgayTre;
                row["Phí phạt (đ)"] = phiMoiCuon;
            }

            dgvSachTrongPhieu.DataSource = dt;
            dgvSachTrongPhieu.ReadOnly = true;
            dgvSachTrongPhieu.AllowUserToAddRows = false;
            dgvSachTrongPhieu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSachTrongPhieu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSachTrongPhieu.MultiSelect = true;

            if (soNgayTre > 0)
                foreach (DataGridViewRow row in dgvSachTrongPhieu.Rows)
                    row.DefaultCellStyle.BackColor = Color.MistyRose;

            lblDanhSachSach.Text = $"Sách trong phiếu ({dt.Rows.Count} cuốn)" +
                (soNgayTre > 0 ? $"  —  Phí: {phiMoiCuon:N0}đ/cuốn" : "");
        }
        private void btnTraTungQuyen_Click(object sender, EventArgs e)
        {
            if (txtMaPhieuTra.Text.Trim() == "")
            { MessageBox.Show("Nhập mã phiếu cần trả!"); return; }

            if (dgvSachTrongPhieu.SelectedRows.Count == 0)
            {
                MessageBox.Show("Chọn sách cần trả!\n(Giữ Ctrl để chọn nhiều dòng)",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maPhieu = txtMaPhieuTra.Text.Trim();
            string dsSach = "";
            decimal tongPhi = 0;

            foreach (DataGridViewRow row in dgvSachTrongPhieu.SelectedRows)
            {
                dsSach += $"\n  • {row.Cells["Tên sách"].Value}";
                tongPhi += Convert.ToDecimal(row.Cells["Phí phạt (đ)"].Value);
            }

            string confirm = $"Xác nhận trả {dgvSachTrongPhieu.SelectedRows.Count} cuốn:{dsSach}";
            if (tongPhi > 0) confirm += $"\n\n⚠ Phí phạt: {tongPhi:N0} VNĐ";

            if (MessageBox.Show(confirm, "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                bool traHet = dgvSachTrongPhieu.SelectedRows.Count
                           == dgvSachTrongPhieu.Rows.Count;

                foreach (DataGridViewRow row in dgvSachTrongPhieu.SelectedRows)
                {
                    string maSach = row.Cells["Mã sách"].Value.ToString().Trim();

                    KetNoi.ExecuteNonQuery(
                        "UPDATE Sach SET soLuongCon=soLuongCon+1 WHERE maSach=@ms",
                        new[] { new SqlParameter("@ms", maSach) });

                    if (!traHet)
                        KetNoi.ExecuteNonQuery(
                            "DELETE FROM ChiTietMuon WHERE maPhieu=@mp AND maSach=@ms",
                            new SqlParameter[] {
                        new SqlParameter("@mp", maPhieu),
                        new SqlParameter("@ms", maSach)
                            });
                }

                if (traHet)
                {
                    KetNoi.ExecuteNonQuery(
                        "UPDATE PhieuMuon SET ngayTraThuc=@ntt, trangThai=N'Đã trả' WHERE maPhieu=@mp",
                        new SqlParameter[] {
                    new SqlParameter("@ntt", DateTime.Today),
                    new SqlParameter("@mp",  maPhieu)
                        });

                    if (tongPhi > 0)
                    {
                        DataTable dtP = KetNoi.GetDataTable(
                            "SELECT maDocGia FROM PhieuMuon WHERE maPhieu=@mp",
                            new[] { new SqlParameter("@mp", maPhieu) });
                        string maDG = dtP.Rows[0]["maDocGia"].ToString().Trim();
                        int ngayTre = Convert.ToInt32(
                            dgvSachTrongPhieu.SelectedRows[0].Cells["Ngày trễ"].Value);

                        object existed = KetNoi.ExecuteScalar(
                            "SELECT COUNT(*) FROM PhiPhat WHERE maPhieu=@mp",
                            new[] { new SqlParameter("@mp", maPhieu) });

                        if (Convert.ToInt32(existed) == 0)
                            KetNoi.ExecuteNonQuery(
                                "INSERT INTO PhiPhat VALUES(@mp,@ma,@ngay,@tien,N'Chưa nộp')",
                                new SqlParameter[] {
                            new SqlParameter("@mp",   maPhieu),
                            new SqlParameter("@ma",   maDG),
                            new SqlParameter("@ngay", ngayTre),
                            new SqlParameter("@tien", tongPhi)
                                });
                    }

                    string kq = "✔ Trả sách thành công!";
                    if (tongPhi > 0)
                        kq += $"\nPhí phạt: {tongPhi:N0} VNĐ → Đã ghi vào hệ thống.";
                    MessageBox.Show(kq, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    XoaInputTra();
                    dgvSachTrongPhieu.DataSource = null;
                    lblDanhSachSach.Text = "";
                }
                else
                {
                    MessageBox.Show(
                        $"✔ Trả {dgvSachTrongPhieu.SelectedRows.Count} cuốn thành công!\n" +
                        "Phiếu vẫn còn hiệu lực cho các sách chưa trả.",
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    DataTable dtP = KetNoi.GetDataTable(
                        "SELECT ngayHenTra FROM PhieuMuon WHERE maPhieu=@mp",
                        new[] { new SqlParameter("@mp", maPhieu) });
                    LoadSachTrongPhieu(maPhieu,
                        Convert.ToDateTime(dtP.Rows[0]["ngayHenTra"]));
                }

                LoadDanhSach();
            }
            catch (Exception ex)
            { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        // ── Trả hết tất cả ──
        private void btnTraHetTat_Click(object sender, EventArgs e)
        {
            if (txtMaPhieuTra.Text.Trim() == "")
            { MessageBox.Show("Nhập mã phiếu cần trả!"); return; }

            dgvSachTrongPhieu.SelectAll();
            btnTraTungQuyen_Click(null, null);
        }

    }
}
