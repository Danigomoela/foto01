using AForge.Video;
using AForge.Video.DirectShow;
namespace foto01
{
    public partial class Form1 : Form
    {
        private FilterInfoCollection videoDevices;   // Lista de cámaras disponibles
        private VideoCaptureDevice videoSource;      // Dispositivo de captura actual

        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // Buscar cámaras disponibles
            videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);

            if (videoDevices.Count == 0)
            {
                MessageBox.Show("No se encontró ninguna cámara");
                return;
            }

            // Usar la primera cámara detectada
            videoSource = new VideoCaptureDevice(videoDevices[0].MonikerString);
            videoSource.NewFrame += new NewFrameEventHandler(VideoSource_NewFrame);

            videoSource.Start();
        }
        private void VideoSource_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            // Mostrar la imagen en tiempo real en el PictureBox
            Bitmap bmp = (Bitmap)eventArgs.Frame.Clone();
            pictureBox1.Image = bmp;
        }

        private void btnCapturar_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                // Guardar la foto en la carpeta del proyecto
                string filePath = $"C:\\Users\\danie\\Pictures\\captura_{DateTime.Now:yyyyMMdd_HHmmss}.jpg";
                pictureBox1.Image.Save(filePath, System.Drawing.Imaging.ImageFormat.Jpeg);
                MessageBox.Show($"Imagen guardada en: {filePath}");
            }
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Detener la cámara al cerrar el programa
            if (videoSource != null && videoSource.IsRunning)
                videoSource.Stop();
        }
    }
}
