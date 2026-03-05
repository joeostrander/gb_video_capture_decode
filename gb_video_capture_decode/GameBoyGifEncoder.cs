using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;

namespace gb_video_capture_decode
{
    /// <summary>
    /// A specialized GIF encoder optimized for Game Boy video capture data.
    /// Creates pixel-perfect animated GIFs with authentic Game Boy color palette.
    /// </summary>
    public class GameBoyGifEncoder : IDisposable
    {
        #region Private Fields
        
        private int bitBuffer = 0;
        private int bitCount = 0;
        private bool disposed = false;
        
        // Game Boy color palette
        private static readonly Color[] GameBoyPalette = new Color[]
        {
            Color.White,     // Index 0 - Lightest
            Color.LightGray, // Index 1 - Light Gray (RGB: 192,192,192)
            Color.DarkGray,  // Index 2 - Dark Gray (RGB: 96,96,96)
            Color.Black      // Index 3 - Darkest
        };
        
        #endregion
        
        #region Public Properties
        
        /// <summary>
        /// Gets or sets whether to enable debug output to console.
        /// </summary>
        public bool EnableDebugOutput { get; set; } = false;
        
        /// <summary>
        /// Gets or sets whether to save debug bitmap files.
        /// </summary>
        public bool SaveDebugBitmaps { get; set; } = false;
        
        #endregion
        
        #region Public Methods
        
        /// <summary>
        /// Creates an animated GIF from a collection of bitmaps with specified dimensions and a uniform frame delay.
        /// </summary>
        public GifCreationResult CreateAnimatedGif(IList<Bitmap> bitmaps, string outputPath,
            int frameDelayMs = 10, int outputWidth = 0, int outputHeight = 0)
        {
            return CreateAnimatedGif(bitmaps, null, outputPath, outputWidth, outputHeight, frameDelayMs);
        }

        /// <summary>
        /// Creates an animated GIF with per-frame delays (in milliseconds).
        /// </summary>
        public GifCreationResult CreateAnimatedGif(IList<Bitmap> bitmaps, IList<int> frameDelaysMs, string outputPath,
            int outputWidth = 0, int outputHeight = 0, int fallbackFrameDelayMs = 10)
        {
            if (bitmaps == null || bitmaps.Count == 0)
                throw new ArgumentException("Bitmap collection cannot be null or empty", nameof(bitmaps));

            if (string.IsNullOrWhiteSpace(outputPath))
                throw new ArgumentException("Output path cannot be null or empty", nameof(outputPath));

            try
            {
                if (outputWidth == 0) outputWidth = bitmaps[0].Width;
                if (outputHeight == 0) outputHeight = bitmaps[0].Height;

                if (EnableDebugOutput)
                {
                    Console.WriteLine($"Creating GIF: {bitmaps.Count} frames, {outputWidth}x{outputHeight}");
                }

                if (SaveDebugBitmaps && bitmaps.Count > 0)
                {
                    string debugPath = Path.ChangeExtension(outputPath, ".debug.bmp");
                    bitmaps[0].Save(debugPath, System.Drawing.Imaging.ImageFormat.Bmp);
                }

                using (var fs = new FileStream(outputPath, FileMode.Create))
                using (var bw = new BinaryWriter(fs))
                {
                    WriteGifHeader(bw);
                    WriteLogicalScreenDescriptor(bw, outputWidth, outputHeight);
                    WriteGlobalColorTable(bw);
                    WriteApplicationExtension(bw); // infinite loop

                    for (int i = 0; i < bitmaps.Count; i++)
                    {
                        int delayMs = fallbackFrameDelayMs;
                        if (frameDelaysMs != null && i < frameDelaysMs.Count)
                        {
                            delayMs = frameDelaysMs[i];
                        }
                        int delayCs = Math.Max(delayMs / 10, 1);

                        WriteGraphicControlExtension(bw, delayCs);
                        WriteScaledImageDescriptor(bw, bitmaps[i], outputWidth, outputHeight);

                        if (EnableDebugOutput && i % 10 == 0)
                        {
                            Console.WriteLine($"Processed frame {i + 1}/{bitmaps.Count} (delay {delayMs}ms -> {delayCs}cs)");
                        }
                    }

                    bw.Write((byte)0x3B); // GIF trailer
                }

                var fileInfo = new FileInfo(outputPath);
                return new GifCreationResult
                {
                    Success = true,
                    FilePath = outputPath,
                    FrameCount = bitmaps.Count,
                    Width = outputWidth,
                    Height = outputHeight,
                    FrameDelayMs = fallbackFrameDelayMs,
                    FileSizeBytes = fileInfo.Length
                };
            }
            catch (Exception ex)
            {
                return new GifCreationResult
                {
                    Success = false,
                    ErrorMessage = ex.Message,
                    Exception = ex
                };
            }
        }
        
