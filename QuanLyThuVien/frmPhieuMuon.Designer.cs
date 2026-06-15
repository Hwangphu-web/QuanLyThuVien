namespace QuanLyThuVien
{
    partial class frmPhieuMuon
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
            this.dgvPhieu = new System.Windows.Forms.DataGridView();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnXoaTim = new System.Windows.Forms.Button();
            this.btnTimPhieuMuon = new System.Windows.Forms.Button();
            this.txtTimPhieu = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.cboLoc = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dgvSachTrongPhieu = new System.Windows.Forms.DataGridView();
            this.lblDanhSachSach = new System.Windows.Forms.Label();
            this.btnTraHetTat = new System.Windows.Forms.Button();
            this.btnTraTungQuyen = new System.Windows.Forms.Button();
            this.lblPhiPhat = new System.Windows.Forms.Label();
            this.lblSoNgayTre = new System.Windows.Forms.Label();
            this.lblNgayHen = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.btnTraSach = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.txtMaPhieuTra = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.btnTimPhieu = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.dtpNgayTraThuc = new System.Windows.Forms.DateTimePicker();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnInPhieu = new System.Windows.Forms.Button();
            this.lblTenSach = new System.Windows.Forms.Label();
            this.lblTenDocGia = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtMaPhieu = new System.Windows.Forms.TextBox();
            this.txtMaDocGia = new System.Windows.Forms.TextBox();
            this.txtMaSach = new System.Windows.Forms.TextBox();
            this.dtpNgayMuon = new System.Windows.Forms.DateTimePicker();
            this.dtpNgayHen = new System.Windows.Forms.DateTimePicker();
            this.btnLapPhieu = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.btnTimDG = new System.Windows.Forms.Button();
            this.btnTimSach = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.printDialog1 = new System.Windows.Forms.PrintDialog();
            this.lblThongBaoMoi = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieu)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSachTrongPhieu)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvPhieu
            // 
            this.dgvPhieu.AllowUserToAddRows = false;
            this.dgvPhieu.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvPhieu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPhieu.Location = new System.Drawing.Point(0, 99);
            this.dgvPhieu.Name = "dgvPhieu";
            this.dgvPhieu.RowHeadersWidth = 51;
            this.dgvPhieu.RowTemplate.Height = 24;
            this.dgvPhieu.Size = new System.Drawing.Size(849, 298);
            this.dgvPhieu.TabIndex = 8;
            this.dgvPhieu.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPhieu_CellClick);
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.groupBox3.Controls.Add(this.btnXoaTim);
            this.groupBox3.Controls.Add(this.btnTimPhieuMuon);
            this.groupBox3.Controls.Add(this.txtTimPhieu);
            this.groupBox3.Controls.Add(this.label14);
            this.groupBox3.Controls.Add(this.cboLoc);
            this.groupBox3.Controls.Add(this.label13);
            this.groupBox3.Controls.Add(this.dgvPhieu);
            this.groupBox3.Location = new System.Drawing.Point(426, 12);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(855, 397);
            this.groupBox3.TabIndex = 34;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Danh sách phiếu";
            // 
            // btnXoaTim
            // 
            this.btnXoaTim.Location = new System.Drawing.Point(643, 41);
            this.btnXoaTim.Name = "btnXoaTim";
            this.btnXoaTim.Size = new System.Drawing.Size(75, 23);
            this.btnXoaTim.TabIndex = 15;
            this.btnXoaTim.Text = "Xóa";
            this.btnXoaTim.UseVisualStyleBackColor = true;
            this.btnXoaTim.Click += new System.EventHandler(this.btnXoaTim_Click);
            // 
            // btnTimPhieuMuon
            // 
            this.btnTimPhieuMuon.Location = new System.Drawing.Point(533, 42);
            this.btnTimPhieuMuon.Name = "btnTimPhieuMuon";
            this.btnTimPhieuMuon.Size = new System.Drawing.Size(75, 23);
            this.btnTimPhieuMuon.TabIndex = 14;
            this.btnTimPhieuMuon.Text = "Tìm";
            this.btnTimPhieuMuon.UseVisualStyleBackColor = true;
            this.btnTimPhieuMuon.Click += new System.EventHandler(this.btnTimPhieuMuon_Click);
            // 
            // txtTimPhieu
            // 
            this.txtTimPhieu.Location = new System.Drawing.Point(378, 42);
            this.txtTimPhieu.Name = "txtTimPhieu";
            this.txtTimPhieu.Size = new System.Drawing.Size(123, 22);
            this.txtTimPhieu.TabIndex = 13;
            this.txtTimPhieu.TextChanged += new System.EventHandler(this.txtTimPhieu_TextChanged);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(222, 45);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(141, 16);
            this.label14.TabIndex = 11;
            this.label14.Text = "Tìm mã phiếu / tên ĐG:";
            // 
            // cboLoc
            // 
            this.cboLoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoc.FormattingEnabled = true;
            this.cboLoc.Items.AddRange(new object[] {
            "Tất cả",
            "Đang mượn",
            "Quá hạn",
            "Đã trả"});
            this.cboLoc.Location = new System.Drawing.Point(85, 39);
            this.cboLoc.Name = "cboLoc";
            this.cboLoc.Size = new System.Drawing.Size(121, 24);
            this.cboLoc.TabIndex = 10;
            this.cboLoc.Click += new System.EventHandler(this.cboLoc_SelectedIndexChanged);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(20, 42);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(29, 16);
            this.label13.TabIndex = 9;
            this.label13.Text = "Lọc";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.groupBox2.Controls.Add(this.dgvSachTrongPhieu);
            this.groupBox2.Controls.Add(this.lblDanhSachSach);
            this.groupBox2.Controls.Add(this.btnTraHetTat);
            this.groupBox2.Controls.Add(this.btnTraTungQuyen);
            this.groupBox2.Controls.Add(this.lblPhiPhat);
            this.groupBox2.Controls.Add(this.lblSoNgayTre);
            this.groupBox2.Controls.Add(this.lblNgayHen);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.btnTraSach);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.txtMaPhieuTra);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.btnTimPhieu);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.dtpNgayTraThuc);
            this.groupBox2.Location = new System.Drawing.Point(12, 455);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1164, 392);
            this.groupBox2.TabIndex = 33;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Trả sách";
            // 
            // dgvSachTrongPhieu
            // 
            this.dgvSachTrongPhieu.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvSachTrongPhieu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSachTrongPhieu.Location = new System.Drawing.Point(546, 132);
            this.dgvSachTrongPhieu.Name = "dgvSachTrongPhieu";
            this.dgvSachTrongPhieu.RowHeadersWidth = 51;
            this.dgvSachTrongPhieu.RowTemplate.Height = 24;
            this.dgvSachTrongPhieu.Size = new System.Drawing.Size(476, 166);
            this.dgvSachTrongPhieu.TabIndex = 38;
            // 
            // lblDanhSachSach
            // 
            this.lblDanhSachSach.AutoSize = true;
            this.lblDanhSachSach.Location = new System.Drawing.Point(539, 109);
            this.lblDanhSachSach.Name = "lblDanhSachSach";
            this.lblDanhSachSach.Size = new System.Drawing.Size(110, 16);
            this.lblDanhSachSach.TabIndex = 37;
            this.lblDanhSachSach.Text = "Sách trong phiếu:";
            // 
            // btnTraHetTat
            // 
            this.btnTraHetTat.Location = new System.Drawing.Point(848, 69);
            this.btnTraHetTat.Name = "btnTraHetTat";
            this.btnTraHetTat.Size = new System.Drawing.Size(140, 23);
            this.btnTraHetTat.TabIndex = 36;
            this.btnTraHetTat.Text = "↩↩ Trả tất cả";
            this.btnTraHetTat.UseVisualStyleBackColor = true;
            this.btnTraHetTat.Click += new System.EventHandler(this.btnTraHetTat_Click);
            // 
            // btnTraTungQuyen
            // 
            this.btnTraTungQuyen.Location = new System.Drawing.Point(602, 69);
            this.btnTraTungQuyen.Name = "btnTraTungQuyen";
            this.btnTraTungQuyen.Size = new System.Drawing.Size(191, 23);
            this.btnTraTungQuyen.TabIndex = 35;
            this.btnTraTungQuyen.Text = "↩ Trả sách đã chọn";
            this.btnTraTungQuyen.UseVisualStyleBackColor = true;
            this.btnTraTungQuyen.Click += new System.EventHandler(this.btnTraTungQuyen_Click);
            // 
            // lblPhiPhat
            // 
            this.lblPhiPhat.AutoSize = true;
            this.lblPhiPhat.ForeColor = System.Drawing.Color.Red;
            this.lblPhiPhat.Location = new System.Drawing.Point(127, 219);
            this.lblPhiPhat.Name = "lblPhiPhat";
            this.lblPhiPhat.Size = new System.Drawing.Size(99, 16);
            this.lblPhiPhat.TabIndex = 34;
            this.lblPhiPhat.Text = "Phí phạt: 0 VNĐ";
            // 
            // lblSoNgayTre
            // 
            this.lblSoNgayTre.AutoSize = true;
            this.lblSoNgayTre.ForeColor = System.Drawing.Color.Red;
            this.lblSoNgayTre.Location = new System.Drawing.Point(127, 177);
            this.lblSoNgayTre.Name = "lblSoNgayTre";
            this.lblSoNgayTre.Size = new System.Drawing.Size(89, 16);
            this.lblSoNgayTre.TabIndex = 33;
            this.lblSoNgayTre.Text = "Số ngày trễ: --";
            // 
            // lblNgayHen
            // 
            this.lblNgayHen.AutoSize = true;
            this.lblNgayHen.Location = new System.Drawing.Point(130, 95);
            this.lblNgayHen.Name = "lblNgayHen";
            this.lblNgayHen.Size = new System.Drawing.Size(0, 16);
            this.lblNgayHen.TabIndex = 32;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(27, 34);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(62, 16);
            this.label8.TabIndex = 20;
            this.label8.Text = "Mã phiếu";
            // 
            // btnTraSach
            // 
            this.btnTraSach.BackColor = System.Drawing.Color.OrangeRed;
            this.btnTraSach.Location = new System.Drawing.Point(35, 256);
            this.btnTraSach.Name = "btnTraSach";
            this.btnTraSach.Size = new System.Drawing.Size(144, 23);
            this.btnTraSach.TabIndex = 6;
            this.btnTraSach.Text = "Xác nhận trả sách";
            this.btnTraSach.UseVisualStyleBackColor = false;
            this.btnTraSach.Click += new System.EventHandler(this.btnTraSach_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(27, 219);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(55, 16);
            this.label12.TabIndex = 31;
            this.label12.Text = "Phí phạt";
            // 
            // txtMaPhieuTra
            // 
            this.txtMaPhieuTra.Location = new System.Drawing.Point(130, 34);
            this.txtMaPhieuTra.Name = "txtMaPhieuTra";
            this.txtMaPhieuTra.Size = new System.Drawing.Size(145, 22);
            this.txtMaPhieuTra.TabIndex = 21;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(27, 177);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(75, 16);
            this.label11.TabIndex = 30;
            this.label11.Text = "Số ngày trễ";
            // 
            // btnTimPhieu
            // 
            this.btnTimPhieu.Location = new System.Drawing.Point(299, 33);
            this.btnTimPhieu.Name = "btnTimPhieu";
            this.btnTimPhieu.Size = new System.Drawing.Size(54, 23);
            this.btnTimPhieu.TabIndex = 23;
            this.btnTimPhieu.Text = "Tìm";
            this.btnTimPhieu.UseVisualStyleBackColor = true;
            this.btnTimPhieu.Click += new System.EventHandler(this.btnTimPhieu_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(27, 132);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(85, 16);
            this.label10.TabIndex = 29;
            this.label10.Text = "Ngày trả thực";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(27, 95);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(83, 16);
            this.label9.TabIndex = 28;
            this.label9.Text = "Ngày hẹn trả";
            // 
            // dtpNgayTraThuc
            // 
            this.dtpNgayTraThuc.Location = new System.Drawing.Point(130, 132);
            this.dtpNgayTraThuc.Name = "dtpNgayTraThuc";
            this.dtpNgayTraThuc.Size = new System.Drawing.Size(211, 22);
            this.dtpNgayTraThuc.TabIndex = 27;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.groupBox1.Controls.Add(this.btnInPhieu);
            this.groupBox1.Controls.Add(this.lblTenSach);
            this.groupBox1.Controls.Add(this.lblTenDocGia);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtMaPhieu);
            this.groupBox1.Controls.Add(this.txtMaDocGia);
            this.groupBox1.Controls.Add(this.txtMaSach);
            this.groupBox1.Controls.Add(this.dtpNgayMuon);
            this.groupBox1.Controls.Add(this.dtpNgayHen);
            this.groupBox1.Controls.Add(this.btnLapPhieu);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.btnTimDG);
            this.groupBox1.Controls.Add(this.btnTimSach);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Location = new System.Drawing.Point(10, 10);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(385, 399);
            this.groupBox1.TabIndex = 32;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Lập phiếu mượn";
            // 
            // btnInPhieu
            // 
            this.btnInPhieu.Location = new System.Drawing.Point(209, 357);
            this.btnInPhieu.Name = "btnInPhieu";
            this.btnInPhieu.Size = new System.Drawing.Size(144, 23);
            this.btnInPhieu.TabIndex = 22;
            this.btnInPhieu.Text = "In phiếu";
            this.btnInPhieu.UseVisualStyleBackColor = true;
            this.btnInPhieu.Click += new System.EventHandler(this.btnInPhieu_Click);
            // 
            // lblTenSach
            // 
            this.lblTenSach.AutoSize = true;
            this.lblTenSach.Location = new System.Drawing.Point(144, 202);
            this.lblTenSach.Name = "lblTenSach";
            this.lblTenSach.Size = new System.Drawing.Size(0, 16);
            this.lblTenSach.TabIndex = 21;
            // 
            // lblTenDocGia
            // 
            this.lblTenDocGia.AutoSize = true;
            this.lblTenDocGia.Location = new System.Drawing.Point(141, 119);
            this.lblTenDocGia.Name = "lblTenDocGia";
            this.lblTenDocGia.Size = new System.Drawing.Size(0, 16);
            this.lblTenDocGia.TabIndex = 20;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(24, 77);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 16);
            this.label2.TabIndex = 10;
            this.label2.Text = "Mã độc giả";
            // 
            // txtMaPhieu
            // 
            this.txtMaPhieu.Location = new System.Drawing.Point(141, 26);
            this.txtMaPhieu.Name = "txtMaPhieu";
            this.txtMaPhieu.Size = new System.Drawing.Size(134, 22);
            this.txtMaPhieu.TabIndex = 0;
            // 
            // txtMaDocGia
            // 
            this.txtMaDocGia.Location = new System.Drawing.Point(141, 77);
            this.txtMaDocGia.Name = "txtMaDocGia";
            this.txtMaDocGia.Size = new System.Drawing.Size(134, 22);
            this.txtMaDocGia.TabIndex = 1;
            // 
            // txtMaSach
            // 
            this.txtMaSach.Location = new System.Drawing.Point(141, 156);
            this.txtMaSach.Name = "txtMaSach";
            this.txtMaSach.Size = new System.Drawing.Size(134, 22);
            this.txtMaSach.TabIndex = 2;
            // 
            // dtpNgayMuon
            // 
            this.dtpNgayMuon.Location = new System.Drawing.Point(141, 244);
            this.dtpNgayMuon.Name = "dtpNgayMuon";
            this.dtpNgayMuon.Size = new System.Drawing.Size(200, 22);
            this.dtpNgayMuon.TabIndex = 3;
            // 
            // dtpNgayHen
            // 
            this.dtpNgayHen.Location = new System.Drawing.Point(141, 290);
            this.dtpNgayHen.Name = "dtpNgayHen";
            this.dtpNgayHen.Size = new System.Drawing.Size(200, 22);
            this.dtpNgayHen.TabIndex = 4;
            // 
            // btnLapPhieu
            // 
            this.btnLapPhieu.BackColor = System.Drawing.Color.IndianRed;
            this.btnLapPhieu.Location = new System.Drawing.Point(21, 357);
            this.btnLapPhieu.Name = "btnLapPhieu";
            this.btnLapPhieu.Size = new System.Drawing.Size(158, 23);
            this.btnLapPhieu.TabIndex = 5;
            this.btnLapPhieu.Text = "Lập phiếu";
            this.btnLapPhieu.UseVisualStyleBackColor = false;
            this.btnLapPhieu.Click += new System.EventHandler(this.btnLapPhieu_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(27, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 16);
            this.label1.TabIndex = 9;
            this.label1.Text = "Mã phiếu";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(24, 156);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(61, 16);
            this.label3.TabIndex = 11;
            this.label3.Text = "Mã sách ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(19, 244);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 16);
            this.label4.TabIndex = 12;
            this.label4.Text = "Ngày mượn";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(19, 290);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(83, 16);
            this.label5.TabIndex = 13;
            this.label5.Text = "Ngày hẹn trả";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(19, 202);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(63, 16);
            this.label7.TabIndex = 19;
            this.label7.Text = "Tên sách";
            // 
            // btnTimDG
            // 
            this.btnTimDG.Location = new System.Drawing.Point(299, 77);
            this.btnTimDG.Name = "btnTimDG";
            this.btnTimDG.Size = new System.Drawing.Size(51, 23);
            this.btnTimDG.TabIndex = 14;
            this.btnTimDG.Text = "Tìm";
            this.btnTimDG.UseVisualStyleBackColor = true;
            this.btnTimDG.Click += new System.EventHandler(this.btnTimDG_Click);
            // 
            // btnTimSach
            // 
            this.btnTimSach.Location = new System.Drawing.Point(299, 156);
            this.btnTimSach.Name = "btnTimSach";
            this.btnTimSach.Size = new System.Drawing.Size(51, 23);
            this.btnTimSach.TabIndex = 15;
            this.btnTimSach.Text = "Tìm";
            this.btnTimSach.UseVisualStyleBackColor = true;
            this.btnTimSach.Click += new System.EventHandler(this.btnTimSach_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(19, 119);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(79, 16);
            this.label6.TabIndex = 17;
            this.label6.Text = "Tên độc giả";
            // 
            // printDialog1
            // 
            this.printDialog1.UseEXDialog = true;
            // 
            // lblThongBaoMoi
            // 
            this.lblThongBaoMoi.AutoSize = true;
            this.lblThongBaoMoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThongBaoMoi.Location = new System.Drawing.Point(651, 78);
            this.lblThongBaoMoi.Name = "lblThongBaoMoi";
            this.lblThongBaoMoi.Size = new System.Drawing.Size(0, 25);
            this.lblThongBaoMoi.TabIndex = 11;
            this.lblThongBaoMoi.Visible = false;
            // 
            // frmPhieuMuon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::QuanLyThuVien.Properties.Resources._0bbba2637651fe654204d76cb6c1f870;
            this.ClientSize = new System.Drawing.Size(1269, 829);
            this.Controls.Add(this.lblThongBaoMoi);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "frmPhieuMuon";
            this.Text = "frmPhieuMuon";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmPhieuMuon_FormClosed);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieu)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSachTrongPhieu)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnTraSach;
        private System.Windows.Forms.DataGridView dgvPhieu;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtMaPhieuTra;
        private System.Windows.Forms.Button btnTimPhieu;
        private System.Windows.Forms.DateTimePicker dtpNgayTraThuc;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblTenSach;
        private System.Windows.Forms.Label lblTenDocGia;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtMaPhieu;
        private System.Windows.Forms.TextBox txtMaDocGia;
        private System.Windows.Forms.TextBox txtMaSach;
        private System.Windows.Forms.DateTimePicker dtpNgayMuon;
        private System.Windows.Forms.DateTimePicker dtpNgayHen;
        private System.Windows.Forms.Button btnLapPhieu;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnTimDG;
        private System.Windows.Forms.Button btnTimSach;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblPhiPhat;
        private System.Windows.Forms.Label lblSoNgayTre;
        private System.Windows.Forms.Label lblNgayHen;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ComboBox cboLoc;
        private System.Windows.Forms.Label label13;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.PrintDialog printDialog1;
        private System.Windows.Forms.Button btnInPhieu;
        private System.Windows.Forms.Label lblThongBaoMoi;
        private System.Windows.Forms.TextBox txtTimPhieu;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Button btnXoaTim;
        private System.Windows.Forms.Button btnTimPhieuMuon;
        private System.Windows.Forms.Button btnTraHetTat;
        private System.Windows.Forms.Button btnTraTungQuyen;
        private System.Windows.Forms.DataGridView dgvSachTrongPhieu;
        private System.Windows.Forms.Label lblDanhSachSach;
    }
}