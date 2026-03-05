import csv
from pathlib import Path
from collections import Counter

def analyze_csv(path: Path, min_valid_lines: int = 120):
    rows = 0
    frames = 0
    hs_falls_total = 0
    clk_falls_total = 0
    vsync_rises = []
    line_counts = []
    invalid_vsync_spikes = []  # VSYNC rises that occur before a full frame worth of lines

    last_v = last_h = last_clk = None
    cur_hsync = 0
    cur_lines = 0

    with path.open() as f:
        rdr = csv.reader(f)
        header = next(rdr, None)
        for idx, row in enumerate(rdr, start=2):  # account for header line
            rows += 1
            v, h, c = row[1], row[2], row[3]

            if last_v == '0' and v == '1':
                # frame boundary on VSYNC rising edge
                frames += 1
                vsync_rises.append(idx)
                if cur_lines:
                    line_counts.append(cur_lines)
                    if cur_lines < min_valid_lines:
                        invalid_vsync_spikes.append((idx, cur_lines))
                cur_lines = 0
                cur_hsync = 0

            # HSYNC falling edge: counts a line start
            if last_h == '1' and h == '0':
                hs_falls_total += 1
                cur_lines += 1
                cur_hsync += 1

            # CLOCK falling edge: pixels within line
            if last_clk == '1' and c == '0':
                clk_falls_total += 1

            last_v, last_h, last_clk = v, h, c

    # push final segment
    if cur_lines:
        line_counts.append(cur_lines)

    print(f"file: {path.name}")
    print(f"rows: {rows}")
    valid_frames = frames - len(invalid_vsync_spikes)

    print(f"frames (VSYNC rises): {frames}")
    print(f"valid frames (>= {min_valid_lines} lines): {valid_frames}")
    print(f"hsync falls total: {hs_falls_total}")
    print(f"clock falls total: {clk_falls_total}")
    if line_counts:
        print(f"line counts per frame: min={min(line_counts)}, max={max(line_counts)}, avg={sum(line_counts)/len(line_counts):.2f}")
        # show a small histogram of line counts
        hist = Counter(line_counts)
        top = sorted(hist.items())
        print("line count histogram (value:count):", top[:12], "..." if len(top) > 12 else "")
    if invalid_vsync_spikes:
        print(f"invalid VSYNC spikes (<{min_valid_lines} lines): {len(invalid_vsync_spikes)}")
        print("  first 5 spike locations (line#, lines_before_spike):", invalid_vsync_spikes[:5])
    print(f"first 5 VSYNC rising edge line numbers: {vsync_rises[:5]}")
    if len(vsync_rises) > 5:
        print(f"last VSYNC rising edge line number: {vsync_rises[-1]}")

if __name__ == "__main__":
    import sys
    if len(sys.argv) < 2:
        print("usage: python analyze_capture.py <capture.csv> [min_valid_lines=120]")
        sys.exit(1)

    csv_path = Path(sys.argv[1])
    threshold = int(sys.argv[2]) if len(sys.argv) > 2 else 120
    analyze_csv(csv_path, threshold)
