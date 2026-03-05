using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic.FileIO;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.IO;
using System.Globalization;

namespace gb_video_capture_decode
{
    public partial class Form1 : Form
    {
        private uint COLUMN_TIMESTAMP = 0;
        private uint COLUMN_VSYNC = 1;
        private uint COLUMN_HSYNC = 2;
        private uint COLUMN_CLK = 3;
        private uint COLUMN_D1 = 4;
        private uint COLUMN_D0 = 5;

        private const string baseTitle = "GB Video Capture Decode";

        // Add progress tracking for large files
        private System.Diagnostics.Stopwatch processingStopwatch = new System.Diagnostics.Stopwatch();
        private long totalBytesProcessed = 0;
        private long totalFileSize = 0;

        //private const uint MAX_FRAMES = 100;


        private List<Bitmap> bitmaps = new List<Bitmap>();
        private List<long> frameStartTimestamps = new List<long>();
        private int bitmap_index = 0;

        private List<byte> pixels = new List<byte>(new byte[160*144]);

        private DateTime lastFrameHoldUntil = DateTime.MinValue;

        private bool useSmoothScaling = false;
        
        // Store the original aspect ratio of the PictureBox (160:144 = 10:9)
        private readonly double originalAspectRatio = 160.0 / 144.0;
        private bool isResizingPictureBox = false; // Prevent recursion during resize
        
        private bool isPlaying = false;
        private DateTime lastFrameTime = DateTime.MinValue; // retained for legacy; current playback pacing uses stopwatch-based accumulator
        private double playbackAccumulatorMs = 0;
        private long playbackLastTick = 0;

        public Form1()
        {
            InitializeComponent();
        }


        private void ToggleScalingMode()
        {
            useSmoothScaling = checkBoxSmooth.Checked;
            pictureBox1.Invalidate(); // Force repaint
            UpdateFormTitle(); // Update title to show current mode
        }
        
        private void PictureBox1_Paint(object sender, PaintEventArgs e)
        {
            var pictureBox = (PictureBox)sender;
            
            // Always clear the background first
            e.Graphics.Clear(pictureBox.BackColor);
            
            if (pictureBox1.Image == null)
                return;

            var image = pictureBox.Image;
            
            if (useSmoothScaling)
            {
                // Use default high-quality scaling (smooth)
                e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                e.Graphics.CompositingQuality = CompositingQuality.HighQuality;
            }
            else
            {
                // Use nearest neighbor interpolation for pixel-perfect scaling
                e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
                e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
                e.Graphics.CompositingQuality = CompositingQuality.HighSpeed;
            }
            
            // Calculate scaling to fit the image in the PictureBox while maintaining aspect ratio
            float scaleX = (float)pictureBox.Width / image.Width;
            float scaleY = (float)pictureBox.Height / image.Height;
            float scale = Math.Min(scaleX, scaleY);
            
            // Calculate centered position
            int scaledWidth = (int)(image.Width * scale);
            int scaledHeight = (int)(image.Height * scale);
            int x = (pictureBox.Width - scaledWidth) / 2;
            int y = (pictureBox.Height - scaledHeight) / 2;
            
            // Draw the image with the selected scaling mode
            e.Graphics.DrawImage(image, x, y, scaledWidth, scaledHeight);
        }

        private void UpdateFormTitle()
        {
            string scalingMode = useSmoothScaling ? " [Smooth]" : " [Pixel Perfect]";

            if (bitmaps.Count > 0)
            {
                this.Text = string.Format("{0} - Complete ({1} frames){2}", baseTitle, bitmaps.Count, scalingMode);
            }
            else
            {
                this.Text = baseTitle + scalingMode;
            }
        }