        /// <summary>
        /// Creates an animated GIF with automatic scaling based on a scale multiplier.
        /// </summary>
        /// <param name="bitmaps">Source bitmaps to encode</param>
        /// <param name="outputPath">Output file path for the GIF</param>
        /// <param name="scaleMultiplier">Integer scale multiplier (2x, 3x, 4x, etc.)</param>
        /// <param name="frameDelayMs">Frame delay in milliseconds</param>
        /// <returns>GIF creation result</returns>
        public GifCreationResult CreateScaledAnimatedGif(IList<Bitmap> bitmaps, string outputPath, 
            int scaleMultiplier, int frameDelayMs = 100)
        {
            if (bitmaps == null || bitmaps.Count == 0)
                throw new ArgumentException("Bitmap collection cannot be null or empty", nameof(bitmaps));
            
            if (scaleMultiplier < 1)
                throw new ArgumentException("Scale multiplier must be at least 1", nameof(scaleMultiplier));
            
            int scaledWidth = bitmaps[0].Width * scaleMultiplier;
            int scaledHeight = bitmaps[0].Height * scaleMultiplier;
            
            return CreateAnimatedGif(bitmaps, outputPath, frameDelayMs, scaledWidth, scaledHeight);
        }
        
        #endregion
        
        #region Private GIF Encoding Methods
        
        private void WriteGifHeader(BinaryWriter bw)
        {
            bw.Write(System.Text.Encoding.ASCII.GetBytes("GIF89a"));
        }
        
        private void WriteLogicalScreenDescriptor(BinaryWriter bw, int width, int height)
        {
            bw.Write((ushort)width);   // Canvas width
            bw.Write((ushort)height);  // Canvas height
            bw.Write((byte)0xF7);      // Global color table flag, color resolution, sort flag, global color table size
            bw.Write((byte)0x00);      // Background color index (white)
            bw.Write((byte)0x00);      // Pixel aspect ratio
        }
        
        private void WriteGlobalColorTable(BinaryWriter bw)
        {
            // Write Game Boy 4-color palette
            foreach (var color in GameBoyPalette)
            {
                bw.Write(color.R);
                bw.Write(color.G);
                bw.Write(color.B);
            }
            
            // Fill remaining palette entries (256 colors total, we need 252 more)
            for (int i = 4; i < 256; i++)
            {
                bw.Write((byte)0); // Black for unused entries
                bw.Write((byte)0);
                bw.Write((byte)0);
            }
        }
        
        private void WriteApplicationExtension(BinaryWriter bw)
        {
            // NETSCAPE2.0 application extension for infinite loop
            bw.Write((byte)0x21); // Extension introducer
            bw.Write((byte)0xFF); // Application extension label
            bw.Write((byte)0x0B); // Block size
            bw.Write(System.Text.Encoding.ASCII.GetBytes("NETSCAPE2.0"));
            bw.Write((byte)0x03); // Sub-block size
            bw.Write((byte)0x01); // Loop indicator
            bw.Write((ushort)0);  // Loop count (0 = infinite)
            bw.Write((byte)0x00); // Block terminator
        }
        
        private void WriteGraphicControlExtension(BinaryWriter bw, int frameDelay)
        {
            bw.Write((byte)0x21); // Extension introducer
            bw.Write((byte)0xF9); // Graphic control label
            bw.Write((byte)0x04); // Block size
            bw.Write((byte)0x00); // Disposal method, user input flag, transparency flag
            bw.Write((ushort)frameDelay); // Frame delay in centiseconds
            bw.Write((byte)0x00); // Transparency index
            bw.Write((byte)0x00); // Block terminator
        }
        
