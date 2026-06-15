using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace KioskThuVien
{
    public partial class frmKiosk : Form
    {
        // ── Biến toàn cục ──────────────────────────────
        private DataTable dtSachDaChon = new DataTable();
        private int soNgayMuon = 14;
        private int giHanSach = 3;

        public frmKiosk()
        {
            InitializeComponent();
        }

        private void frmKiosk_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            this.TopMost = true;

            // Giới hạn ngày sinh
            dtpNgaySinh.MaxDate = DateTime.Today.AddYears(-18);
            dtpNgaySinh.MinDate = DateTime.Today.AddYears(-51);
            dtpNgaySinh.Value = DateTime.Today.AddYears(-20);

            // Load các tab
            LoadSach();
            cboTheLoai.SelectedIndex = 0;
            KhoiTaoTabMuon();
        }

        // ══════════════════════════════════════════════
        // CHẶN PHÍM TẮT THOÁT
        // ══════════════════════════════════════════════
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing ||
                e.CloseReason == CloseReason.TaskManagerClosing)
                e.Cancel = true;
            base.OnFormClosing(e);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // ── Tổ hợp bí mật Ctrl+Alt+Q → mở hộp thoại tắt ──
            if (keyData == (Keys.Control | Keys.Alt | Keys.Q))
            {
                string matKhau = Microsoft.VisualBasic.Interaction.InputBox(
                    "Nhập mật khẩu quản trị để thoát:",
                    "Xác nhận thoát", "");

                if (matKhau == "admin123") // ← đặt mật khẩu tùy ý
                {
                    System.Environment.Exit(0); // tắt hoàn toàn
                }
                return true;
            }

            // Chặn các phím khác
            if (keyData == (Keys.Alt | Keys.F4)) return true;
            if (keyData == (Keys.Alt | Keys.Tab)) return true;
            if (keyData == Keys.LWin || keyData == Keys.RWin) return true;
            if (keyData == (Keys.Control | Keys.Escape)) return true;
            if (keyData == Keys.Escape) return true;
            return base.ProcessCmdKey(ref msg, keyData);
        }
        // ══════════════════════════════════════════════
        // TAB 1: TÌM KIẾM SÁCH
        // ══════════════════════════════════════════════
        void LoadSach(string tuKhoa = "", string theLoai = "")
        {
            // Thêm maSach LIKE @tk vào đây để sửa cho TAB 1
            string sql = @"SELECT maSach AS [Mã],
                  tenSach AS [Tên sách], tacGia AS [Tác giả],
                  theLoai AS [Thể loại], viTri AS [Vị trí kệ],
                  soLuongCon AS [Còn lại]
                  FROM Sach
                  WHERE (maSach LIKE @tk OR tenSach LIKE @tk OR tacGia LIKE @tk OR theLoai LIKE @tk)
                  AND (@tl = '' OR theLoai = @tl)
                  ORDER BY tenSach";
            try
            {
                dgvSach.DataSource = KetNoi.GetDataTable(sql, new SqlParameter[] {
            new SqlParameter("@tk", "%" + tuKhoa + "%"),
            new SqlParameter("@tl", theLoai)
        });
                lblSoKetQua.Text = $"Tìm thấy: {dgvSach.Rows.Count} cuốn sách";
            }
            catch { lblSoKetQua.Text = "Lỗi kết nối cơ sở dữ liệu!"; }
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string tl = cboTheLoai.SelectedIndex <= 0 ? "" : cboTheLoai.Text;
            LoadSach(txtTimKiem.Text, tl);
        }

        private void cboTheLoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            string tl = cboTheLoai.SelectedIndex <= 0 ? "" : cboTheLoai.Text;
            LoadSach(txtTimKiem.Text, tl);
        }

        private void dgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string ma = dgvSach.Rows[e.RowIndex].Cells[0].Value.ToString().Trim();
            DataTable dt = KetNoi.GetDataTable(
                "SELECT * FROM Sach WHERE maSach=@ma",
                new[] { new SqlParameter("@ma", ma) });
            if (dt.Rows.Count == 0) return;
            DataRow r = dt.Rows[0];

            lblChiTietTen.Text = r["tenSach"].ToString();
            lblChiTietTacGia.Text = "Tác giả: " + r["tacGia"].ToString();
            lblChiTietNXB.Text = "NXB: " + r["nhaXuatBan"].ToString();
            lblChiTietKe.Text = "Vị trí kệ: " + r["viTri"].ToString();

            int con = Convert.ToInt32(r["soLuongCon"]);
            int total = Convert.ToInt32(r["soLuong"]);
            lblChiTietSL.Text = $"Còn lại: {con} / {total} cuốn";
            lblChiTietSL.ForeColor = con == 0 ?
                System.Drawing.Color.Red : System.Drawing.Color.Green;

            panelChiTiet.Visible = true;
        }

        private void btnDongChiTiet_Click(object sender, EventArgs e)
        {
            panelChiTiet.Visible = false;
        }

        // ══════════════════════════════════════════════
        // TAB 2: ĐĂNG KÝ THẺ
        // ══════════════════════════════════════════════
        private void btnDangKy_Click(object sender, EventArgs e)
        {
            if (txtHoTen.Text.Trim() == "" || txtCMND.Text.Trim() == "" ||
                txtSDT.Text.Trim() == "" || txtDiaChi.Text.Trim() == "" ||
                cboLoaiDG.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng điền đầy đủ các trường bắt buộc (*) !",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int tuoi = DateTime.Today.Year - dtpNgaySinh.Value.Year;
            if (DateTime.Today < dtpNgaySinh.Value.AddYears(tuoi)) tuoi--;
            if (tuoi < 18 || tuoi > 51)
            {
                MessageBox.Show($"Tuổi của bạn ({tuoi} tuổi) không hợp lệ!\n" +
                    "Độ tuổi đăng ký thẻ phải từ 18 đến 51 tuổi.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            object existed = KetNoi.ExecuteScalar(
                "SELECT COUNT(*) FROM DocGia WHERE cmnd=@cmnd",
                new[] { new SqlParameter("@cmnd", txtCMND.Text.Trim()) });
            if (Convert.ToInt32(existed) > 0)
            {
                MessageBox.Show("CMND/CCCD này đã có thẻ thư viện!\n" +
                    "Vui lòng chuyển sang tab 'Tra cứu thẻ của tôi'.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            object maxMa = KetNoi.ExecuteScalar(
                @"SELECT ISNULL(MAX(CAST(SUBSTRING(maDocGia,3,LEN(maDocGia)) AS INT)),0)+1
                  FROM DocGia WHERE maDocGia LIKE 'DG%'
                  AND ISNUMERIC(SUBSTRING(maDocGia,3,LEN(maDocGia)))=1");
            string maDG = "DG" + maxMa.ToString().PadLeft(3, '0');
            DateTime ngayDK = DateTime.Today;
            DateTime hanThe = ngayDK.AddYears(1);

            string sql = @"INSERT INTO DocGia VALUES
                (@ma,@ten,@cmnd,@dc,@gt,@ns,@sdt,@email,@ngaydk,@hanthetv,@loai)";
            try
            {
                KetNoi.ExecuteNonQuery(sql, new SqlParameter[] {
                    new SqlParameter("@ma",      maDG),
                    new SqlParameter("@ten",     txtHoTen.Text.Trim()),
                    new SqlParameter("@cmnd",    txtCMND.Text.Trim()),
                    new SqlParameter("@dc",      txtDiaChi.Text.Trim()),
                    new SqlParameter("@gt",      cboGioiTinh.Text),
                    new SqlParameter("@ns",      dtpNgaySinh.Value.Date),
                    new SqlParameter("@sdt",     txtSDT.Text.Trim()),
                    new SqlParameter("@email",   txtEmail.Text.Trim()),
                    new SqlParameter("@ngaydk",  ngayDK),
                    new SqlParameter("@hanthetv",hanThe),
                    new SqlParameter("@loai",    cboLoaiDG.Text)
                });

                lblMaDG.Text = "Mã độc giả:   " + maDG;
                lblTenDG.Text = "Họ tên:           " + txtHoTen.Text.Trim();
                lblLoaiDG.Text = "Loại thẻ:        " + cboLoaiDG.Text;
                lblNgayDK.Text = "Ngày đăng ký: " + ngayDK.ToString("dd/MM/yyyy");
                lblHanThe.Text = "Hạn thẻ:         " + hanThe.ToString("dd/MM/yyyy");

                panelDangKyForm.Visible = false;
                panelThanhCong.Visible = true;
            }
            catch (Exception ex)
            { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnDangKyMoi_Click(object sender, EventArgs e)
        {
            panelThanhCong.Visible = false;
            panelDangKyForm.Visible = true;
            txtHoTen.Clear(); txtCMND.Clear();
            txtSDT.Clear(); txtEmail.Clear(); txtDiaChi.Clear();
            cboLoaiDG.SelectedIndex = -1;
            cboGioiTinh.SelectedIndex = -1;
            dtpNgaySinh.Value = DateTime.Today.AddYears(-20);
        }

        // ══════════════════════════════════════════════
        // TAB 3: TRA CỨU THẺ
        // ══════════════════════════════════════════════
        private void btnTraCuu_Click(object sender, EventArgs e)
        {
            if (txtTraCuu.Text.Trim() == "") return;

            DataTable dt = KetNoi.GetDataTable(
                @"SELECT * FROM DocGia
          WHERE maDocGia=@val OR cmnd=@val OR soDienThoai=@val",
                new[] { new SqlParameter("@val", txtTraCuu.Text.Trim()) });

            if (dt.Rows.Count == 0)
            {
                panelTraCuu.Visible = false;
                lblTraCuuKQ.Text = "Không tìm thấy thẻ!";
                lblTraCuuKQ.ForeColor = System.Drawing.Color.Red;
                _maDGHienTai = "";
                HienThiAnh(null);
                return;
            }

            DataRow r = dt.Rows[0];
            _maDGHienTai = r["maDocGia"].ToString().Trim(); // ← lưu mã ĐG

            lblTC_Ten.Text = r["hoTen"].ToString();
            lblTC_Ma.Text = "Mã độc giả: " + _maDGHienTai;
            lblTC_Loai.Text = "Loại thẻ: " + r["loaiDocGia"].ToString().Trim();
            lblTC_SDT.Text = "SĐT: " + r["soDienThoai"].ToString();
            lblTC_NgayDK.Text = "Ngày ĐK: " +
                Convert.ToDateTime(r["ngayDangKy"]).ToString("dd/MM/yyyy");

            object dmuon = KetNoi.ExecuteScalar(
                "SELECT COUNT(*) FROM PhieuMuon WHERE maDocGia=@ma AND trangThai=N'Đang mượn'",
                new[] { new SqlParameter("@ma", _maDGHienTai) });
            lblTC_Muon.Text = "Đang mượn: " + dmuon + " cuốn";

            object phi = KetNoi.ExecuteScalar(
                @"SELECT ISNULL(SUM(soTienPhat),0) FROM PhiPhat
          WHERE maDocGia=@ma AND trangThaiNop=N'Chưa nộp'",
                new[] { new SqlParameter("@ma", _maDGHienTai) });
            decimal phiPhat = Convert.ToDecimal(phi);
            lblTC_PhiPhat.Text = phiPhat > 0
                ? $"Phí phạt: {phiPhat:N0} VNĐ (chưa nộp)" : "Phí phạt: Không có";
            lblTC_PhiPhat.ForeColor = phiPhat > 0 ?
                System.Drawing.Color.Red : System.Drawing.Color.Green;

            // ── Load ảnh từ CSDL ─────────────────────────
            byte[] anhBytes = r["anhDocGia"] as byte[];
            HienThiAnh(anhBytes);

            lblTraCuuKQ.Text = "";
            panelTraCuu.Visible = true;
        }

        private void btnXoaTraCuu_Click(object sender, EventArgs e)
        {
            txtTraCuu.Clear();
            panelTraCuu.Visible = false;
            lblTraCuuKQ.Text = "";
        }

        // ══════════════════════════════════════════════
        // TAB 4: TỰ MƯỢN SÁCH — CLICK ĐỂ CHỌN
        // ══════════════════════════════════════════════
        void KhoiTaoTabMuon()
        {
            dtSachDaChon.Columns.Clear();
            dtSachDaChon.Columns.Add("MaSach", typeof(string));
            dtSachDaChon.Columns.Add("TenSach", typeof(string));
            dtSachDaChon.Columns.Add("TheLoai", typeof(string));
            dtSachDaChon.Columns.Add("ViTri", typeof(string));

            dgvMuon_TatCaSach.ReadOnly = true;
            dgvMuon_TatCaSach.AllowUserToAddRows = false;
            dgvMuon_TatCaSach.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMuon_TatCaSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMuon_TatCaSach.MultiSelect = false;
            dgvMuon_TatCaSach.Cursor = Cursors.Hand;

            dgvMuon_DaSachChon.DataSource = dtSachDaChon;
            dgvMuon_DaSachChon.ReadOnly = true;
            dgvMuon_DaSachChon.AllowUserToAddRows = false;
            dgvMuon_DaSachChon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMuon_DaSachChon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMuon_DaSachChon.MultiSelect = false;

            lblMuon_NgayMuon.Text = "Ngày mượn: " + DateTime.Today.ToString("dd/MM/yyyy");
            lblMuon_NgayHen.Text = "Hẹn trả: --";

            LoadSachDeChon();
        }

        void LoadSachDeChon(string tuKhoa = "", string theLoai = "")
        {
            string sql = @"SELECT maSach AS [Mã], tenSach AS [Tên sách],
                   tacGia AS [Tác giả], theLoai AS [Thể loại],
                   viTri AS [Kệ], soLuongCon AS [Còn lại]
                   FROM Sach
                   WHERE soLuongCon > 0
                   AND (maSach LIKE @tk OR tenSach LIKE @tk OR tacGia LIKE @tk)
                   AND (@tl = '' OR theLoai = @tl)
                   ORDER BY theLoai, tenSach";
            try
            {
                dgvMuon_TatCaSach.DataSource = KetNoi.GetDataTable(sql, new SqlParameter[] {
            new SqlParameter("@tk", "%" + tuKhoa + "%"),
            new SqlParameter("@tl", theLoai)
        });
                foreach (DataGridViewRow row in dgvMuon_TatCaSach.Rows)
                {
                    if (row.Cells["Còn lại"].Value == null) continue;
                    if (Convert.ToInt32(row.Cells["Còn lại"].Value) <= 2)
                        row.DefaultCellStyle.ForeColor = System.Drawing.Color.OrangeRed;
                }
            }
            catch { }
        }

        private void btnMuon_TimDG_Click(object sender, EventArgs e)
        {
            TimDocGiaMuon();
        }

        void TimDocGiaMuon()
        {
            string input = txtMuon_MaDG.Text.Trim();
            if (input == "") return;

            DataTable dt = KetNoi.GetDataTable(
                "SELECT * FROM DocGia WHERE RTRIM(maDocGia)=@v OR cmnd=@v OR soDienThoai=@v",
                new[] { new SqlParameter("@v", input) });

            if (dt.Rows.Count == 0)
            {
                lblMuon_TenDG.Text = "Không tìm thấy độc giả!";
                lblMuon_TenDG.ForeColor = System.Drawing.Color.Red;
                lblMuon_LoaiDG.Text = "";
                lblMuon_ConLai.Text = "";
                return;
            }

            DataRow r = dt.Rows[0];
            string loai = r["loaiDocGia"].ToString().Trim();

            switch (loai)
            {
                case "Giáo viên": giHanSach = 5; soNgayMuon = 30; break;
                case "Sinh viên": giHanSach = 3; soNgayMuon = 14; break;
                default: giHanSach = 2; soNgayMuon = 7; break;
            }

            object dangMuon = KetNoi.ExecuteScalar(
                @"SELECT COUNT(*) FROM ChiTietMuon ct
                  JOIN PhieuMuon pm ON ct.maPhieu=pm.maPhieu
                  WHERE pm.maDocGia=@ma AND pm.trangThai=N'Đang mượn'",
                new[] { new SqlParameter("@ma", r["maDocGia"].ToString().Trim()) });

            object noPhat = KetNoi.ExecuteScalar(
                "SELECT ISNULL(SUM(soTienPhat),0) FROM PhiPhat WHERE maDocGia=@ma AND trangThaiNop=N'Chưa nộp'",
                new[] { new SqlParameter("@ma", r["maDocGia"].ToString().Trim()) });

            string maDGThuc = r["maDocGia"].ToString().Trim();

            lblMuon_TenDG.Text =
            "Họ tên: " + r["hoTen"].ToString();

            lblMuon_LoaiDG.Text =
                "Loại thẻ: " + r["loaiDocGia"].ToString();

            lblMuon_ConLai.Text =
                "Đang mượn: " + dangMuon + " cuốn";
            lblMuon_TenDG.ForeColor = System.Drawing.Color.Black;
            lblMuon_LoaiDG.Text = $"Loại thẻ: {loai}  (tối đa {giHanSach} cuốn / {soNgayMuon} ngày)";
            lblMuon_NgayHen.Text = "Hẹn trả trước: " +
                DateTime.Today.AddDays(soNgayMuon).ToString("dd/MM/yyyy");

            if (Convert.ToDecimal(noPhat) > 0)
            {
                lblMuon_ConLai.Text = $"Đang nợ phí phạt {Convert.ToDecimal(noPhat):N0} VNĐ!";
                lblMuon_ConLai.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                int conLai = giHanSach - Convert.ToInt32(dangMuon) - dtSachDaChon.Rows.Count;
                CapNhatConLai(conLai);
            }
        }

        void CapNhatConLai(int conLai)
        {
            if (conLai <= 0)
            {
                lblMuon_ConLai.Text = "Đã chọn đủ số sách!";
                lblMuon_ConLai.ForeColor = System.Drawing.Color.OrangeRed;
            }
            else
            {
                lblMuon_ConLai.Text = $"Còn được chọn: {conLai} cuốn  ← Click vào sách để thêm";
                lblMuon_ConLai.ForeColor = System.Drawing.Color.Blue;
            }
        }

        private void dgvMuon_TatCaSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (txtMuon_MaDG.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập mã độc giả trước!");
                return;
            }

            object dangMuon = KetNoi.ExecuteScalar(
                @"SELECT COUNT(*) FROM ChiTietMuon ct
                  JOIN PhieuMuon pm ON ct.maPhieu=pm.maPhieu
                  WHERE pm.maDocGia=@ma AND pm.trangThai=N'Đang mượn'",
                new[] { new SqlParameter("@ma", txtMuon_MaDG.Text.Trim()) });

            if (Convert.ToInt32(dangMuon) + dtSachDaChon.Rows.Count >= giHanSach)
            {
                MessageBox.Show($"Đã đạt giới hạn {giHanSach} cuốn!");
                return;
            }

            string maSach = dgvMuon_TatCaSach.Rows[e.RowIndex].Cells[0].Value.ToString().Trim();
            string tenSach = dgvMuon_TatCaSach.Rows[e.RowIndex].Cells[1].Value.ToString();
            string theLoai = dgvMuon_TatCaSach.Rows[e.RowIndex].Cells[3].Value.ToString();
            string viTri = dgvMuon_TatCaSach.Rows[e.RowIndex].Cells[4].Value.ToString();

            foreach (DataRow row in dtSachDaChon.Rows)
                if (row["MaSach"].ToString().Trim() == maSach)
                { MessageBox.Show("Sách này đã chọn rồi!"); return; }

            dtSachDaChon.Rows.Add(maSach, tenSach, theLoai, viTri);
            dgvMuon_TatCaSach.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                System.Drawing.Color.LightGreen;

            int conLai = giHanSach - Convert.ToInt32(dangMuon) - dtSachDaChon.Rows.Count;
            CapNhatConLai(conLai);
        }

        private void dgvMuon_DaSachChon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string maSach = dtSachDaChon.Rows[e.RowIndex]["MaSach"].ToString().Trim();

            foreach (DataGridViewRow row in dgvMuon_TatCaSach.Rows)
                if (row.Cells[0].Value?.ToString().Trim() == maSach)
                { row.DefaultCellStyle.BackColor = System.Drawing.Color.Empty; break; }

            dtSachDaChon.Rows[e.RowIndex].Delete();

            object dangMuon = KetNoi.ExecuteScalar(
                @"SELECT COUNT(*) FROM ChiTietMuon ct
                  JOIN PhieuMuon pm ON ct.maPhieu=pm.maPhieu
                  WHERE pm.maDocGia=@ma AND pm.trangThai=N'Đang mượn'",
                new[] { new SqlParameter("@ma", txtMuon_MaDG.Text.Trim()) });
            CapNhatConLai(giHanSach - Convert.ToInt32(dangMuon) - dtSachDaChon.Rows.Count);
        }

        private void btnMuon_XoaChon_Click(object sender, EventArgs e)
        {
            if (dgvMuon_DaSachChon.SelectedRows.Count == 0) return;
            int idx = dgvMuon_DaSachChon.SelectedRows[0].Index;
            string ms = dtSachDaChon.Rows[idx]["MaSach"].ToString().Trim();

            foreach (DataGridViewRow row in dgvMuon_TatCaSach.Rows)
                if (row.Cells[0].Value?.ToString().Trim() == ms)
                { row.DefaultCellStyle.BackColor = System.Drawing.Color.Empty; break; }

            dtSachDaChon.Rows[idx].Delete();
            object dangMuon = KetNoi.ExecuteScalar(
                @"SELECT COUNT(*) FROM ChiTietMuon ct
                  JOIN PhieuMuon pm ON ct.maPhieu=pm.maPhieu
                  WHERE pm.maDocGia=@ma AND pm.trangThai=N'Đang mượn'",
                new[] { new SqlParameter("@ma", txtMuon_MaDG.Text.Trim()) });
            CapNhatConLai(giHanSach - Convert.ToInt32(dangMuon) - dtSachDaChon.Rows.Count);
        }

        private void txtMuon_Tim_TextChanged(object sender, EventArgs e)
        {
            string tl = cboMuon_TheLoai.SelectedIndex <= 0 ? "" : cboMuon_TheLoai.Text;
            LoadSachDeChon(txtMuon_Tim.Text, tl);
        }

        private void cboMuon_TheLoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            string tl = cboMuon_TheLoai.SelectedIndex <= 0 ? "" : cboMuon_TheLoai.Text;
            LoadSachDeChon(txtMuon_Tim.Text, tl);
        }

        private void btnMuon_XacNhan_Click(object sender, EventArgs e)
        {
            string maDG = txtMuon_MaDG.Text.Trim();
            if (maDG == "")
            { MessageBox.Show("Vui lòng nhập mã độc giả!"); return; }
            if (dtSachDaChon.Rows.Count == 0)
            { MessageBox.Show("Chưa chọn sách nào!"); return; }

            object maxMa = KetNoi.ExecuteScalar(
                @"SELECT ISNULL(MAX(CAST(SUBSTRING(maPhieu,3,LEN(maPhieu)) AS INT)),0)+1
                  FROM PhieuMuon WHERE maPhieu LIKE 'PM%'
                  AND ISNUMERIC(SUBSTRING(maPhieu,3,LEN(maPhieu)))=1");
            string maPhieu = "PM" + maxMa.ToString().PadLeft(3, '0');
            DateTime ngayHen = DateTime.Today.AddDays(soNgayMuon);

            string ds = "";
            foreach (DataRow row in dtSachDaChon.Rows)
                ds += $"\n  • {row["TenSach"]} (Kệ {row["ViTri"]})";
            string camKet =
                "CAM KẾT MƯỢN SÁCH\n\n" +
                "• Tôi cam kết bảo quản sách trong thời gian mượn.\n" +
                "• Không viết, vẽ, làm rách hoặc làm hư hỏng sách.\n" +
                "• Nếu làm mất hoặc hư hỏng sách, tôi sẽ chịu trách nhiệm bồi thường theo quy định.\n" +
                "• Tôi sẽ trả sách đúng hạn.\n\n" +
                "Bạn đã đọc và đồng ý với các quy định trên?";

            if (MessageBox.Show(
                    camKet,
                    "Cam kết trách nhiệm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning)
                != DialogResult.Yes)
            {
                return;
            }

            if (MessageBox.Show(
                $"Xác nhận mượn {dtSachDaChon.Rows.Count} cuốn:{ds}\n\n" +
                $"Ngày mượn: {DateTime.Today:dd/MM/yyyy}\n" +
                $"Hẹn trả:    {ngayHen:dd/MM/yyyy}\n\n" +
                "Mang mã phiếu đến quầy thủ thư để nhận sách!",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                != DialogResult.Yes) return;

            try
            {
                KetNoi.ExecuteNonQuery(
                    "INSERT INTO PhieuMuon VALUES(@mp,@mdg,@nm,@nht,NULL,N'Đang mượn')",
                    new SqlParameter[] {
                        new SqlParameter("@mp",  maPhieu),
                        new SqlParameter("@mdg", maDG),
                        new SqlParameter("@nm",  DateTime.Today),
                        new SqlParameter("@nht", ngayHen)
                    });

                foreach (DataRow row in dtSachDaChon.Rows)
                {
                    string ms = row["MaSach"].ToString().Trim();
                    KetNoi.ExecuteNonQuery(
                        "INSERT INTO ChiTietMuon VALUES(@mp,@ms,1)",
                        new SqlParameter[] {
                            new SqlParameter("@mp", maPhieu),
                            new SqlParameter("@ms", ms)
                        });
                    KetNoi.ExecuteNonQuery(
                        "UPDATE Sach SET soLuongCon=soLuongCon-1 WHERE maSach=@ms",
                        new[] { new SqlParameter("@ms", ms) });
                }

                MessageBox.Show(
                    $"Mượn sách thành công!\n\n" +
                    $"Mã phiếu: {maPhieu}\n" +
                    $"Số sách:   {dtSachDaChon.Rows.Count} cuốn\n" +
                    $"Hẹn trả:   {ngayHen:dd/MM/yyyy}",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Reset form
                txtMuon_MaDG.Clear();
                lblMuon_TenDG.Text = "";
                lblMuon_LoaiDG.Text = "";
                lblMuon_ConLai.Text = "";
                lblMuon_NgayHen.Text = "Hẹn trả: --";
                dtSachDaChon.Clear();
                LoadSachDeChon();
            }
            catch (Exception ex)
            { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        // ── Sự kiện trống giữ lại (không xóa để tránh lỗi Designer) ──
        private void label9_Click(object sender, EventArgs e) { }
        private void tabPage1_Click(object sender, EventArgs e) { }
        private void label12_Click(object sender, EventArgs e) { }

        private void tabPage4_Click(object sender, EventArgs e)
        {

        }
        // ══════════════════════════════════════════════
        // ẢNH ĐỘC GIẢ — TAB TRA CỨU THẺ
        // ══════════════════════════════════════════════

        string _maDGHienTai = ""; // Lưu mã độc giả đang xem

        // Chọn ảnh từ máy tính
        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            if (_maDGHienTai == "")
            { MessageBox.Show("Vui lòng tra cứu thẻ trước!"); return; }

            // Tắt TopMost để OpenFileDialog hiển thị được
            this.TopMost = false;

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn ảnh đại diện";
                ofd.Filter = "Ảnh|*.jpg;*.jpeg;*.png;*.bmp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        byte[] anhBytes = System.IO.File.ReadAllBytes(ofd.FileName);
                        KetNoi.ExecuteNonQuery(
                            "UPDATE DocGia SET anhDocGia=@anh WHERE RTRIM(maDocGia)=@ma",
                            new SqlParameter[] {
                        new SqlParameter("@anh", anhBytes),
                        new SqlParameter("@ma",  _maDGHienTai)
                            });
                        HienThiAnh(anhBytes);
                        MessageBox.Show("Cập nhật ảnh thành công!");
                    }
                    catch (Exception ex)
                    { MessageBox.Show("Lỗi: " + ex.Message); }
                }
            }

            // Bật lại TopMost
            this.TopMost = true;
        }

        // Chụp ảnh từ webcam
        private void btnChupAnh_Click(object sender, EventArgs e)
        {
            if (_maDGHienTai == "")
            { MessageBox.Show("Vui lòng tra cứu thẻ trước!"); return; }

            // Tạm thời tắt TopMost để frmWebcam hiển thị được
            this.TopMost = false;

            frmWebcam frm = new frmWebcam();
            frm.TopMost = true; // frmWebcam tự TopMost

            if (frm.ShowDialog() == DialogResult.OK && frm.AnhChup != null)
            {
                byte[] anhBytes = AnhToBytes(frm.AnhChup);

                KetNoi.ExecuteNonQuery(
                    "UPDATE DocGia SET anhDocGia=@anh WHERE RTRIM(maDocGia)=@ma",
                    new SqlParameter[] {
                new SqlParameter("@anh", anhBytes),
                new SqlParameter("@ma",  _maDGHienTai)
                    });

                HienThiAnh(anhBytes);
                MessageBox.Show("Chụp và lưu ảnh thành công!");
            }

            // Bật lại TopMost sau khi đóng webcam
            this.TopMost = true;
        }

        // Hiển thị ảnh từ byte[]
        void HienThiAnh(byte[] anhBytes)
        {
            if (anhBytes == null || anhBytes.Length == 0)
            {
                picAnhDocGia.Image = null;
                picAnhDocGia.BackColor = System.Drawing.Color.LightGray;
                return;
            }
            using (var ms = new System.IO.MemoryStream(anhBytes))
            {
                picAnhDocGia.Image = System.Drawing.Image.FromStream(ms);
            }
        }

        // Convert Image sang byte[]
        byte[] AnhToBytes(System.Drawing.Image img)
        {
            using (var ms = new System.IO.MemoryStream())
            {
                img.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                return ms.ToArray();
            }
        }
    }
}