        private bool ValidateColumns()
        {
            COLUMN_TIMESTAMP = (uint)numericUpDownTimestamp.Value;
            COLUMN_HSYNC = (uint)numericUpDownHSync.Value;
            COLUMN_D1 = (uint)numericUpDownData1.Value;
            COLUMN_D0 = (uint)numericUpDownData0.Value;
            COLUMN_CLK = (uint)numericUpDownClock.Value;
            COLUMN_VSYNC = (uint)numericUpDownVSync.Value;
            HashSet<uint> columns = new HashSet<uint>
            {
                COLUMN_TIMESTAMP,
                COLUMN_HSYNC,
                COLUMN_D1,
                COLUMN_D0,
                COLUMN_CLK,
                COLUMN_VSYNC
            };
            if (columns.Count != 6)
            {
                MessageBox.Show("Column numbers must be unique!", "Invalid Columns", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }
            return true;
        }        
        
        private void button_load_Click(object sender, EventArgs e)
        {
            if (!ValidateColumns())
                return;            
            
            bitmaps.Clear();
            frameStartTimestamps.Clear();
            bitmap_index = 0;
            pictureBox1.Image = null; // Clear the current image
            pictureBox1.Invalidate(); // Force repaint to clear display
            label_frame.Text = "";

            string filename = textBox_filepath.Text;

            if (string.IsNullOrEmpty(filename))
            {
                textBox_filepath.Focus();
                return;
            }

            if (!System.IO.File.Exists(filename))
            {
                MessageBox.Show("File not found: " + filename, "File not found!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                textBox_filepath.Focus();
                textBox_filepath.SelectAll();
                return;
            }              
            
            // Process file asynchronously to keep UI responsive
            ProcessFileAsync(filename);
        }

        private async void ProcessFileAsync(string filename)
        {
            // Show progress and disable UI during processing
            this.UseWaitCursor = true;
            this.Enabled = false;
            this.Text = baseTitle + " - Processing...";

            try
            {
                await Task.Run(() => ProcessCsvFileOptimized(filename));
                  if (bitmaps.Count > 0)
                {
                    pictureBox1.Image = bitmaps[0];
                    pictureBox1.Invalidate(); 
                    
                    // Force repaint with new image
                    label_frame.Text = string.Format("Frame:  {0}/{1}", bitmap_index + 1, bitmaps.Count);
                }
                
                Console.WriteLine("Processing complete. Frames: {0}", bitmaps.Count);
                UpdateFormTitle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error processing file: " + ex.Message, "Processing Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Text = baseTitle + " - Error";
            }
            finally
            {
                this.UseWaitCursor = false;
                this.Enabled = true;
            }
        }

        private void ProcessCsvFileOptimized(string filename)
        {
            const int BUFFER_SIZE = 65536; // Larger buffer for better I/O performance
            int framecount = 0;
            int maxFrames = (int)numericUpDownMaxFrames.Value;

            // Pre-calculate color lookup table for performance
            Color[] colorLookup = new Color[4];
            colorLookup[0] = Color.White;     // 0b00
            colorLookup[1] = Color.LightGray; // 0b01
            colorLookup[2] = Color.DarkGray;  // 0b10
            colorLookup[3] = Color.Black;     // 0b11

            // Get file size for progress reporting
            var fileInfo = new System.IO.FileInfo(filename);
            totalFileSize = fileInfo.Length;
            totalBytesProcessed = 0;
            processingStopwatch.Restart();

            // Local helper to keep byte-count/progress accurate even while inside frame parsing
            void TrackProgress(int lineLength)
            {
                totalBytesProcessed += lineLength + 2; // +2 for \r\n

                // Update progress every ~50k lines
                if (totalBytesProcessed % (1000 * 50) == 0)
                {
                    ThreadSafeDelegate(delegate { UpdateProgress(); });

                    // Periodic GC to keep memory stable on large files
                    if (framecount > 0 && framecount % 10 == 0)
                    {
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                    }
                }
            }

            using (var fileStream = new System.IO.FileStream(filename, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.Read, BUFFER_SIZE))
            using (var reader = new System.IO.StreamReader(fileStream, Encoding.UTF8, true, BUFFER_SIZE))
            {
                // Skip header if present
                string line = reader.ReadLine();
                if (line != null && line.StartsWith("Time"))
                {
                    line = reader.ReadLine(); // Read first data line
                }

                char state_vsync_last = '0'; // force a clean rising-edge detect for the first frame
                if (line != null && ParseCsvLine(line, out var initVsync, out _, out _, out _, out _))
                {
                    // Do not seed with the current VSYNC level; we want the first observed 0->1 edge to trigger
                }
                
                while (line != null && framecount < maxFrames)
                {
                    TrackProgress(line.Length);

                    // Fast CSV parsing without unnecessary allocations
                    if (ParseCsvLine(line, out var vsync, out var hsync, out var clk, out var d1, out var d0))
                    {
                        long currentTimestamp = ParseTimestampFromLine(line);

                        // Use VSYNC rising edge (0 -> 1) as frame start (no debounce gating to avoid missed frames)
                        if (vsync == '1' && state_vsync_last == '0')
                        {
                            framecount++;
                            state_vsync_last = vsync; // Avoid immediate re-trigger inside frame parsing
                            
                            if (framecount <= maxFrames)
                            {
                                // Process the frame without consuming the next VSYNC edge
                                line = ProcessFrameOptimized(reader, colorLookup, out var frameBitmap, out var linesCaptured, ref state_vsync_last, TrackProgress);

                                // Accept any frame that produced at least 120 lines; pad/truncate was already handled inside
                                const int MIN_ACCEPT_LINES = 120;
                                if (frameBitmap != null && linesCaptured >= MIN_ACCEPT_LINES)
                                {
                                    bitmaps.Add(frameBitmap);
                                    frameStartTimestamps.Add(currentTimestamp);
                                }
                                else
                                {
                                    // Drop incomplete frame and adjust frame counter so numbering stays aligned
                                    framecount--;
                                }

                                Debug.WriteLine($"Frame {framecount} captured lines={linesCaptured}");

                                // If we already read the next VSYNC line inside the frame parser, continue with it
                                if (line != null)
                                    continue;
                            }
                        }
                        
                        state_vsync_last = vsync;
                    }
                    
                    line = reader.ReadLine();
                }
            }

            processingStopwatch.Stop();

            Debug.WriteLine($"Finished processing {framecount} frames. Total bytes: {totalBytesProcessed}. Time: {processingStopwatch.Elapsed.TotalSeconds:F2} seconds.");
        }

        private void UpdateProgress()
        {
            if (totalFileSize > 0)
            {
                double progressPercent = ((double)totalBytesProcessed / totalFileSize) * 100;
                double processingRate = totalBytesProcessed / processingStopwatch.Elapsed.TotalSeconds / 1024 / 1024; // MB/s
                
                this.Text = string.Format("{0} - Processing: {1:F1}% ({2:F1} MB/s)", 
                    baseTitle, progressPercent, processingRate);
            }
        }

        private bool ParseCsvLine(string line, out char vsync, out char hsync, out char clk, out char d1, out char d0)
        {
            vsync = hsync = clk = d1 = d0 = '0';
            
            if (string.IsNullOrEmpty(line))
                return false;

            // Fast parsing without Split() to avoid allocations
            int commaCount = 0;
            int startIdx = 0;
            
            for (int i = 0; i < line.Length; i++)
            {
                if (line[i] == ',' || i == line.Length - 1)
                {
                    if (commaCount == COLUMN_VSYNC && startIdx < line.Length)
                        vsync = line[startIdx];
                    else if (commaCount == COLUMN_HSYNC && startIdx < line.Length)
                        hsync = line[startIdx];
                    else if (commaCount == COLUMN_CLK && startIdx < line.Length)
                        clk = line[startIdx];
                    else if (commaCount == COLUMN_D1 && startIdx < line.Length)
                        d1 = line[startIdx];
                    else if (commaCount == COLUMN_D0 && startIdx < line.Length)
                        d0 = line[startIdx];
                    
                    commaCount++;
                    startIdx = i + 1;
                }
            }
            
            return commaCount >= 5; // Should have at least 6 fields (5 commas)
        }

        private long ParseTimestampFromLine(string line)
        {
            // Respect the user-selected timestamp column; fall back to 0 on parse issues
            if (string.IsNullOrEmpty(line))
                return 0;

            uint targetColumn = COLUMN_TIMESTAMP;
            int commaCount = 0;
            int startIdx = 0;

            for (int i = 0; i < line.Length; i++)
            {
                bool isSeparator = line[i] == ',' || i == line.Length - 1;
                if (!isSeparator)
                    continue;

                int endIdx = line[i] == ',' ? i : i + 1;
                if (commaCount == targetColumn)
                {
                    string field = line.Substring(startIdx, endIdx - startIdx).Trim();

                    if (long.TryParse(field, out var tsLong))
                        return tsLong;

                    if (double.TryParse(field, NumberStyles.Float, CultureInfo.InvariantCulture, out var tsDouble))
                    {
                        // If the value looks like seconds with fractional part, convert to milliseconds to retain precision
                        bool hasFraction = field.IndexOf('.') >= 0 || field.IndexOf('e') >= 0 || field.IndexOf('E') >= 0;
                        if (hasFraction && Math.Abs(tsDouble) < 1_000_000_000.0)
                            return (long)Math.Round(tsDouble * 1000.0);

                        return (long)Math.Round(tsDouble);
                    }

                    return 0;
                }

                commaCount++;
                startIdx = i + 1;
            }

            return 0;
        }

        private string ProcessFrameOptimized(System.IO.StreamReader reader, Color[] colorLookup, out Bitmap bitmap, out int linesCaptured, ref char stateVsyncLast, Action<int> trackProgress)
        {
            const int MIN_FRAME_LINES = 120; // ignore short VSYNC segments

            bitmap = new Bitmap(160, 144, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            linesCaptured = 0;

            // Use byte array for faster manipulation, then copy to bitmap
            byte[] pixelData = new byte[160 * 144 * 4]; // ARGB = 4 bytes per pixel

            int y = 0;
            int pos = 0;
            char hsyncLast = '1'; // Track HSYNC state to detect falling edge
            bool frameStarted = false; // Only allow VSYNC edge to terminate after we've begun the frame
            bool finalized = false;
            char vsyncLastLocal = stateVsyncLast; // Keep local VSYNC state for glitch filtering

            while (y < 144)
            {
                string line = reader.ReadLine();
                if (line == null)
                    break;

                trackProgress(line.Length);

                if (!ParseCsvLine(line, out var vsync, out var hsync, out var clk, out var d1, out var d0))
                {
                    continue;
                }

                // VSYNC rising edge outside a line capture: end frame if we have enough lines
                if (vsync == '1' && vsyncLastLocal == '0' && frameStarted)
                {
                    if (y >= MIN_FRAME_LINES)
                    {
                        if (!finalized)
                        {
                            var bitmapData = bitmap.LockBits(new Rectangle(0, 0, 160, 144),
                                System.Drawing.Imaging.ImageLockMode.WriteOnly,
                                System.Drawing.Imaging.PixelFormat.Format32bppArgb);

                            System.Runtime.InteropServices.Marshal.Copy(pixelData, 0, bitmapData.Scan0, pixelData.Length);
                            bitmap.UnlockBits(bitmapData);
                            finalized = true;
                            linesCaptured = y;
                        }

                        stateVsyncLast = '0'; // reset so caller can see the next 0->1 edge
                        return line; // hand buffered line back to caller
                    }
                    else
                    {
                        // Glitch: ignore and keep capturing
                        vsyncLastLocal = vsync;
                        hsyncLast = hsync;
                        continue;
                    }
                }

                // Detect HSYNC falling edge (1 -> 0) - capture first pixel on THIS line
                if (hsync == '0' && hsyncLast == '1')
                {
                    frameStarted = true;
                    int x = 0;

                    // Capture the first pixel directly from THIS line (where HSYNC falls)
                    byte pixel = 0;
                    if (d1 == '1') pixel |= 2;
                    if (d0 == '1') pixel |= 1;

                    byte newPixel = pixel;
                    if (checkBox_frameblending.Checked && pos < this.pixels.Count)
                    {
                        newPixel |= this.pixels[pos];
                    }

                    if (pos < this.pixels.Count)
                    {
                        this.pixels[pos] = pixel;
                    }
                    pos++;

                    // Set pixel color in byte array
                    Color color = colorLookup[newPixel & 0x3];
                    int pixelIndex = (y * 160 + x) * 4;
                    pixelData[pixelIndex] = color.B;     // Blue
                    pixelData[pixelIndex + 1] = color.G; // Green
                    pixelData[pixelIndex + 2] = color.R; // Red
                    pixelData[pixelIndex + 3] = color.A; // Alpha

                    x++;

                    // Now capture the remaining 159 pixels on clock falling edges
                    char clkLast = clk;

                    while (x < 160)
                    {
                        line = reader.ReadLine();
                        if (line == null)
                            break;

                        trackProgress(line.Length);

                        if (!ParseCsvLine(line, out vsync, out hsync, out clk, out d1, out d0))
                        {
                            continue;
                        }

                        // VSYNC rising mid-frame: if we are near the end (>=138 lines), finalize now
                        if (vsync == '1' && vsyncLastLocal == '0' && frameStarted)
                        {
                            if (y >= 138)
                            {
                                if (!finalized)
                                {
                                    var bitmapData = bitmap.LockBits(new Rectangle(0, 0, 160, 144),
                                        System.Drawing.Imaging.ImageLockMode.WriteOnly,
                                        System.Drawing.Imaging.PixelFormat.Format32bppArgb);

                                    System.Runtime.InteropServices.Marshal.Copy(pixelData, 0, bitmapData.Scan0, pixelData.Length);
                                    bitmap.UnlockBits(bitmapData);
                                    finalized = true;
                                    linesCaptured = y;
                                }

                                stateVsyncLast = '0';
                                return line; // hand current line back to outer loop as start of next frame
                            }

                            // Otherwise treat as glitch and keep capturing
                            vsyncLastLocal = vsync;
                            hsyncLast = hsync;
                            continue;
                        }

                        // Clock falling edge (1 -> 0) - capture pixel
                        if (clk == '0' && clkLast == '1')
                        {
                            pixel = 0;
                            if (d1 == '1') pixel |= 2;
                            if (d0 == '1') pixel |= 1;

                            newPixel = pixel;
                            if (checkBox_frameblending.Checked && pos < this.pixels.Count)
                            {
                                newPixel |= this.pixels[pos];
                            }

                            if (pos < this.pixels.Count)
                            {
                                this.pixels[pos] = pixel;
                            }
                            pos++;

                            // Set pixel color in byte array
                            color = colorLookup[newPixel & 0x3];
                            pixelIndex = (y * 160 + x) * 4;
                            pixelData[pixelIndex] = color.B;     // Blue
                            pixelData[pixelIndex + 1] = color.G; // Green
                            pixelData[pixelIndex + 2] = color.R; // Red
                            pixelData[pixelIndex + 3] = color.A; // Alpha

                            x++;
                        }

                        // Update clock/hsync/vsync state for next pixel
                        clkLast = clk;
                        hsyncLast = hsync;
                        vsyncLastLocal = vsync;
                    }

                    y++;

                    // If we have captured a full frame (144 lines), finalize and hand back the next unread line
                    if (y >= 144)
                    {
                        if (!finalized)
                        {
                            var bitmapData = bitmap.LockBits(new Rectangle(0, 0, 160, 144),
                                System.Drawing.Imaging.ImageLockMode.WriteOnly,
                                System.Drawing.Imaging.PixelFormat.Format32bppArgb);

                        System.Runtime.InteropServices.Marshal.Copy(pixelData, 0, bitmapData.Scan0, pixelData.Length);
                        bitmap.UnlockBits(bitmapData);
                        finalized = true;
                        linesCaptured = y;
                    }

                        // Peek next line for the outer loop so VSYNC edge can be seen there
                        string nextLine = reader.ReadLine();
                        if (nextLine != null)
                        {
                            trackProgress(nextLine.Length);
                        }
                        stateVsyncLast = '0';
                        return nextLine;
                    }
                }

                // Update HSYNC and VSYNC state
                hsyncLast = hsync;
                vsyncLastLocal = vsync;
            }

            if (!finalized)
            {
                var bitmapData = bitmap.LockBits(new Rectangle(0, 0, 160, 144),
                    System.Drawing.Imaging.ImageLockMode.WriteOnly,
                    System.Drawing.Imaging.PixelFormat.Format32bppArgb);

            System.Runtime.InteropServices.Marshal.Copy(pixelData, 0, bitmapData.Scan0, pixelData.Length);
            bitmap.UnlockBits(bitmapData);
            finalized = true;
            linesCaptured = y;
        }

            return null;
        }

        private void button_play_Click(object sender, EventArgs e)
        {
            isPlaying = !isPlaying;
            lastFrameHoldUntil = DateTime.MinValue;
            playbackAccumulatorMs = 0;
            playbackLastTick = Stopwatch.GetTimestamp();
            lastFrameTime = DateTime.Now;
        }

        private void button_next_Click(object sender, EventArgs e)
        {
            isPlaying = false;
            change_bitmap(1);
        }

        private void buttonPrevious_Click(object sender, EventArgs e)
        {
            isPlaying = false;
            change_bitmap(-1);
        }        
        
        private void change_bitmap(int direction)
        {
            if (bitmaps.Count > 0)
            {
                bitmap_index += direction;
                if (bitmap_index < 0)
                    bitmap_index = bitmaps.Count - 1;

                if (bitmap_index >= bitmaps.Count)
                    bitmap_index = 0;

                //Console.WriteLine("idx: {0}", bitmap_index);

                pictureBox1.Image = bitmaps[bitmap_index];
                pictureBox1.Invalidate(); // Force repaint with new image

                label_frame.Text = string.Format("Frame:  {0}/{1}", bitmap_index + 1, bitmaps.Count);
            }
            else
            {
                label_frame.Text = "";
            }
        }


        private void button_save_Click(object sender, EventArgs e)
        {
            SaveImage();
        }


        private void button_browse_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "CSV Files|*.csv";
            openFileDialog1.FileName = "";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                textBox_filepath.Text = openFileDialog1.FileName;
            }
        }

        private void button_save_all_Click(object sender, EventArgs e)
        {
            SaveAllImages();
        }        
          private void Form1_Load(object sender, EventArgs e)
        {
            // Set pixel-perfect scaling as default for authentic Game Boy appearance
            useSmoothScaling = false;
            UpdateFormTitle();

            checkBoxSmooth.Checked = useSmoothScaling;

            numericUpDownTimestamp.Value = COLUMN_TIMESTAMP;
            numericUpDownHSync.Value = COLUMN_HSYNC;
            numericUpDownData1.Value = COLUMN_D1;
            numericUpDownData0.Value = COLUMN_D0;
            numericUpDownClock.Value = COLUMN_CLK;
            numericUpDownVSync.Value = COLUMN_VSYNC;

            ResizePictureBoxWithAspectRatio();
        }


        public void ThreadSafeDelegate(MethodInvoker method)
        {
            if (InvokeRequired)
                BeginInvoke(method);
            else
                method.Invoke();
        }

        private void CopyImage()
        {
            if (pictureBox1.Image == null)
                return;

            Clipboard.SetImage(pictureBox1.Image);
        }

        private void CopyImageScaled()
        { 
            if (pictureBox1.Image == null)
                return;

            Bitmap sourceImage = (Bitmap)pictureBox1.Image;
            Bitmap scaledImage = new Bitmap(pictureBox1.Width, pictureBox1.Height);

            using (Graphics g = Graphics.FromImage(scaledImage))
            {
                if (useSmoothScaling)
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.CompositingQuality = CompositingQuality.HighQuality;
                }
                else
                {
                    g.InterpolationMode = InterpolationMode.NearestNeighbor;
                    g.PixelOffsetMode = PixelOffsetMode.Half;
                    g.CompositingQuality = CompositingQuality.HighSpeed;
                }

                // Calculate scaling to fit the image in the PictureBox while maintaining aspect ratio
                float scaleX = (float)pictureBox1.Width / sourceImage.Width;
                float scaleY = (float)pictureBox1.Height / sourceImage.Height;
                float scale = Math.Min(scaleX, scaleY);

                // Calculate centered position
                int scaledWidth = (int)(sourceImage.Width * scale);
                int scaledHeight = (int)(sourceImage.Height * scale);
                int x = (pictureBox1.Width - scaledWidth) / 2;
                int y = (pictureBox1.Height - scaledHeight) / 2;

                g.DrawImage(sourceImage, x, y, scaledWidth, scaledHeight);
            }

            Clipboard.SetImage(scaledImage);
            
        }

