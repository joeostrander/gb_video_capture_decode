#!/usr/bin/env python3
"""
Game Boy Camera CSV Annotator

This script reads a CSV file containing logic analyzer data from a Game Boy Camera
and annotates it with comments showing:
- Scanline start markers (HSYNC rising edge 0→1: "START OF LINE") 
- Pixel colors for each captured pixel based on the timing protocol

Timing Protocol:
  - HSYNC rising edge (0→1): Marks "START OF LINE"
  - HSYNC falling edge (1→0): Captures first pixel on THIS line (same line where HSYNC falls)
  - Pixel 0: D1/D0 values from the line where HSYNC falls to 0
  - Pixels 1-159: Captured on each CLOCK falling edge (1→0)

The annotated CSV is saved with '_annotated' appended to the filename.

Usage: python annotate_csv.py <input_csv_file>
Example: python annotate_csv.py sample_data.csv
"""

import csv
import sys

input_file = 'sample_data.csv' if len(sys.argv) < 2 else sys.argv[1]
output_file = input_file.replace('.csv', '_annotated.csv')

print('=' * 60)
print('Game Boy Camera CSV Annotator')
print('=' * 60)
print('Reading:', input_file)
print('Writing:', output_file)
print()

with open(input_file, 'r') as inf, open(output_file, 'w', newline='') as outf:
    reader = csv.reader(inf)
    writer = csv.writer(outf)
    
    # Header
    header = next(reader)
    header.append('Comment')
    writer.writerow(header)
    
    # State
    hsync_last = '1'
    clk_last = '0'
    in_scanline = False
    pixel_x = 0
    line_num = 0
    total_pixels = 0
    row_count = 0
    
    # Process rows
    for row in reader:
        row_count += 1
        vsync, hsync, clk, d1, d0 = row[1], row[2], row[3], row[4], row[5]
        comment = ''
        
        # HSYNC rising edge - start of line
        if hsync == '1' and hsync_last == '0':
            line_num += 1
            comment = f'START OF LINE {line_num}'
            in_scanline = False
            pixel_x = 0
        
        # HSYNC falling edge - capture first pixel on this line!
        elif hsync == '0' and hsync_last == '1':
            in_scanline = True
            pixel_x = 0
            # Capture pixel 0 from this line where HSYNC falls
            pix_val = int(d1) * 2 + int(d0)
            colors = ['White', 'Light Gray', 'Dark Gray', 'Black']
            comment = f'PIXEL {pixel_x}: {colors[pix_val]} (D1={d1}, D0={d0}, value={pix_val})'
            pixel_x += 1
            total_pixels += 1
            clk_last = clk  # Initialize clock state
        
        # Remaining pixels on clock falling edge
        elif in_scanline and clk == '0' and clk_last == '1':
            pix_val = int(d1) * 2 + int(d0)
            colors = ['White', 'Light Gray', 'Dark Gray', 'Black']
            comment = f'PIXEL {pixel_x}: {colors[pix_val]} (D1={d1}, D0={d0}, value={pix_val})'
            pixel_x += 1
            total_pixels += 1
        
        hsync_last = hsync
        clk_last = clk
        row.append(comment)
        writer.writerow(row)
        
        # Progress indicator
        if row_count % 10000 == 0:
            print(f'Processed {row_count:,} rows... ({line_num} scanlines, {total_pixels} pixels)')

print()
print('=' * 60)
print('ANNOTATION COMPLETE')
print('=' * 60)
print(f'Total rows processed: {row_count:,}')
print(f'Scanlines marked: {line_num}')
print(f'Pixels annotated: {total_pixels}')
if line_num > 0:
    avg_pixels = total_pixels / line_num
    print(f'Average pixels per scanline: {avg_pixels:.1f}')
print()
print(f'Saved: {output_file}')
print()
