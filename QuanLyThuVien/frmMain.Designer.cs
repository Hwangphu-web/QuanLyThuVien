namespace QuanLyThuVien
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnDocGia = new System.Windows.Forms.Button();
            this.btnSach = new System.Windows.Forms.Button();
            this.btnMuonTra = new System.Windows.Forms.Button();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.lblDangMuon = new System.Windows.Forms.Label();
            this.lblQuaHan = new System.Windows.Forms.Label();
            this.lblPhiPhat = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.btnTatKiosk = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnDocGia
            // 
            this.btnDocGia.BackColor = System.Drawing.Color.Transparent;
            this.btnDocGia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDocGia.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDocGia.ForeColor = System.Drawing.Color.Black;
            this.btnDocGia.Location = new System.Drawing.Point(48, 40);
            this.btnDocGia.Name = "btnDocGia";
            this.btnDocGia.Size = new System.Drawing.Size(268, 112);
            this.btnDocGia.TabIndex = 0;
            this.btnDocGia.Text = "👤 Quản lý Độc giả";
            this.btnDocGia.UseVisualStyleBackColor = false;
            this.btnDocGia.Click += new System.EventHandler(this.btnDocGia_Click);
            // 
            // btnSach
            // 
            this.btnSach.BackColor = System.Drawing.Color.Transparent;
            this.btnSach.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSach.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSach.ForeColor = System.Drawing.Color.Black;
            this.btnSach.Location = new System.Drawing.Point(48, 247);
            this.btnSach.Name = "btnSach";
            this.btnSach.Size = new System.Drawing.Size(268, 109);
            this.btnSach.TabIndex = 1;
            this.btnSach.Text = "📚 Quản lý Sách";
            this.btnSach.UseVisualStyleBackColor = false;
            this.btnSach.Click += new System.EventHandler(this.btnSach_Click);
            // 
            // btnMuonTra
            // 
            this.btnMuonTra.BackColor = System.Drawing.Color.Transparent;
            this.btnMuonTra.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMuonTra.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMuonTra.ForeColor = System.Drawing.Color.Black;
            this.btnMuonTra.Location = new System.Drawing.Point(48, 456);
            this.btnMuonTra.Name = "btnMuonTra";
            this.btnMuonTra.Size = new System.Drawing.Size(268, 107);
            this.btnMuonTra.TabIndex = 2;
            this.btnMuonTra.Text = "🔄 Mượn / Trả sách";
            this.btnMuonTra.UseVisualStyleBackColor = false;
            this.btnMuonTra.Click += new System.EventHandler(this.btnMuonTra_Click);
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.BackColor = System.Drawing.Color.Transparent;
            this.btnTimKiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimKiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimKiem.ForeColor = System.Drawing.Color.Black;
            this.btnTimKiem.Location = new System.Drawing.Point(786, 40);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(266, 112);
            this.btnTimKiem.TabIndex = 3;
            this.btnTimKiem.Text = "🔍 Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = false;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // btnThongKe
            // 
            this.btnThongKe.BackColor = System.Drawing.Color.Transparent;
            this.btnThongKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThongKe.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThongKe.ForeColor = System.Drawing.Color.Black;
            this.btnThongKe.Location = new System.Drawing.Point(796, 235);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(266, 98);
            this.btnThongKe.TabIndex = 4;
            this.btnThongKe.Text = "📊 Thống kê";
            this.btnThongKe.UseVisualStyleBackColor = false;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.BackColor = System.Drawing.Color.Transparent;
            this.btnThoat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThoat.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThoat.Location = new System.Drawing.Point(796, 456);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(266, 107);
            this.btnThoat.TabIndex = 5;
            this.btnThoat.Text = "🚪 Đăng xuất";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // lblDangMuon
            // 
            this.lblDangMuon.AutoSize = true;
            this.lblDangMuon.BackColor = System.Drawing.Color.Transparent;
            this.lblDangMuon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblDangMuon.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDangMuon.ForeColor = System.Drawing.Color.Black;
            this.lblDangMuon.Location = new System.Drawing.Point(248, 683);
            this.lblDangMuon.Name = "lblDangMuon";
            this.lblDangMuon.Size = new System.Drawing.Size(0, 29);
            this.lblDangMuon.TabIndex = 0;
            this.lblDangMuon.Click += new System.EventHandler(this.lblDangMuon_Click);
            // 
            // lblQuaHan
            // 
            this.lblQuaHan.AutoSize = true;
            this.lblQuaHan.BackColor = System.Drawing.Color.Transparent;
            this.lblQuaHan.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuaHan.ForeColor = System.Drawing.Color.Black;
            this.lblQuaHan.Location = new System.Drawing.Point(510, 683);
            this.lblQuaHan.Name = "lblQuaHan";
            this.lblQuaHan.Size = new System.Drawing.Size(0, 29);
            this.lblQuaHan.TabIndex = 0;
            this.lblQuaHan.Click += new System.EventHandler(this.lblQuaHan_Click);
            // 
            // lblPhiPhat
            // 
            this.lblPhiPhat.AutoSize = true;
            this.lblPhiPhat.BackColor = System.Drawing.Color.Transparent;
            this.lblPhiPhat.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhiPhat.ForeColor = System.Drawing.Color.Black;
            this.lblPhiPhat.Location = new System.Drawing.Point(761, 683);
            this.lblPhiPhat.Name = "lblPhiPhat";
            this.lblPhiPhat.Size = new System.Drawing.Size(0, 29);
            this.lblPhiPhat.TabIndex = 0;
            this.lblPhiPhat.Click += new System.EventHandler(this.lblPhiPhat_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(0, 0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 6;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // btnTatKiosk
            // 
            this.btnTatKiosk.BackColor = System.Drawing.Color.Cornsilk;
            this.btnTatKiosk.Location = new System.Drawing.Point(947, 720);
            this.btnTatKiosk.Name = "btnTatKiosk";
            this.btnTatKiosk.Size = new System.Drawing.Size(126, 41);
            this.btnTatKiosk.TabIndex = 7;
            this.btnTatKiosk.Text = "Tắt kiosk";
            this.btnTatKiosk.UseVisualStyleBackColor = false;
            this.btnTatKiosk.Click += new System.EventHandler(this.btnTatKiosk_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::QuanLyThuVien.Properties.Resources.Gemini_Generated_Image_fn16iofn16iofn161;
            this.ClientSize = new System.Drawing.Size(1228, 793);
            this.Controls.Add(this.btnTatKiosk);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lblPhiPhat);
            this.Controls.Add(this.lblQuaHan);
            this.Controls.Add(this.lblDangMuon);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnThongKe);
            this.Controls.Add(this.btnTimKiem);
            this.Controls.Add(this.btnMuonTra);
            this.Controls.Add(this.btnSach);
            this.Controls.Add(this.btnDocGia);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý thư viện";
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnDocGia;
        private System.Windows.Forms.Button btnSach;
        private System.Windows.Forms.Button btnMuonTra;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Label lblDangMuon;
        private System.Windows.Forms.Label lblQuaHan;
        private System.Windows.Forms.Label lblPhiPhat;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnTatKiosk;
    }
}