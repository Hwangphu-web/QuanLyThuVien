using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class frmSach : Form
    {
        public frmSach() { InitializeComponent(); }

        private void frmSach_Load(object sender, EventArgs e)
        {
            dgvSach.ReadOnly = true;
            dgvSach.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSach.AllowUserToAddRows = false;
            dgvSach.MultiSelect = false;
            cboLocTheLoai.SelectedIndex = 0;
            LoadDuLieu();
        }

        void LoadDuLieu(string tuKhoa = "", string theLoai = "")
        {
            string sql = @"SELECT maSach AS [Mã sách],
                tenSach AS [Tên sách], tacGia AS [Tác giả],
                theLoai AS [Thể loại], soLuong AS [Tổng],
                soLuongCon AS [Còn lại], viTri AS [Kệ]
                FROM Sach
                WHERE (tenSach LIKE @tk OR tacGia LIKE @tk OR maSach LIKE @tk)
                AND (@tl = '' OR theLoai = @tl)
                ORDER BY maSach";
            dgvSach.DataSource = KetNoi.GetDataTable(sql, new SqlParameter[] {
                new SqlParameter("@tk", "%" + tuKhoa + "%"),
                new SqlParameter("@tl", theLoai)
            });
        }

        string LayTheLoaiLoc()
        {
            return cboLocTheLoai.SelectedIndex <= 0 ? "" : cboLocTheLoai.Text;
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        { LoadDuLieu(txtTimKiem.Text, LayTheLoaiLoc()); }

        private void cboLocTheLoai_SelectedIndexChanged(object sender, EventArgs e)
        { LoadDuLieu(txtTimKiem.Text, LayTheLoaiLoc()); }

        private void dgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Lấy mã từ cột đầu tiên
            string ma = dgvSach.Rows[e.RowIndex].Cells[0].Value.ToString().Trim();

            DataTable dt = KetNoi.GetDataTable(
                "SELECT * FROM Sach WHERE maSach=@ma",
                new[] { new SqlParameter("@ma", ma) });

            if (dt.Rows.Count == 0) return;
            DataRow r = dt.Rows[0];

            // Điền vào form bên trái
            txtMaSach.Text = r["maSach"].ToString().Trim();
            txtTenSach.Text = r["tenSach"].ToString();
            txtTacGia.Text = r["tacGia"].ToString();
            txtNXB.Text = r["nhaXuatBan"].ToString();
            txtNamXB.Text = r["namXuatBan"].ToString();
            cboTheLoai.Text = r["theLoai"].ToString().Trim();
            txtSoLuong.Text = r["soLuong"].ToString();
            txtViTri.Text = r["viTri"].ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtMaSach.Text.Trim() == "" || txtTenSach.Text.Trim() == "")
            { MessageBox.Show("Nhập đầy đủ Mã sách và Tên sách!"); return; }

            int sl = int.TryParse(txtSoLuong.Text, out int x) ? x : 1;
            int nam = int.TryParse(txtNamXB.Text, out int y) ? y : DateTime.Now.Year;

            string sql = "INSERT INTO Sach VALUES(@ma,@ten,@tg,@nxb,@nam,@tl,@sl,@sl,@vitri)";
            try
            {
                KetNoi.ExecuteNonQuery(sql, new SqlParameter[] {
                    new SqlParameter("@ma",   txtMaSach.Text.Trim()),
                    new SqlParameter("@ten",  txtTenSach.Text),
                    new SqlParameter("@tg",   txtTacGia.Text),
                    new SqlParameter("@nxb",  txtNXB.Text),
                    new SqlParameter("@nam",  nam),
                    new SqlParameter("@tl",   cboTheLoai.Text),
                    new SqlParameter("@sl",   sl),
                    new SqlParameter("@vitri",txtViTri.Text)
                });
                MessageBox.Show("Thêm sách thành công!");
                LoadDuLieu(); XoaInput();
            }
            catch (Exception ex)
            { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaSach.Text.Trim() == "")
            { MessageBox.Show("Chọn sách cần sửa!"); return; }

            int sl = int.TryParse(txtSoLuong.Text, out int x) ? x : 1;
            int nam = int.TryParse(txtNamXB.Text, out int y) ? y : DateTime.Now.Year;

            string sql = @"UPDATE Sach SET tenSach=@ten, tacGia=@tg,
                nhaXuatBan=@nxb, namXuatBan=@nam,
                theLoai=@tl, soLuong=@sl, viTri=@vitri
                WHERE maSach=@ma";
            try
            {
                KetNoi.ExecuteNonQuery(sql, new SqlParameter[] {
                    new SqlParameter("@ma",   txtMaSach.Text.Trim()),
                    new SqlParameter("@ten",  txtTenSach.Text),
                    new SqlParameter("@tg",   txtTacGia.Text),
                    new SqlParameter("@nxb",  txtNXB.Text),
                    new SqlParameter("@nam",  nam),
                    new SqlParameter("@tl",   cboTheLoai.Text),
                    new SqlParameter("@sl",   sl),
                    new SqlParameter("@vitri",txtViTri.Text)
                });
                MessageBox.Show("Cập nhật thành công!");
                LoadDuLieu();
            }
            catch (Exception ex)
            { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaSach.Text.Trim() == "")
            { MessageBox.Show("Chọn sách cần xóa!"); return; }

            if (MessageBox.Show("Xóa sách " + txtTenSach.Text + "?",
                "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    KetNoi.ExecuteNonQuery(
                        "DELETE FROM Sach WHERE maSach=@ma",
                        new[] { new SqlParameter("@ma", txtMaSach.Text.Trim()) });
                    MessageBox.Show("Xóa thành công!");
                    LoadDuLieu(); XoaInput();
                }
                catch
                { MessageBox.Show("Không thể xóa! Sách đang được mượn."); }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e) { XoaInput(); }

        void XoaInput()
        {
            txtMaSach.Clear(); txtTenSach.Clear(); txtTacGia.Clear();
            txtNXB.Clear(); txtNamXB.Clear(); txtSoLuong.Clear(); txtViTri.Clear();
            cboTheLoai.SelectedIndex = -1;
            txtMaSach.Focus();
        }

        private void dgvSach_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}