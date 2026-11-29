using OpenCvSharp;
using OpenCvSharp.Extensions;
using OpenCvSharp.Face;

namespace FaceRecognition
{
    public partial class Form1 : Form
    {
        private const string CascadeFileName = "haarcascade_frontalface_alt.xml";
        private const string DefaultModelFileName = "trainingData.yml";
        private const double ConfidenceThreshold = 70.0;

        private VideoCapture? _capture;
        private CascadeClassifier? _faceCascade;
        private LBPHFaceRecognizer? _recognizer;
        private Mat? _frame;
        private bool _isTrained;
        private bool _isWebcamRunning;

        private readonly Dictionary<int, string> _labels = new()
        {
            { 0, "Person 0" },
            { 1, "Alice" },
            { 2, "Bob" }
        };

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            string cascadePath = Path.Combine(AppContext.BaseDirectory, CascadeFileName);
            if (!File.Exists(cascadePath))
            {
                lblStatus.Text = "Status : Cascade missing";
                MessageBox.Show($"Face cascade file not found:\n{cascadePath}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _faceCascade = new CascadeClassifier(cascadePath);
            _recognizer = LBPHFaceRecognizer.Create();
            _frame = new Mat();

            string modelPath = Path.Combine(AppContext.BaseDirectory, DefaultModelFileName);
            if (File.Exists(modelPath))
            {
                LoadModel(modelPath);
            }
            else
            {
                lblStatus.Text = "Status : No model loaded";
            }
        }

        private void LoadModel(string modelPath)
        {
            if (_recognizer == null) return;

            try
            {
                _recognizer.Read(modelPath);
                _isTrained = true;
                lblStatus.Text = $"Status : Model loaded ({Path.GetFileName(modelPath)})";
            }
            catch (Exception ex)
            {
                _isTrained = false;
                lblStatus.Text = "Status : Model load failed";
                MessageBox.Show($"Could not load model:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnWebcam_Click(object? sender, EventArgs e)
        {
            if (_isWebcamRunning)
            {
                StopWebcam();
            }
            else
            {
                StartWebcam();
            }
        }

        private void StartWebcam()
        {
            if (_faceCascade == null || _faceCascade.Empty())
            {
                MessageBox.Show("Face cascade is not loaded.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _capture = new VideoCapture(0);
            if (!_capture.IsOpened())
            {
                _capture.Dispose();
                _capture = null;
                MessageBox.Show("Could not open webcam.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _isWebcamRunning = true;
            btnWebcam.Text = "Stop Webcam";
            lblStatus.Text = "Status : Webcam Running";
            timer1.Start();
        }

        private void StopWebcam()
        {
            timer1.Stop();
            _isWebcamRunning = false;
            btnWebcam.Text = "Start Webcam";

            _capture?.Release();
            _capture?.Dispose();
            _capture = null;

            lblStatus.Text = "Status : Idle";
        }

        private void btnLoadImage_Click(object? sender, EventArgs e)
        {
            if (_faceCascade == null || _faceCascade.Empty())
            {
                MessageBox.Show("Face cascade is not loaded.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_isWebcamRunning)
            {
                StopWebcam();
            }

            using var openFileDialog = new OpenFileDialog
            {
                Title = "Select an Image to Scan",
                Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|All Files (*.*)|*.*"
            };

            if (openFileDialog.ShowDialog() != DialogResult.OK) return;

            using var image = Cv2.ImRead(openFileDialog.FileName);
            if (image.Empty())
            {
                MessageBox.Show("Could not read the selected image.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int detectedCount = ProcessAndDrawFaces(image);
            lblStatus.Text = $"Status : {detectedCount} face(s) detected";
        }

        private void btnLoadModel_Click(object? sender, EventArgs e)
        {
            using var openFileDialog = new OpenFileDialog
            {
                Title = "Select Trained Model (.yml)",
                Filter = "YAML Model Files (*.yml;*.yaml)|*.yml;*.yaml|All Files (*.*)|*.*"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                LoadModel(openFileDialog.FileName);
            }
        }

        private void timer1_Tick(object? sender, EventArgs e)
        {
            if (_capture == null || !_capture.IsOpened() || _frame == null) return;

            _capture.Read(_frame);
            if (_frame.Empty()) return;

            ProcessAndDrawFaces(_frame);
        }

        private int ProcessAndDrawFaces(Mat frame)
        {
            if (_faceCascade == null || _faceCascade.Empty()) return 0;

            using var gray = new Mat();
            Cv2.CvtColor(frame, gray, ColorConversionCodes.BGR2GRAY);
            Cv2.EqualizeHist(gray, gray);

            Rect[] faces = _faceCascade.DetectMultiScale(
                gray,
                scaleFactor: 1.1,
                minNeighbors: 5,
                flags: HaarDetectionTypes.ScaleImage,
                minSize: new OpenCvSharp.Size(30, 30));

            foreach (var face in faces)
            {
                string displayName = "Detected";
                Scalar boxColor = Scalar.LimeGreen;

                if (_isTrained && _recognizer != null)
                {
                    using var faceRoi = new Mat(gray, face);
                    _recognizer.Predict(faceRoi, out int predictedId, out double confidence);

                    if (confidence < ConfidenceThreshold)
                    {
                        string? labelName = _recognizer.GetLabelInfo(predictedId);
                        if (string.IsNullOrWhiteSpace(labelName) &&
                            !_labels.TryGetValue(predictedId, out labelName))
                        {
                            labelName = $"ID {predictedId}";
                        }

                        displayName = $"{labelName} ({confidence:F0})";
                    }
                    else
                    {
                        displayName = $"Unknown ({confidence:F0})";
                        boxColor = Scalar.OrangeRed;
                    }
                }

                Cv2.Rectangle(frame, face, boxColor, 2);
                int textY = Math.Max(face.Y - 10, 20);
                Cv2.PutText(frame, displayName, new OpenCvSharp.Point(face.X, textY),
                    HersheyFonts.HersheySimplex, 0.8, boxColor, 2);
            }

            Image? oldImage = pictureBox1.Image;
            pictureBox1.Image = BitmapConverter.ToBitmap(frame);
            oldImage?.Dispose();

            return faces.Length;
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            StopWebcam();
            pictureBox1.Image?.Dispose();
            pictureBox1.Image = null;
            _faceCascade?.Dispose();
            _recognizer?.Dispose();
            _frame?.Dispose();
        }
    }
}
