# Game Boy Camera CSV Annotator

## Overview

This Python script (`annotate_csv.py`) processes logic analyzer CSV files from Game Boy Camera captures and adds human-readable annotations showing:
- **Scanline start markers**: When HSYNC rises (0→1)
- **Pixel data**: Color values for each captured pixel with timing information

## Usage

```bash
python annotate_csv.py <input_csv_file>
```

**Example:**
```bash
python annotate_csv.py sample_data.csv
```

The script will create a new file with `_annotated` appended to the original filename:
- Input: `sample_data.csv`
- Output: `sample_data_annotated.csv`

## CSV Format

The script expects a CSV file with the following columns (in order):
1. Time (timestamp)
2. VSYNC
3. HSYNC  
4. CLOCK (CLK)
5. DATA_1 (D1)
6. DATA_0 (D0)

Example header:
```
Time [s],VSYNC,HSYNC,CLOCK,DATA_1,DATA_0
```

## Timing Protocol

The script implements the Game Boy Camera serial data timing protocol:

### Scanline Start Detection
- **HSYNC rising edge (0→1)**: Marks the beginning of a scanline
- Annotated as: `START OF LINE <number>`

### Pixel Capture Timing

1. **HSYNC falling edge (1→0)**: Signals that the first pixel data is coming on the next line

2. **First Pixel (Pixel 0)**:
   - Captured from the line immediately after HSYNC falls
   - No clock edge required
   - D1 and D0 values directly represent the pixel

3. **Remaining Pixels (Pixels 1-159)**:
   - Captured on each **CLOCK falling edge (1→0)**
   - D1 and D0 values at the falling edge represent the pixel

### Pixel Color Encoding

Each pixel is 2 bits (D1, D0):
- `D1=0, D0=0` → Value 0 → **White**
- `D1=0, D0=1` → Value 1 → **Light Gray**
- `D1=1, D0=0` → Value 2 → **Dark Gray**
- `D1=1, D0=1` → Value 3 → **Black**

## Output Format

The annotated CSV adds a new `Comment` column with timing annotations:

```csv
Time [s],VSYNC,HSYNC,CLOCK,DATA_1,DATA_0,Comment
0.547514636,1,1,0,0,0,START OF LINE 1
0.547516184,1,1,1,0,0,
0.547516296,1,1,0,0,0,
0.547518088,1,0,0,0,0,
0.547518220,1,0,1,0,0,"PIXEL 0: White (D1=0, D0=0, value=0)"
0.547518328,1,0,0,0,0,"PIXEL 1: White (D1=0, D0=0, value=0)"
0.547518452,1,0,1,0,0,
0.547518568,1,0,0,0,0,"PIXEL 2: White (D1=0, D0=0, value=0)"
```

### Annotation Format

**Scanline Start:**
```
START OF LINE <line_number>
```

**Pixel Data:**
```
PIXEL <position>: <Color> (D1=<bit>, D0=<bit>, value=<0-3>)
```

## Example Output

Processing `sample_data.csv`:
```
============================================================
Game Boy Camera CSV Annotator
============================================================
Reading: sample_data.csv
Writing: sample_data_annotated.csv

Processed 10,000 rows... (30 scanlines, 4705 pixels)
Processed 20,000 rows... (60 scanlines, 9598 pixels)
Processed 30,000 rows... (91 scanlines, 14515 pixels)
Processed 40,000 rows... (121 scanlines, 19313 pixels)

============================================================
ANNOTATION COMPLETE
============================================================
Total rows processed: 47,923
Scanlines marked: 144
Pixels annotated: 23041
Average pixels per scanline: 160.0

Saved: sample_data_annotated.csv
```

## Statistics

For a complete Game Boy Camera frame (144 scanlines):
- **Expected scanlines**: 144
- **Expected pixels per scanline**: 160
- **Total pixels per frame**: 23,040 (144 × 160)

The script validates the capture by calculating the average pixels per scanline, which should be exactly 160.0 for a perfect capture.

## Use Cases

1. **Debugging logic analyzer captures**: Verify timing protocol is correct
2. **Understanding signal timing**: See exactly when pixels are captured
3. **Analyzing problematic frames**: Find timing issues or glitches
4. **Documentation**: Create annotated examples for protocol documentation

## Requirements

- Python 3.6 or later
- Standard library only (no external dependencies)

## Related Files

- `Form1.cs`: C# implementation of the same timing protocol
- `TIMING_PROTOCOL.md`: Detailed timing protocol documentation
- `sample_data.csv`: Example input file
- `sample_data_annotated.csv`: Example output file

## Notes

- The script processes data sequentially and maintains state across rows
- Progress updates are shown every 10,000 rows for large files
- The timing protocol matches the C# decoder implementation exactly
- All 144 scanlines of a full frame will be annotated
