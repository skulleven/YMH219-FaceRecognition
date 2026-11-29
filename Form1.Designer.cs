namespace FaceRecognition
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnWebcam = new Button();
            btnLoadImage = new Button();
            btnLoadModel = new Button();
            lblStatus = new Label();
            pictureBox1 = new PictureBox();
            timer1 = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnWebcam
            // 
            btnWebcam.Location = new Point(24, 24);
            btnWebcam.Name = "btnWebcam";
            btnWebcam.Size = new Size(150, 35);
            btnWebcam.TabIndex = 0;
            btnWebcam.Text = "Start Webcam";
            btnWebcam.UseVisualStyleBackColor = true;
            btnWebcam.Click += btnWebcam_Click;
            // 
            // btnLoadImage
            // 
            btnLoadImage.Location = new Point(24, 72);
            btnLoadImage.Name = "btnLoadImage";
            btnLoadImage.Size = new Size(150, 35);
            btnLoadImage.TabIndex = 1;
            btnLoadImage.Text = "Scan Image";
            btnLoadImage.UseVisualStyleBackColor = true;
            btnLoadImage.Click += btnLoadImage_Click;
            // 
            // btnLoadModel
            // 
            btnLoadModel.Location = new Point(24, 120);
            btnLoadModel.Name = "btnLoadModel";
            btnLoadModel.Size = new Size(150, 35);
            btnLoadModel.TabIndex = 2;
            btnLoadModel.Text = "Load Model (.yml)";
            btnLoadModel.UseVisualStyleBackColor = true;
            btnLoadModel.Click += btnLoadModel_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(24, 175);
            lblStatus.MaximumSize = new Size(150, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(76, 15);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "Status : Idle";
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(196, 24);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(580, 402);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // timer1
            // 
            timer1.Interval = 30;
            timer1.Tick += timer1_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblStatus);
            Controls.Add(btnLoadModel);
            Controls.Add(btnLoadImage);
            Controls.Add(pictureBox1);
            Controls.Add(btnWebcam);
            Name = "Form1";
            Text = "Face Recognition";
            Load += Form1_Load;
            FormClosing += Form1_FormClosing;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnWebcam;
        private Button btnLoadImage;
        private Button btnLoadModel;
        private Label lblStatus;
        private PictureBox pictureBox1;
        private System.Windows.Forms.Timer timer1;
    }
}
