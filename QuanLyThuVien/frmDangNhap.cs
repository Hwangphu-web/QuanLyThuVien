using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            // ── 1. Tiêu đề đổ bóng ──────────────────────────────
            lblTieuDe.Paint += (s, pe) =>
            {
                // Vẽ bóng (lệch 2px)
                TextRenderer.DrawText(pe.Graphics, lblTieuDe.Text, lblTieuDe.Font,
                    new Point(2, 2), Color.FromArgb(180, 0, 0, 0));
                // Vẽ chữ chính
                TextRenderer.DrawText(pe.Graphics, lblTieuDe.Text, lblTieuDe.Font,
                    new Point(0, 0), lblTieuDe.ForeColor);
            };
            lblTieuDe.BackColor = Color.Transparent;
            lblTieuDe.ForeColor = Color.FromArgb(30, 30, 60); // xanh đậm như mẫu

            // ── 2. Label Tài khoản / Mật khẩu ───────────────────
            label1.BackColor = Color.Transparent;
            label1.ForeColor = Color.FromArgb(30, 30, 60);
            label1.Font = new Font("Arial", 11, FontStyle.Bold);

            label2.BackColor = Color.Transparent;
            label2.ForeColor = Color.FromArgb(30, 30, 60);
            label2.Font = new Font("Arial", 11, FontStyle.Bold);

            // ── 3. TextBox trong suốt hòa với nền ───────────────
            txtTaiKhoan.BackColor = Color.White;
            txtTaiKhoan.BorderStyle = BorderStyle.FixedSingle;
            txtTaiKhoan.Font = new Font("Arial", 11);

            txtMatKhau.BackColor = Color.White;
            txtMatKhau.BorderStyle = BorderStyle.FixedSingle;
            txtMatKhau.Font = new Font("Arial", 11);

            // ── 4. Focus vào ô tài khoản ────────────────────────
            txtTaiKhoan.Focus();
        }
        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (txtTaiKhoan.Text.Trim() == "" || txtMatKhau.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sql = "SELECT COUNT(*) FROM TaiKhoan " +
                         "WHERE tenDangNhap = @tk AND matKhau = @mk";
            SqlParameter[] pms = {
                new SqlParameter("@tk", txtTaiKhoan.Text.Trim()),
                new SqlParameter("@mk", txtMatKhau.Text.Trim())
            };

            try
            {
                int kq = (int)KetNoi.ExecuteScalar(sql, pms);
                if (kq > 0)
                {
                    frmMain main = new frmMain();
                    main.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Tài khoản hoặc mật khẩu không đúng!",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMatKhau.Clear();
                    txtMatKhau.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Nhấn Enter ở mật khẩu = nhấn Đăng nhập
        private void txtMatKhau_KeyDown(object sender, KeyEventArgs e)
        {
            // Kiểm tra nếu phím ấn xuống là Enter
            if (e.KeyCode == Keys.Enter)
            {
                // Ngăn chặn tiếng kêu "píp" mặc định của Windows khi ấn Enter trong TextBox
                e.SuppressKeyPress = true;

                // Thực hiện trực tiếp logic đăng nhập (Sao chép từ bên btnDangNhap_Click sang)
                if (txtTaiKhoan.Text.Trim() == "" || txtMatKhau.Text.Trim() == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string sql = "SELECT COUNT(*) FROM TaiKhoan WHERE tenDangNhap = @tk AND matKhau = @mk";
                SqlParameter[] pms = {
            new SqlParameter("@tk", txtTaiKhoan.Text.Trim()),
            new SqlParameter("@mk", txtMatKhau.Text.Trim())
        };

                try
                {
                    int kq = (int)KetNoi.ExecuteScalar(sql, pms);
                    if (kq > 0)
                    {
                        frmMain main = new frmMain();
                        main.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Tài khoản hoặc mật khẩu không đúng!",
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtMatKhau.Clear();
                        txtMatKhau.Focus();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối: " + ex.Message);
                }
            }
        }
    }
}