        private void WriteScaledImageDescriptor(BinaryWriter bw, Bitmap originalBitmap, int targetWidth, int targetHeight)
        {
            Bitmap scaledBitmap = null;
            try
            {
                // Create scaled bitmap if dimensions differ
                if (originalBitmap.Width != targetWidth || originalBitmap.Height != targetHeight)
                {
                    scaledBitmap = new Bitmap(targetWidth, targetHeight, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                    
                    using (Graphics g = Graphics.FromImage(scaledBitmap))
                    {
                        // Use pixel-perfect scaling
                        g.InterpolationMode = InterpolationMode.NearestNeighbor;
                        g.PixelOffsetMode = PixelOffsetMode.Half;
                        g.CompositingQuality = CompositingQuality.HighSpeed;
                        
                        g.DrawImage(originalBitmap, 0, 0, targetWidth, targetHeight);
                    }
                }
                else
                {
                    scaledBitmap = new Bitmap(originalBitmap); // Create copy
                }
                
                // Write image descriptor
                bw.Write((byte)0x2C); // Image separator
                bw.Write((ushort)0);  // Left position
                bw.Write((ushort)0);  // Top position
                bw.Write((ushort)targetWidth);  // Image width
                bw.Write((ushort)targetHeight); // Image height
                bw.Write((byte)0x00); // Local color table flag, interlace flag, sort flag, local color table size
                
                // Convert bitmap to indexed color data and write LZW compressed data
                var indexedData = ConvertBitmapToIndexedData(scaledBitmap);
                WriteLZWData(bw, indexedData);
            }
            finally
            {
                scaledBitmap?.Dispose();
            }
        }
        
        private byte[] ConvertBitmapToIndexedData(Bitmap bitmap)
        {
            var data = new byte[bitmap.Width * bitmap.Height];
            
            var bitmapData = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height),
                System.Drawing.Imaging.ImageLockMode.ReadOnly,
                System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            
            try
            {
                // Copy pixel data to managed array
                int bytes = Math.Abs(bitmapData.Stride) * bitmap.Height;
                byte[] pixelBytes = new byte[bytes];
                Marshal.Copy(bitmapData.Scan0, pixelBytes, 0, bytes);
                
                int index = 0;
                int[] colorCounts = new int[4];
                
                for (int y = 0; y < bitmap.Height; y++)
                {
                    for (int x = 0; x < bitmap.Width; x++)
                    {
                        // ARGB format: [0]=Blue, [1]=Green, [2]=Red, [3]=Alpha
                        int pixelOffset = y * bitmapData.Stride + x * 4;
                        byte blue = pixelBytes[pixelOffset];
                        byte green = pixelBytes[pixelOffset + 1];
                        byte red = pixelBytes[pixelOffset + 2];
                        
                        // Debug output for first few pixels
                        if (EnableDebugOutput && index < 10)
                        {
                            Console.WriteLine($"Pixel {index}: R={red}, G={green}, B={blue}");
                        }
                        
                        // Convert to Game Boy color index
                        byte colorIndex = GetGameBoyColorIndex(red, green, blue);
                        
                        data[index] = colorIndex;
                        colorCounts[colorIndex]++;
                        index++;
                    }
                }
                
                // Debug output
                if (EnableDebugOutput)
                {
                    Console.WriteLine($"Color distribution: White={colorCounts[0]}, LightGray={colorCounts[1]}, DarkGray={colorCounts[2]}, Black={colorCounts[3]}");
                }
            }
            finally
            {
                bitmap.UnlockBits(bitmapData);
            }
            
            return data;
        }
        
        private static byte GetGameBoyColorIndex(byte red, byte green, byte blue)
        {
            // Exact color matching first
            if (red == 255 && green == 255 && blue == 255)
                return 0; // White
            if (red == 192 && green == 192 && blue == 192)
                return 1; // Light Gray
            if (red == 96 && green == 96 && blue == 96)
                return 2; // Dark Gray
            if (red == 0 && green == 0 && blue == 0)
                return 3; // Black
            
            // Fallback: find closest color based on brightness
            int brightness = (red + green + blue) / 3;
            if (brightness > 192)
                return 0; // White
            if (brightness > 96)
                return 1; // Light Gray
            if (brightness > 32)
                return 2; // Dark Gray
            
            return 3; // Black
        }
        
