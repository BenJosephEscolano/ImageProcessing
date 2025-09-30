using System.Xml;
using WebCamLib;

namespace ImageProcessing
{
    public partial class Form1 : Form
    {
        private Bitmap originalImage;
        Device webcam;
        private System.Windows.Forms.Timer webcamTimer;
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void loadImageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Select an image";
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    if (webcamTimer != null)
                    {
                        webcamTimer.Stop();
                        webcamTimer.Dispose();
                        webcamTimer = null;
                    }
                    if (webcam != null)
                    {
                        webcam.Stop();
                        webcam = null;
                    }

                    if (inputBox.Image != null)
                        inputBox.Image.Dispose();

                    originalImage = new Bitmap(ofd.FileName);
                    inputBox.Image = originalImage;
                }

            }

        }

        private void basicCopyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (originalImage != null)
            {
                if (webcamTimer != null)
                {
                    webcamTimer.Tick -= WebcamTimer_BasicCopy;
                    webcamTimer.Tick += WebcamTimer_BasicCopy;
                }
                else
                    basicCopy();
            }
            else
            {
                MessageBox.Show("Hoy! Wakoy image i-copy", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void WebcamTimer_BasicCopy(object sender, EventArgs e)
        {
            basicCopy();
        }

        private void basicCopy()
        {
            Bitmap copiedImage = new Bitmap(originalImage);

            if (outputBox.Image != null)
                outputBox.Image.Dispose();

            outputBox.Image = copiedImage;

            outputPlusBox.Image = null;
        }

        private void greyscaleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (originalImage != null)
            {
                Bitmap grayImage = new Bitmap(originalImage.Width, originalImage.Height);

                for (int y = 0; y < originalImage.Height; y++)
                {
                    for (int x = 0; x < originalImage.Width; x++)
                    {
                        Color originalColor = originalImage.GetPixel(x, y);
                        int grayValue = (originalColor.R + originalColor.G + originalColor.B) / 3;
                        Color grayColor = Color.FromArgb(grayValue, grayValue, grayValue);
                        grayImage.SetPixel(x, y, grayColor);
                    }
                }
                outputBox.Image = grayImage;
                outputPlusBox.Image = null;
            }
            else
            {
                MessageBox.Show("Hoy! Wakoy image i-greyscale", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void colorInversionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (originalImage != null)
            {
                Bitmap invertedImage = new Bitmap(originalImage.Width, originalImage.Height);

                for (int y = 0; y < originalImage.Height; y++)
                {
                    for (int x = 0; x < originalImage.Width; x++)
                    {
                        Color originalColor = originalImage.GetPixel(x, y);

                        int invertedR = 255 - originalColor.R;
                        int invertedG = 255 - originalColor.G;
                        int invertedB = 255 - originalColor.B;

                        Color invertedColor = Color.FromArgb(invertedR, invertedG, invertedB);

                        invertedImage.SetPixel(x, y, invertedColor);
                    }
                }

                outputBox.Image = invertedImage;
                outputPlusBox.Image = null;
            }
            else
            {
                MessageBox.Show("Hoy! Wakoy image i-invert!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void histogramToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void greyscaleHistogramToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (originalImage != null)
            {
                int[] histogram = new int[256];
                Bitmap grayImage = new Bitmap(originalImage.Width, originalImage.Height);

                for (int y = 0; y < originalImage.Height; y++)
                {
                    for (int x = 0; x < originalImage.Width; x++)
                    {
                        Color originalColor = originalImage.GetPixel(x, y);
                        int grayValue = (originalColor.R + originalColor.G + originalColor.B) / 3;
                        Color grayColor = Color.FromArgb(grayValue, grayValue, grayValue);
                        grayImage.SetPixel(x, y, grayColor);
                    }
                }
                outputPlusBox.Image = grayImage;
                // Count pixel intensities (weighted grayscale)
                for (int y = 0; y < originalImage.Height; y++)
                {
                    for (int x = 0; x < originalImage.Width; x++)
                    {
                        Color c = originalImage.GetPixel(x, y);
                        int gray = (int)(0.3 * c.R + 0.59 * c.G + 0.11 * c.B);
                        histogram[gray]++;
                    }
                }
                int max = histogram.Max();
                Bitmap histImage = new Bitmap(256, 100);

                using (Graphics g = Graphics.FromImage(histImage))
                {
                    g.Clear(Color.White);

                    // Draw each intensity as a vertical bar
                    for (int i = 0; i < 256; i++)
                    {
                        int barHeight = (int)(histogram[i] / (float)max * histImage.Height);
                        g.DrawLine(Pens.Black, i, histImage.Height, i, histImage.Height - barHeight);
                    }
                }

                // Show in PictureBox
                outputBox.Image = histImage;
            }
            else
            {
                MessageBox.Show("Hey, no image no histogram!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void rGBHistogramoptionalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (originalImage != null)
            {
                Bitmap copiedImage = new Bitmap(originalImage);
                outputPlusBox.Image = copiedImage;

                int[] rHist = new int[256];
                int[] gHist = new int[256];
                int[] bHist = new int[256];

                for (int y = 0; y < originalImage.Height; y++)
                {
                    for (int x = 0; x < originalImage.Width; x++)
                    {
                        Color c = originalImage.GetPixel(x, y);
                        rHist[c.R]++;
                        gHist[c.G]++;
                        bHist[c.B]++;
                    }
                }
                int max = Math.Max(Math.Max(rHist.Max(), gHist.Max()), bHist.Max());

                // Create bitmap to draw histogram
                Bitmap histImage = new Bitmap(256, 100);

                using (Graphics g = Graphics.FromImage(histImage))
                {
                    g.Clear(Color.White);

                    int barWidth = 1; // width per channel
                    for (int i = 0; i < 256; i++)
                    {
                        int rHeight = (int)(rHist[i] / (float)max * histImage.Height);
                        int gHeight = (int)(gHist[i] / (float)max * histImage.Height);
                        int bHeight = (int)(bHist[i] / (float)max * histImage.Height);

                        g.DrawLine(Pens.Red, i * 3, histImage.Height, i * 3, histImage.Height - rHeight);
                        g.DrawLine(Pens.Green, i * 3 + 1, histImage.Height, i * 3 + 1, histImage.Height - gHeight);
                        g.DrawLine(Pens.Blue, i * 3 + 2, histImage.Height, i * 3 + 2, histImage.Height - bHeight);
                    }
                }

                outputBox.Image = histImage;
            }
            else
            {
                MessageBox.Show("Hey, no image no histogram!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void sepiaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (originalImage != null)
            {
                Bitmap sepiaImage = new Bitmap(originalImage.Width, originalImage.Height);

                for (int y = 0; y < originalImage.Height; y++)
                {
                    for (int x = 0; x < originalImage.Width; x++)
                    {
                        Color originalColor = originalImage.GetPixel(x, y);

                        int tr = (int)(0.393 * originalColor.R + 0.769 * originalColor.G + 0.189 * originalColor.B);
                        int tg = (int)(0.349 * originalColor.R + 0.686 * originalColor.G + 0.168 * originalColor.B);
                        int tb = (int)(0.272 * originalColor.R + 0.534 * originalColor.G + 0.131 * originalColor.B);

                        // Clamp values to 0–255
                        tr = Math.Min(255, tr);
                        tg = Math.Min(255, tg);
                        tb = Math.Min(255, tb);

                        Color sepiaColor = Color.FromArgb(tr, tg, tb);
                        sepiaImage.SetPixel(x, y, sepiaColor);
                    }
                }

                outputBox.Image = sepiaImage;
                outputPlusBox.Image = null;
            }
            else
            {
                MessageBox.Show("Hoy! Wakoy image i-sepia!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (outputBox.Image != null)
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Title = "Save Processed Image";
                    sfd.Filter = "PNG Image|*.png|JPEG Image|*.jpg|Bitmap Image|*.bmp";
                    sfd.FileName = "processed_image";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        // Determine selected format
                        System.Drawing.Imaging.ImageFormat format = System.Drawing.Imaging.ImageFormat.Png;

                        switch (System.IO.Path.GetExtension(sfd.FileName).ToLower())
                        {
                            case ".jpg":
                            case ".jpeg":
                                format = System.Drawing.Imaging.ImageFormat.Jpeg;
                                break;
                            case ".bmp":
                                format = System.Drawing.Imaging.ImageFormat.Bmp;
                                break;
                        }

                        // Save the image
                        outputBox.Image.Save(sfd.FileName, format);
                        MessageBox.Show("Image saved successfully!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            else
            {
                MessageBox.Show("Hoy, wakoy image i-save!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void loadSecondImageToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void subtractToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void subtractionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (originalImage != null)
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Title = "Select an image";
                    ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        originalImage = new Bitmap(ofd.FileName);
                        outputPlusBox.Image = originalImage;
                    }
                }
                Color myGreen = Color.FromArgb(0, 255, 0);
                int greyGreen = (myGreen.R + myGreen.G + myGreen.B) / 3;
                int threshold = 120;
                Bitmap imageA = new Bitmap(inputBox.Image);
                Bitmap imageB = new Bitmap(outputPlusBox.Image);
                Bitmap resultImage = new Bitmap(imageB.Width, imageB.Height);

                for (int x = 0; x < imageB.Width; x++)
                {
                    for (int y = 0; y < imageB.Height; y++)
                    {
                        Color pixelB = imageB.GetPixel(x, y);
                        Color pixelA = imageA.GetPixel(x, y);

                        int diffR = Math.Abs(pixelB.R - myGreen.R);
                        int diffG = Math.Abs(pixelB.G - myGreen.G);
                        int diffB = Math.Abs(pixelB.B - myGreen.B);

                        int colorDiff = diffR + diffG + diffB;

                        if (colorDiff < threshold)
                            resultImage.SetPixel(x, y, pixelA);
                        else
                            resultImage.SetPixel(x, y, pixelB);
                    }
                }

                //for (int x = 0; x < imageB.Width; x++)
                //    for (int y = 0; y < imageB.Height; y++)
                //    {
                //        Color pixel = imageB.GetPixel(x, y);
                //        Color backpixel = imageA.GetPixel(x, y);
                //        int grey = (pixel.R + pixel.G + pixel.B) / 3;
                //        int subtractvalue = Math.Abs(grey - greyGreen);
                //        if (subtractvalue < threshold)
                //            resultImage.SetPixel(x, y, pixel);
                //        else
                //            resultImage.SetPixel(x, y, backpixel);
                //    }
                outputBox.Image = resultImage;
            }
            else
            {
                MessageBox.Show("Hoy! Wakoy image i-subtract", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void useWebcamToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Device[] devices = DeviceManager.GetAllDevices();
            MessageBox.Show("devices");
            if (devices.Length > 0)
            {
                webcam = devices[0];
                string list = string.Join("\n", devices.Select(d => d.Name));
                MessageBox.Show("Devices:\n" + list);

            }
            else
                MessageBox.Show("Hoy! Wakay webcam", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if (webcam != null)
            {
                MessageBox.Show("timer");
                webcamTimer = new System.Windows.Forms.Timer();
                webcamTimer.Interval = 100;
                webcamTimer.Tick += (s, ev) => CaptureFrame();
                webcamTimer.Start();
            }
        }
        private void CaptureFrame()
        {
            webcam.Sendmessage();
            IDataObject data = Clipboard.GetDataObject();
            if (data != null && data.GetDataPresent(DataFormats.Bitmap))
            {
                Bitmap frame = (Bitmap)data.GetData(DataFormats.Bitmap);
                inputBox.Image?.Dispose();
                originalImage = (Bitmap)frame.Clone();
                inputBox.Image = originalImage;
            }
        }

        private void gaussianBlurToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (originalImage != null)
            {
                Bitmap copiedImage = new Bitmap(originalImage);

                if (outputBox.Image != null)
                    outputBox.Image.Dispose();
                BitmapFilter.Blur(copiedImage);
                outputBox.Image = copiedImage;

                outputPlusBox.Image = null;
            }
            else
            {
                MessageBox.Show("Hoy! Wakoy image i-blur", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void smoothToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (originalImage != null)
            {
                Bitmap copiedImage = new Bitmap(originalImage);

                if (outputBox.Image != null)
                    outputBox.Image.Dispose();
                BitmapFilter.Smooth(copiedImage);
                outputBox.Image = copiedImage;

                outputPlusBox.Image = null;
            }
            else
            {
                MessageBox.Show("Hoy! Wakoy image i-smooth", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void sharpenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (originalImage != null)
            {
                Bitmap copiedImage = new Bitmap(originalImage);

                if (outputBox.Image != null)
                    outputBox.Image.Dispose();
                BitmapFilter.Sharpen(copiedImage);
                outputBox.Image = copiedImage;

                outputPlusBox.Image = null;
            }
            else
            {
                MessageBox.Show("Hoy! Wakoy image i-sharp", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void meanRemovalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (originalImage != null)
            {
                Bitmap copiedImage = new Bitmap(originalImage);

                if (outputBox.Image != null)
                    outputBox.Image.Dispose();
                BitmapFilter.Mean(copiedImage);
                outputBox.Image = copiedImage;

                outputPlusBox.Image = null;
            }
            else
            {
                MessageBox.Show("Hoy! Wakoy image i-mean", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void smoothToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void laplascianToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (originalImage != null)
            {
                Bitmap copiedImage = new Bitmap(originalImage);

                if (outputBox.Image != null)
                    outputBox.Image.Dispose();
                BitmapFilter.EmbossingL(copiedImage);
                outputBox.Image = copiedImage;

                outputPlusBox.Image = null;
            }
            else
            {
                MessageBox.Show("Hoy! Wakoy image i-emboss", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void horzintalVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (originalImage != null)
            {
                Bitmap copiedImage = new Bitmap(originalImage);

                if (outputBox.Image != null)
                    outputBox.Image.Dispose();
                BitmapFilter.EmbossingHV(copiedImage);
                outputBox.Image = copiedImage;

                outputPlusBox.Image = null;
            }
            else
            {
                MessageBox.Show("Hoy! Wakoy image i-emboss", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void allDirectionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (originalImage != null)
            {
                Bitmap copiedImage = new Bitmap(originalImage);

                if (outputBox.Image != null)
                    outputBox.Image.Dispose();
                BitmapFilter.EmbossingAll(copiedImage);
                outputBox.Image = copiedImage;

                outputPlusBox.Image = null;
            }
            else
            {
                MessageBox.Show("Hoy! Wakoy image i-emboss", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void lossyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (originalImage != null)
            {
                Bitmap copiedImage = new Bitmap(originalImage);

                if (outputBox.Image != null)
                    outputBox.Image.Dispose();
                BitmapFilter.EmbossingLossy(copiedImage);
                outputBox.Image = copiedImage;

                outputPlusBox.Image = null;
            }
            else
            {
                MessageBox.Show("Hoy! Wakoy image i-emboss", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void horizontalOnlyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (originalImage != null)
            {
                Bitmap copiedImage = new Bitmap(originalImage);

                if (outputBox.Image != null)
                    outputBox.Image.Dispose();
                BitmapFilter.EmbossingHorizontal(copiedImage);
                outputBox.Image = copiedImage;

                outputPlusBox.Image = null;
            }
            else
            {
                MessageBox.Show("Hoy! Wakoy image i-emboss", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void verticalOnlyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (originalImage != null)
            {
                Bitmap copiedImage = new Bitmap(originalImage);

                if (outputBox.Image != null)
                    outputBox.Image.Dispose();
                BitmapFilter.EmbossingVertical(copiedImage);
                outputBox.Image = copiedImage;

                outputPlusBox.Image = null;
            }
            else
            {
                MessageBox.Show("Hoy! Wakoy image i-emboss", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
