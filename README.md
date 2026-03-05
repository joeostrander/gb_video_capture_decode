# Game Boy Video Capture Decoder

Process and visualize Game Boy video capture data from a logic analyzer CSV output.

![screenshot](screenshot.png?raw=true)  

## 🎮 Features

### Core Functionality
- **CSV Processing**: Fast processing of large CSV files (millions of lines) containing Game Boy screen capture data
- **Real-time Playback**: Navigate through frames with play/pause controls and adjustable playback speed
- **Visual Display**: Accurate Game Boy screen rendering with authentic color palette
- **Progress Tracking**: Real-time progress indicators for file loading and processing

### Display Controls
- **Pixel-Perfect Scaling**: Toggle between pixel-perfect (nearest neighbor) and smooth scaling modes
- **Aspect Ratio Maintenance**: Automatic aspect ratio preservation during window resizing
- **Context Menus**: Right-click menus for quick access to display options

### Export Features
- **Scaled Animated GIF Export**: Pixel-perfect animated GIFs using per-frame timing derived from capture timestamps (with downsampled delays to match GIF viewer limits)
- **Video Export (MP4/WebM)**: Timestamp-accurate MP4/WebM via ffmpeg concat demuxer and per-frame durations; preserves current display scaling
- **Customizable Timing**: Adjustable frame delay fallback plus explicit last-frame hold control
- **Game Boy Color Palette**: Authentic 4-color palette preservation
- **Infinite Loop Animation**: Standard GIF looping for continuous playback

## 🚀 Performance Optimizations

### CSV Processing (20-100x Speed Improvement)
- **Custom Parser**: Optimized CSV parsing replacing .NET's TextFieldParser
- **Buffered I/O**: 65KB buffer for efficient file reading
- **Memory Optimization**: Direct byte array manipulation using LockBits
- **Color Lookup Tables**: Pre-computed color mappings for instant pixel conversion
- **Async Processing**: Non-blocking UI with progress reporting

### Display Rendering
- **Hardware Acceleration**: Optimized bitmap rendering with proper interpolation modes
- **Memory Management**: Efficient bitmap disposal and garbage collection
- **Event Optimization**: Minimized Paint event overhead with smart invalidation

## 📋 System Requirements

- **OS**: Windows 7 or later
- **Framework**: .NET Framework 4.5 or later
- **Memory**: 2GB RAM recommended for large files
- **Storage**: Sufficient space for CSV files and GIF exports
- **Video Export**: `ffmpeg` must be installed and available on your PATH (https://ffmpeg.org/download.html)

## 🎯 Usage Instructions

### Loading CSV Data
1. **Browse**: Click the Browse button to select the CSV file
2. **Load**: Click the Load button to begin processsing
3. **Wait for Processing**: Progress bar shows loading status
4. **Automatic Display**: First frame appears when loading completes

### Playback Controls
- **Play/Pause**: Click the play button or use spacebar
- **Frame Navigation**: Use arrow keys or click frame position
- **Speed Control**: Adjust frame delay with the numeric control
- **Manual Stepping**: Navigate frame-by-frame when paused

### Display Options
- **Window Resize**: Drag window borders (aspect ratio maintained automatically)
- **Context Menu**: Right-click for additional display options

### GIF Export
1. **Load Frames**: Ensure CSV data is loaded
2. **Set Timing**: Adjust frame delay (used as fallback if timestamps are missing)
3. **Export**: File → Save GIF
4. **Choose Location**: Select save path and filename
5. **Confirmation**: Success message shows frame count, size, and destination

### Video Export (MP4/WebM)
1. **Load Frames**: Ensure CSV data is loaded
2. **Set Timing**: Timestamp-derived per-frame durations are used automatically; the frame delay control is only a fallback
3. **Export**: File → Save Video
4. **Pick Format**: Choose `.mp4` (H.264) or `.webm` (VP9)
5. **Confirm**: Success dialog shows frames encoded and output path

## 🎨 Game Boy Color Palette

The application uses an authentic Game Boy 4-color palette:

| Color | RGB Value | Hex | Usage |
|-------|-----------|-----|-------|
| White | 255,255,255 | #FFFFFF | Lightest pixels |
| Light Gray | 192,192,192 | #C0C0C0 | Light shade |
| Dark Gray | 96,96,96 | #606060 | Dark shade |
| Black | 0,0,0 | #000000 | Darkest pixels |

## 🔧 Configuration Options

### Frame Delay Control
- **Range**: 1ms to 10,000ms
- **Default**: 100ms (10 FPS)
- **Precision**: 10ms increments
- **Real-time**: Changes apply immediately during playback

### Display Settings
- **Scaling Mode**: Pixel-perfect or smooth interpolation
- **Aspect Ratio**: Locked to 160:144 (Game Boy native)
- **Resize Behavior**: Intelligent collision avoidance with UI elements

## 📊 Performance Notes

- **CSV Processing**: 20–100x faster than the original implementation via custom parsing and buffered I/O
- **Memory**: Direct bitmap manipulation and periodic GC keep footprint stable on large captures
- **Playback Timing**: High-resolution stopwatch pacing to avoid Windows timer quantization; last-frame hold uses wall-clock timing

## 🐛 Troubleshooting

### Common Issues
- **Large File Loading**: Ensure sufficient RAM (2GB+ recommended)
- **Display Issues**: Try toggling scaling mode (Ctrl+P)
- **GIF Export Errors**: Verify write permissions to target directory
- **Performance Issues**: Close other applications during large file processing

### Error Messages
- **"No frames to save"**: Load CSV data before exporting GIF
- **"File access error"**: Check file permissions and disk space
- **"Memory insufficient"**: Try processing smaller files or add more RAM

## 🔮 Future Enhancements

- **Batch/Range Export**: Select frame ranges and batch multiple CSVs
- **UI Enhancements**: Thumbnails and timeline scrubbing
- **Additional Formats**: WebP/PNG sequences; optional audio mux for video
- **Further Compression**: Tunable GIF/LZW settings

## 📝 Version History

### Current Version: 2.0
- ✅ Complete performance optimization overhaul
- ✅ Pixel-perfect scaling implementation  
- ✅ Aspect ratio maintenance system
- ✅ Animated GIF export functionality
- ✅ Comprehensive documentation

### Previous Versions
- **v1.0**: Basic CSV loading and display
- **v1.1**: Added playback controls
- **v1.5**: Initial performance improvements

---

**Built with**: C# Windows Forms, .NET Framework  
**Performance**: Optimized for large-scale Game Boy video capture processing  
**Export**: Professional-quality animated GIF creation  
**Display**: Pixel-perfect Game Boy screen reproduction
