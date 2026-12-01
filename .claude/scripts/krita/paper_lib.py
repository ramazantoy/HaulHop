# Paper boards, plates and pen lines for the UI sprite set, sent to the Krita bridge after ui_lib.py. No brush texture: a sheet is
# built pixel by pixel (torn, wobbling edge, soft grain), then outlined with a pen; lines are plain pen strokes. The sprite is grey, not white: Unity's
# cream tint multiplies it, so the grain stays visible and the dark outline turns dark brown.
PAPER_BASE = 236  # grey level of the sheet; the grain varies around it
INK_LINE = (28, 28, 30)

def paper_board(name, w, h, seed, margin=26, tear=7.0, base=PAPER_BASE, grain=(26, 12), outline=True, stitch=None):
    """A torn sheet. outline: pen contour on the edge. stitch: (inset, grey) draws a dashed inner line like a stitched label."""
    def draw(doc, node, view):
        rs = random.Random(seed)

        def edge(length):
            """A tear along one edge: slow waves, a random walk and now and then a nibbled notch."""
            phase = [rs.uniform(0, 6.28) for _ in range(2)]
            walk = 0.0
            out = []
            for i in range(length):
                walk = (walk + rs.uniform(-0.6, 0.6)) * 0.93
                notch = rs.uniform(0, 4.0) if rs.random() < 0.04 else 0.0
                out.append(max(0.0, tear * 0.5 * (math.sin(i / 37.0 + phase[0]) + 0.6 * math.sin(i / 11.0 + phase[1]) + 1.6) + walk * 1.6 + notch))
            return out

        top, bottom, left, right = edge(w), edge(w), edge(h), edge(h)
        cell = 8
        grid = [[rs.random() for _ in range(w // cell + 2)] for _ in range(h // cell + 2)]
        buf = bytearray(w * h * 4)
        for y in range(h):
            gy, fy = y // cell, (y % cell) / cell
            r0, r1 = grid[gy], grid[gy + 1]
            x0 = int(max(0, margin + left[y]))
            x1 = int(min(w - 1, w - 1 - margin - right[y]))
            for x in range(x0, x1 + 1):
                if y < margin + top[x] or y > h - 1 - margin - bottom[x]:
                    continue
                gx, fx = x // cell, (x % cell) / cell
                low = (r0[gx] * (1 - fx) + r0[gx + 1] * fx) * (1 - fy) + (r1[gx] * (1 - fx) + r1[gx + 1] * fx) * fy
                g = max(0, min(255, int(base + (low - 0.5) * grain[0] + (rs.random() - 0.5) * grain[1])))
                i = (y * w + x) * 4
                buf[i] = buf[i + 1] = buf[i + 2] = g
                buf[i + 3] = 255
        node.setPixelData(bytes(buf), 0, 0, w, h)

        def ring(offset):
            xs = range(margin + 14, w - margin - 14, 6)
            ys = range(margin + 14, h - margin - 14, 6)
            pts = ([(x, margin + top[x] + offset) for x in xs]
                   + [(w - 1 - margin - right[y] - offset, y) for y in ys]
                   + [(x, h - 1 - margin - bottom[x] - offset) for x in reversed(xs)]
                   + [(margin + left[y] + offset, y) for y in reversed(ys)])
            return pts + [pts[0]]

        if outline:
            # A few pixels inside the tear so the line is not clipped by the sheet.
            pts = ring(4)
            brush(view, INK3, size=7, opacity=1.0, color=INK_LINE)
            stroke(node, pts, p0=1.0, pmid=1.0, p1=1.0, jitter=0.9, seed=seed)
            brush(view, INK3, size=4, opacity=0.8, color=INK_LINE)
            stroke(node, [(x + 5, y + 5) for x, y in pts], p0=0.9, pmid=1.0, p1=0.9, jitter=1.4, seed=seed + 1)
        if stitch:
            inset, grey = stitch
            pts = ring(inset)
            brush(view, INK3, size=4, opacity=1.0, color=(grey, grey, grey))
            for i in range(0, len(pts) - 3, 5):
                stroke(node, pts[i:i + 3], p0=1.0, pmid=1.0, p1=1.0, jitter=0.3, seed=seed + i)
    sprite(name, w, h, draw)


def pen_line(name, w, h, seed, rows, size=6, tick_every=0, tick_len=0):
    """Plain pen lines (white), slightly wobbling; with tick_every the lines get short ticks like a ruler."""
    def draw(doc, node, view):
        brush(view, INK3, size=size, opacity=1.0, color=WHITE)
        for k, y in enumerate(rows):
            pts = [(x, y + 1.3 * math.sin(x / 47.0 + k * 2)) for x in range(16, w - 16, 8)]
            stroke(node, pts, p0=1.0, pmid=1.0, p1=1.0, jitter=0.5, seed=seed + k)
        if tick_every:
            brush(view, INK3, size=max(3, size - 2), opacity=1.0, color=WHITE)
            for k, x in enumerate(range(24, w - 24, tick_every)):
                y = rows[0]
                stroke(node, [(x, y), (x + 0.5, y - tick_len)], p0=1.0, pmid=1.0, p1=1.0, jitter=0.4, seed=seed + 50 + k)
    sprite(name, w, h, draw)