        private void SaveImage()
        {
            if (bitmaps.Count == 0)
                return;

            saveFileDialog1.Filter = "Bitmap Files|*.bmp";
            saveFileDialog1.FileName = "";
            saveFileDialog1.Title = "Save bitmap as:";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                bitmaps[bitmap_index].Save(saveFileDialog1.FileName);
            }
        }


        private void SaveAllImages()
        {
            if (bitmaps.Count == 0)
                return;

            folderBrowserDialog1.Description = "Select a folder to save all bitmaps";
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                string myfolder = folderBrowserDialog1.SelectedPath;
                for (int i = 0; i < bitmaps.Count; i++)
                {
                    bitmaps[i].Save(string.Format("{0}\\capture_{1:D3}.bmp", myfolder, i));
                    Console.WriteLine(string.Format("{0}\\capture_{1:D3}.bmp", myfolder, i));
                }
            }
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CopyImage();
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveImage();
        }

        private void checkBoxSmooth_CheckedChanged(object sender, EventArgs e)
        {
            ToggleScalingMode();
        }        
        
        private void Form1_Resize(object sender, EventArgs e)
        {
            if (isResizingPictureBox)
                return;
                
            ResizePictureBoxWithAspectRatio();
            pictureBox1.Invalidate();
        }            

        private void ResizePictureBoxWithAspectRatio()
        {
            if (isResizingPictureBox)
                return;
                
            isResizingPictureBox = true;
            
            try
            {
                // Get the current location and calculate available space
                int currentTop = pictureBox1.Location.Y; // Should be 179
                int leftMargin = 14;
                
                // Calculate available space - use more generous bottom margin
                int availableWidth = this.ClientSize.Width - (leftMargin * 2);
                int bottomMargin = 80; // Space for controls below (play button at Y=350, etc.)
                int availableHeight = this.ClientSize.Height - currentTop - bottomMargin;
                
                // Debug output to help troubleshoot
                Console.WriteLine($"Form Size: {this.ClientSize.Width}x{this.ClientSize.Height}, Available: {availableWidth}x{availableHeight}");
                
                // Ensure we have at least minimum space
                availableWidth = Math.Max(availableWidth, 160);
                availableHeight = Math.Max(availableHeight, 144);

                // ...existing code...
                // Calculate the size that maintains aspect ratio
                int newWidth, newHeight;
                
                double availableAspectRatio = (double)availableWidth / availableHeight;
                
                if (availableAspectRatio > originalAspectRatio)
                {
                    // Available space is wider than needed, limit by height
                    newHeight = availableHeight;
                    newWidth = (int)(newHeight * originalAspectRatio);
                }
                else
                {
                    // Available space is taller than needed, limit by width
                    newWidth = availableWidth;
                    newHeight = (int)(newWidth / originalAspectRatio);
                }
                
                // Ensure we maintain minimum size
                newWidth = Math.Max(newWidth, 160);
                newHeight = Math.Max(newHeight, 144);
                
                // If we're at minimum width, recalculate height to maintain aspect ratio
                if (newWidth == 160 && newHeight != (int)(160 / originalAspectRatio))
                {
                    newHeight = Math.Max((int)(160 / originalAspectRatio), 144);
                }
                // If we're at minimum height, recalculate width to maintain aspect ratio
                else if (newHeight == 144 && newWidth != (int)(144 * originalAspectRatio))
                {
                    newWidth = Math.Max((int)(144 * originalAspectRatio), 160);
                }
                
                // Apply the new size
                pictureBox1.Size = new Size(newWidth, newHeight);
                
                // Center the PictureBox horizontally if there's extra space
                int centerX = (this.ClientSize.Width - newWidth) / 2;
                pictureBox1.Location = new Point(Math.Max(leftMargin, centerX), currentTop);
            }
            finally
            {
                isResizingPictureBox = false;
            }
        }

        private void copyScaledToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CopyImageScaled();
        }

        private void saveGIFToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveAsGIF();
        }        

        private void saveVideoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveAsVideo();
        }
        
        private void SaveAsGIF()
        {
            if (bitmaps.Count == 0)
            {
                MessageBox.Show("No frames to save. Please load a CSV file first.", "No Frames", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            saveFileDialog1.Filter = "GIF Files|*.gif";
            saveFileDialog1.FileName = "gameboy_capture.gif";
            saveFileDialog1.Title = "Save animated GIF as (pixel-perfect):";            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    CreateAnimatedGIF(saveFileDialog1.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error creating GIF: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }        
        private void CreateAnimatedGIF(string filename)
        {
            // Get frame delay from UI
            int frameDelayMs = (int)numericUpDownFrameDelay.Value;
            
            // Calculate scaled dimensions from current PictureBox display
            int scaledWidth, scaledHeight;
            CalculateScaledDimensions(out scaledWidth, out scaledHeight);
            
            // Create GIF using the reusable encoder class
            using (var gifEncoder = new GameBoyGifEncoder())
            {
                // Enable debug output if needed
                gifEncoder.EnableDebugOutput = true;
                gifEncoder.SaveDebugBitmaps = false;
                
                BuildFramesWithTiming(bitmaps, frameStartTimestamps, frameDelayMs, out var framesToEncode, out var delaysMs);

                // Create the animated GIF with per-frame delays
                var result = gifEncoder.CreateAnimatedGif(framesToEncode, delaysMs, filename, scaledWidth, scaledHeight);
                
                if (!result.Success)
                {
                    throw new Exception(result.ErrorMessage, result.Exception);
                }
                
                // Update the success message to use the result data
                MessageBox.Show($"GIF saved successfully!\n{result.DimensionsDescription}\nFrames encoded: {framesToEncode.Count}\nFile size: {result.FileSizeDescription}\nFile: {result.FilePath}", 
                    "GIF Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BuildFramesWithTiming(IList<Bitmap> sourceFrames, IList<long> startTimestamps, int fallbackDelayMs, out List<Bitmap> framesOut, out List<int> delaysMsOut)
        {
            framesOut = new List<Bitmap>();
            delaysMsOut = new List<int>();

            if (sourceFrames.Count == 0)
                return;

            // If we don't have matching timestamps, fall back to uniform delay
            if (startTimestamps == null || startTimestamps.Count != sourceFrames.Count)
            {
                framesOut.AddRange(sourceFrames);
                delaysMsOut.AddRange(Enumerable.Repeat(fallbackDelayMs, sourceFrames.Count));
                return;
            }

            // Derive per-frame durations from timestamps
            var durationsMs = new List<double>(sourceFrames.Count);
            for (int i = 0; i < startTimestamps.Count; i++)
            {
                double deltaMs;
                if (i + 1 < startTimestamps.Count)
                {
                    deltaMs = TimestampDeltaToMs(startTimestamps[i], startTimestamps[i + 1]);
                }
                else
                {
                    deltaMs = durationsMs.Count > 0 ? durationsMs[durationsMs.Count - 1] : fallbackDelayMs;
                }

                if (deltaMs <= 0)
                    deltaMs = fallbackDelayMs;

                durationsMs.Add(deltaMs);
            }

            // Target GIF viewers often clamp to ~100ms; build a reduced set sampled about every 100ms
            const double targetStepMs = 100.0; // 10 centiseconds
            double accumulator = 0;
            framesOut.Add(sourceFrames[0]);
            accumulator = 0;
            for (int i = 1; i < sourceFrames.Count; i++)
            {
                accumulator += durationsMs[i - 1];
                if (accumulator >= targetStepMs)
                {
                    framesOut.Add(sourceFrames[i]);
                    delaysMsOut.Add((int)Math.Round(Math.Max(targetStepMs, 10.0))); // store 100ms for these frames
                    accumulator = 0;
                }
            }

            // Ensure we have delay entries matching frames; use fallback for first if empty
            if (delaysMsOut.Count == 0)
            {
                delaysMsOut.Add(fallbackDelayMs);
            }
            else if (delaysMsOut.Count < framesOut.Count)
            {
                // Pad last delay
                while (delaysMsOut.Count < framesOut.Count)
                {
                    delaysMsOut.Add((int)Math.Round(Math.Max(targetStepMs, 10.0)));
                }
            }
        }

        private double TimestampDeltaToMs(long t1, long t2)
        {
            long delta = t2 - t1;
            if (delta <= 0) return 0;

            // Heuristic: assume microseconds if delta is large, milliseconds if modest
            if (delta > 1_000_000_000L)
                return delta / 1_000_000.0; // assume nanoseconds
            if (delta > 100_000L)
                return delta / 1000.0; // assume microseconds
            return delta; // assume already milliseconds
        }

        private void SaveAsVideo()
        {
            if (bitmaps.Count == 0)
            {
                MessageBox.Show("No frames to save. Please load a CSV file first.", "No Frames", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            saveFileDialog1.Filter = "MP4 Video|*.mp4|WebM Video|*.webm";
            saveFileDialog1.FileName = "gameboy_capture.mp4";
            saveFileDialog1.Title = "Save animated video as:";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    CreateVideoWithFfmpeg(saveFileDialog1.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error creating video: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void CreateVideoWithFfmpeg(string filename)
        {
            int fallbackDelayMs = (int)numericUpDownFrameDelay.Value;

            // Calculate scaled dimensions from current PictureBox display
            int scaledWidth, scaledHeight;
            CalculateScaledDimensions(out scaledWidth, out scaledHeight);

            var framesToEncode = (IList<Bitmap>)bitmaps;
            var frameDurationsMs = BuildFrameDurationsMs(frameStartTimestamps, fallbackDelayMs, framesToEncode.Count);

            if (framesToEncode.Count == 0)
            {
                throw new InvalidOperationException("No frames to encode after duplicate filtering.");
            }

            // Write frames to a temporary folder as PNGs
            string tempDir = Path.Combine(Path.GetTempPath(), "gb_video_encode_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);

            try
            {
                for (int i = 0; i < framesToEncode.Count; i++)
                {
                    string framePath = Path.Combine(tempDir, $"frame_{i:0000}.png");

                    using (var bmp = new Bitmap(scaledWidth, scaledHeight, System.Drawing.Imaging.PixelFormat.Format32bppArgb))
                    {
                        using (var g = Graphics.FromImage(bmp))
                        {
                            g.InterpolationMode = InterpolationMode.NearestNeighbor;
                            g.PixelOffsetMode = PixelOffsetMode.Half;
                            g.CompositingQuality = CompositingQuality.HighSpeed;
                            g.DrawImage(framesToEncode[i], 0, 0, scaledWidth, scaledHeight);
                        }

                        bmp.Save(framePath, System.Drawing.Imaging.ImageFormat.Png);
                    }
                }

                // Build concat file with per-frame durations
                string listFile = Path.Combine(tempDir, "frames.txt");
                using (var sw = new StreamWriter(listFile))
                {
                    for (int i = 0; i < framesToEncode.Count; i++)
                    {
                        sw.WriteLine($"file 'frame_{i:0000}.png'");
                        // ffmpeg concat demuxer expects seconds
                        double durationSec = Math.Max(0.01, frameDurationsMs[Math.Min(i, frameDurationsMs.Count - 1)] / 1000.0);
                        sw.WriteLine($"duration {durationSec.ToString(System.Globalization.CultureInfo.InvariantCulture)}");
                    }
                }

                // Build ffmpeg arguments (variable frame durations via concat demuxer)
                string ext = Path.GetExtension(filename).ToLowerInvariant();
                string codecArgs = ext == ".webm"
                    ? "-c:v libvpx-vp9 -pix_fmt yuv420p -auto-alt-ref 0"
                    : "-c:v libx264 -pix_fmt yuv420p -movflags +faststart";

                string args = $"-y -f concat -safe 0 -i \"{listFile}\" -vsync vfr {codecArgs} \"{filename}\"";

                var psi = new ProcessStartInfo
                {
                    FileName = "ffmpeg",
                    Arguments = args,
                    UseShellExecute = false,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                using (var proc = Process.Start(psi))
                {
                    string stderr = proc.StandardError.ReadToEnd();
                    proc.WaitForExit();
                    if (proc.ExitCode != 0)
                    {
                        throw new InvalidOperationException($"ffmpeg failed with exit code {proc.ExitCode}: {stderr}");
                    }
                }

                MessageBox.Show($"Video saved successfully!\nFrames encoded: {framesToEncode.Count}\nFile: {filename}", "Video Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (System.ComponentModel.Win32Exception)
            {
                throw new InvalidOperationException("ffmpeg not found on PATH. Please install ffmpeg and ensure it is accessible.");
            }
            finally
            {
                try { Directory.Delete(tempDir, true); } catch { /* ignore cleanup errors */ }
            }
        }

        private List<int> BuildFrameDurationsMs(IList<long> starts, int fallbackMs, int count)
        {
            var result = new List<int>(count);

            if (starts == null || starts.Count != count || count == 0)
            {
                for (int i = 0; i < count; i++) result.Add(fallbackMs);
                return result;
            }

            for (int i = 0; i < count; i++)
            {
                double deltaMs;
                if (i + 1 < starts.Count)
                    deltaMs = TimestampDeltaToMs(starts[i], starts[i + 1]);
                else
                    deltaMs = fallbackMs;

                if (deltaMs <= 0) deltaMs = fallbackMs;
                result.Add((int)Math.Round(deltaMs));
                Debug.WriteLine($"Frame {i}: start={starts[i]}, duration={deltaMs}ms");
            }

            return result;
        }

        // duplicate-frame helpers removed per latest behavior
        
        private void CalculateScaledDimensions(out int scaledWidth, out int scaledHeight)
        {
            if (pictureBox1.Image != null)
            {
                // Calculate the same scaling that's used in PictureBox1_Paint
                float scaleX = (float)pictureBox1.Width / pictureBox1.Image.Width;
                float scaleY = (float)pictureBox1.Height / pictureBox1.Image.Height;
                float scale = Math.Min(scaleX, scaleY);
                
                scaledWidth = (int)(pictureBox1.Image.Width * scale);
                scaledHeight = (int)(pictureBox1.Image.Height * scale);
                
                // Ensure we maintain pixel-perfect scaling by rounding to nearest integer multiples
                int scaleMultiplier = Math.Max(1, (int)Math.Round(scale));
                scaledWidth = pictureBox1.Image.Width * scaleMultiplier;
                scaledHeight = pictureBox1.Image.Height * scaleMultiplier;
            }
            else
            {
                // Fallback to original Game Boy resolution
                scaledWidth = 160;
                scaledHeight = 144;
            }
        }        
  

        private void saveAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveAllImages();
        }

        private void timer1ms_Tick(object sender, EventArgs e)
        {
            button_play.Text = isPlaying ? "&Pause" : "&Play";

            if (!isPlaying)
                return;

            if (bitmaps.Count == 0)
                return;

            // high-res elapsed using stopwatch
            long nowTicks = Stopwatch.GetTimestamp();
            if (playbackLastTick == 0)
            {
                playbackLastTick = nowTicks;
                return;
            }

            double elapsedMs = (nowTicks - playbackLastTick) * 1000.0 / Stopwatch.Frequency;
            playbackLastTick = nowTicks;
            playbackAccumulatorMs += elapsedMs;

            // If we're on the last frame, enforce the configured last-frame hold using wall-clock time
            if (bitmap_index == bitmaps.Count - 1)
            {
                var nowWall = DateTime.Now;
                if (lastFrameHoldUntil == DateTime.MinValue)
                {
                    lastFrameHoldUntil = nowWall + TimeSpan.FromMilliseconds((double)numericUpDownLastFrameDelay.Value);
                    playbackAccumulatorMs = 0; // don't let accumulator build during the hold
                    return;
                }

                if (nowWall < lastFrameHoldUntil)
                    return;

                // Hold satisfied; reset for next loop
                lastFrameHoldUntil = DateTime.MinValue;
                playbackAccumulatorMs = 0;
                playbackLastTick = nowTicks;

                // Advance immediately to wrap back to the first frame
                change_bitmap(1);

                // After wrapping, let the next tick handle pacing from a clean slate
                return;
            }

            int desiredInterval = (int)numericUpDownFrameDelay.Value;
            if (desiredInterval <= 0) desiredInterval = 1;

            // Advance as many frames as the accumulated time allows (prevents 15ms timer quantization from stretching playback)
            while (playbackAccumulatorMs >= desiredInterval)
            {
                playbackAccumulatorMs -= desiredInterval;
                change_bitmap(1);

                // If we just arrived at the last frame, let the hold logic run on the next tick
                if (bitmap_index == bitmaps.Count - 1)
                    break;
            }
        }
    }
}
