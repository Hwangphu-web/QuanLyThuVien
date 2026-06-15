namespace KioskThuVien
{
    partial class frmWebcam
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
            this.picPreview = new System.Windows.Forms.PictureBox();
            this.btnChup = new System.Windows.Forms.Button();
            this.butHuy = new System.Windows.Forms.Button();
            this.lblTenCam = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).BeginInit();
            this.SuspendLayout();
            // 
            // picPreview
            // 
            this.picPreview.Location = new System.Drawing.Point(82, 78);
            this.picPreview.Name = "picPreview";
            this.picPreview.Size = new System.Drawing.Size(320, 240);
            this.picPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picPreview.TabIndex = 0;
            this.picPreview.TabStop = false;
            // 
            // btnChup
            // 
            this.btnChup.Location = new System.Drawing.Point(105, 353);
            this.btnChup.Name = "btnChup";
            this.btnChup.Size = new System.Drawing.Size(82, 31);
            this.btnChup.TabIndex = 1;
            this.btnChup.Text = "📷 Chụp";
            this.btnChup.UseVisualStyleBackColor = true;
            this.btnChup.Click += new System.EventHandler(this.btnChup_Click);
            // 
            // butHuy
            // 
            this.butHuy.Location = new System.Drawing.Point(267, 352);
            this.butHuy.Name = "butHuy";
            this.butHuy.Size = new System.Drawing.Size(75, 32);
            this.butHuy.TabIndex = 2;
            this.butHuy.Text = "Hủy";
            this.butHuy.UseVisualStyleBackColor = true;
            this.butHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // lblTenCam
            // 
            this.lblTenCam.AutoSize = true;
            this.lblTenCam.BackColor = System.Drawing.Color.Transparent;
            this.lblTenCam.Location = new System.Drawing.Point(123, 34);
            this.lblTenCam.Name = "lblTenCam";
            this.lblTenCam.Size = new System.Drawing.Size(164, 16);
            this.lblTenCam.TabIndex = 3;
            this.lblTenCam.Text = "Đang khởi động webcam...";
            // 
            // frmWebcam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblTenCam);
            this.Controls.Add(this.butHuy);
            this.Controls.Add(this.btnChup);
            this.Controls.Add(this.picPreview);
            this.Name = "frmWebcam";
            this.Text = "frmWebcam";
            this.Load += new System.EventHandler(this.frmWebcam_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picPreview;
        private System.Windows.Forms.Button btnChup;
        private System.Windows.Forms.Button butHuy;
        private System.Windows.Forms.Label lblTenCam;
    }
}