        private void WriteLZWData(BinaryWriter bw, byte[] data)
        {
            // Reset bit buffer for this frame
            bitBuffer = 0;
            bitCount = 0;
            
            byte lzwMinimumCodeSize = 2; // 2 bits for 4 colors (0-3)
            bw.Write(lzwMinimumCodeSize);
            
            var output = new List<byte>();
            
            int clearCode = (1 << lzwMinimumCodeSize);        // 4
            int endOfInformation = clearCode + 1;             // 5
            int nextCode = clearCode + 2;                     // 6
            int codeSize = lzwMinimumCodeSize + 1;            // 3 bits initially
            
            // Initialize with clear code
            WriteBits(output, clearCode, codeSize);
            
            // Process the data
            for (int i = 0; i < data.Length; i++)
            {
                WriteBits(output, data[i], codeSize);
                
                // Increase code size when needed (simplified)
                if (nextCode >= (1 << codeSize) && codeSize < 12)
                {
                    codeSize++;
                }
                nextCode++;
                
                // Reset periodically to prevent code table overflow
                if (nextCode >= 4095)
                {
                    WriteBits(output, clearCode, codeSize);
                    nextCode = clearCode + 2;
                    codeSize = lzwMinimumCodeSize + 1;
                }
            }
            
            // End with EOI code
            WriteBits(output, endOfInformation, codeSize);
            
            // Pad to byte boundary
            if (bitBuffer != 0)
            {
                output.Add((byte)bitBuffer);
            }
            
            // Write output in blocks
            int offset = 0;
            while (offset < output.Count)
            {
                int blockSize = Math.Min(255, output.Count - offset);
                bw.Write((byte)blockSize);
                
                for (int i = 0; i < blockSize; i++)
                {
                    bw.Write(output[offset + i]);
                }
                
                offset += blockSize;
            }
            
            bw.Write((byte)0x00); // Block terminator
        }
        
        private void WriteBits(List<byte> output, int code, int codeSize)
        {
            bitBuffer |= (code << bitCount);
            bitCount += codeSize;
            
            while (bitCount >= 8)
            {
                output.Add((byte)(bitBuffer & 0xFF));
                bitBuffer >>= 8;
                bitCount -= 8;
            }
        }
        
        #endregion
        
        #region IDisposable Implementation
        
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        
        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                disposed = true;
            }
        }
        
        #endregion
    }
    
    /// <summary>
    /// Result of GIF creation operation with metadata and status information.
    /// </summary>
    public class GifCreationResult
    {
        /// <summary>
        /// Gets or sets whether the GIF creation was successful.
        /// </summary>
        public bool Success { get; set; }
        
        /// <summary>
        /// Gets or sets the output file path.
        /// </summary>
        public string FilePath { get; set; }
        
        /// <summary>
        /// Gets or sets the number of frames in the GIF.
        /// </summary>
        public int FrameCount { get; set; }
        
        /// <summary>
        /// Gets or sets the GIF width in pixels.
        /// </summary>
        public int Width { get; set; }
        
        /// <summary>
        /// Gets or sets the GIF height in pixels.
        /// </summary>
        public int Height { get; set; }
        
        /// <summary>
        /// Gets or sets the frame delay in milliseconds.
        /// </summary>
        public int FrameDelayMs { get; set; }
        
        /// <summary>
        /// Gets or sets the file size in bytes.
        /// </summary>
        public long FileSizeBytes { get; set; }
        
        /// <summary>
        /// Gets or sets the error message if Success is false.
        /// </summary>
        public string ErrorMessage { get; set; }
        
        /// <summary>
        /// Gets or sets the exception that occurred if Success is false.
        /// </summary>
        public Exception Exception { get; set; }
        
        /// <summary>
        /// Gets a formatted string describing the GIF dimensions and frame count.
        /// </summary>
        public string DimensionsDescription => $"{Width}x{Height} ({FrameCount} frames)";
        
        /// <summary>
        /// Gets a formatted string describing the file size.
        /// </summary>
        public string FileSizeDescription
        {
            get
            {
                if (FileSizeBytes < 1024)
                    return $"{FileSizeBytes} bytes";
                if (FileSizeBytes < 1024 * 1024)
                    return $"{FileSizeBytes / 1024.0:F1} KB";
                return $"{FileSizeBytes / (1024.0 * 1024.0):F1} MB";
            }
        }
    }
}
