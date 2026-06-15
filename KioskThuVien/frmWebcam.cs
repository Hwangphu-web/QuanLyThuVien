using System;
using System.Drawing;
using System.Windows.Forms;
using AForge.Video;
using AForge.Video.DirectShow;

namespace KioskThuVien
{
    public partial class frmWebcam : Form
    {
        private FilterInfoCollection _cameras;
        private VideoCaptureDevice _device;
        public Image AnhChup { get; private set; }

        public frmWebcam()
        {
            InitializeComponent();
        }

        private void frmWebcam_Load(object sender, EventArgs e)
        {
            this.TopMost = true;
            picPreview.SizeMode = PictureBoxSizeMode.StretchImage;
            picPreview.BackColor = System.Drawing.Color.Black;
            lblTenCam.Text = "Đang kết nối webcam...";

            try
            {
                _cameras = new FilterInfoCollection(FilterCategory.VideoInputDevice);
                if (_cameras.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy webcam!");
                    this.Close(); return;
                }

                lblTenCam.Text = "Webcam: " + _cameras[0].Name;
                _device = new VideoCaptureDevice(_cameras[0].MonikerString);

                // ── Chọn resolution thấp nhất để khởi động nhanh ──
                if (_device.VideoCapabilities.Length > 0)
                {
                    // Tìm resolution 640x480 hoặc nhỏ nhất
                    var cap = _device.VideoCapabilities[_device.VideoCapabilities.Length - 1];
                    foreach (var c in _device.VideoCapabilities)
                    {
                        if (c.FrameSize.Width == 640 && c.FrameSize.Height == 480)
                        { cap = c; break; }
                    }
                    _device.VideoResolution = cap;
                    lblTenCam.Text += $" ({cap.FrameSize.Width}x{cap.FrameSize.Height})";
                }

                _device.NewFrame += Device_NewFrame;
                _device.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
                this.Close();
            }
        }

        private void Device_NewFrame(object sender, NewFrameEventArgs e)
        {
            try
            {
                Bitmap bmp = (Bitmap)e.Frame.Clone();

                if (picPreview.IsDisposed) return;

                if (picPreview.InvokeRequired)
                    picPreview.Invoke(new Action(() =>
                    {
                        if (!picPreview.IsDisposed)
                        {
                            var old = picPreview.Image;
                            picPreview.Image = bmp;
                            old?.Dispose();
                        }
                    }));
                else
                {
                    var old = picPreview.Image;
                    picPreview.Image = bmp;
                    old?.Dispose();
                }
            }
            catch { }
        }

        private void btnChup_Click(object sender, EventArgs e)
        {
            if (picPreview.Image == null)
            {
                MessageBox.Show("Webcam chưa có hình ảnh!");
                return;
            }
            AnhChup = (Image)picPreview.Image.Clone();
            DungWebcam();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            DungWebcam();
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        void DungWebcam()
        {
            try
            {
                if (_device != null && _device.IsRunning)
                {
                    _device.SignalToStop();
                    _device.WaitForStop();
                    _device.NewFrame -= Device_NewFrame;
                }
            }
            catch { }
        }

        private void frmWebcam_FormClosing(object sender, FormClosingEventArgs e)
        {
            DungWebcam();
        }
    }
}