# The HaulHop UI sprite set. White (paper: grey) on transparent; Unity tints them in USS. Fixed seeds: a rerun draws the same sprites.
def draw_all():
    # Buttons: dark cut-out label plates with a torn edge and a dashed stitch line, three variants so neighbours differ.
    for i, (seed, tear) in enumerate([(11, 3.0), (23, 4.0), (37, 2.5)]):
        paper_board("Plate_Button_" + "ABC"[i], 768, 192, seed, margin=24, tear=tear, base=255, grain=(0, 4),
                    outline=False, stitch=(22, 150))
    # Boards: torn paper sheets with a pen outline: the panel (settings, credits, main buttons) and the quit card.
    paper_board("Paper_Panel", 1024, 1280, 5)
    paper_board("Paper_Card", 1024, 768, 41)
    pen_line("Line_Underline", 768, 56, 9, [18, 38], size=7)
    pen_line("Line_Divider", 768, 28, 13, [14], size=4)
    pen_line("Slider_Track", 512, 48, 17, [24], size=6, tick_every=32, tick_len=18)  # baseline in the middle: fill and handle centre on it
    sprite("Slider_Knob", 112, 112, lambda d, n, v: blob(n, v, 56, 56, 46, 3))
    sprite("Toggle_Box", 112, 112, lambda d, n, v: [
        line_stroke(n, v, [(22, 24), (92, 20), (90, 90), (20, 92), (22, 22)], 12, 5)])
    sprite("Toggle_Check", 112, 112, lambda d, n, v: [
        line_stroke(n, v, [(24, 58), (46, 84), (92, 22)], 16, 7, p=(0.9, 1.0, 0.5))])
    # Icons, 128 px.
    sprite("Icon_Dropdown", 128, 128, lambda d, n, v: [
        line_stroke(n, v, [(24, 44), (64, 88), (104, 44)], 20, 6, p=(0.9, 1, 0.8))])
    sprite("Icon_Play", 128, 128, lambda d, n, v: [
        line_stroke(n, v, [(40, 22), (104, 64), (40, 106), (42, 24)], 18, 3, p=(0.9, 1, 0.9)),
        line_stroke(n, v, [(52, 44), (84, 64), (52, 86)], 20, 5, p=(0.9, 1, 0.9))])
    def gear(d, n, v):
        for k in range(8):
            a = math.pi * 2 * k / 8
            line_stroke(n, v, [(64 + 38 * math.cos(a), 64 + 38 * math.sin(a)), (64 + 54 * math.cos(a), 64 + 54 * math.sin(a))], 20, 40 + k, p=(1, 1, 1))
        line_stroke(n, v, [(64 + 38 * math.cos(2 * math.pi * i / 24), 64 + 38 * math.sin(2 * math.pi * i / 24)) for i in range(25)], 18, 50, p=(1, 1, 1))
    sprite("Icon_Settings", 128, 128, gear)
    def credits(d, n, v):
        for k, y in enumerate([34, 64, 94]):
            blob(n, v, 24, y, 9, 60 + k)
            line_stroke(n, v, [(48, y), (110, y + 1)], 12, 70 + k, p=(0.9, 1, 0.7))
    sprite("Icon_Credits", 128, 128, credits)
    def quit_icon(d, n, v):
        line_stroke(n, v, [(54, 22), (22, 24), (20, 104), (54, 106)], 14, 80, p=(0.9, 1, 0.9))
        line_stroke(n, v, [(46, 64), (108, 64)], 14, 81, p=(0.9, 1, 0.8))
        line_stroke(n, v, [(84, 38), (110, 64), (84, 90)], 14, 82, p=(0.9, 1, 0.8))
    sprite("Icon_Quit", 128, 128, quit_icon)
    def player(d, n, v):
        blob(n, v, 64, 42, 24, 90)
        line_stroke(n, v, [(24, 108), (30, 84), (64, 76), (98, 84), (104, 108)], 22, 91, p=(1, 1, 1))
    sprite("Icon_Player", 128, 128, player)

draw_all()


# Logo: drawn from the heading font (Bungee) so it matches the screens; needs FONT_PATH from run_ui.py. "HAUL" and "HOP" are
# separate sprites at the same scale (they get different tints), each with its own dark shadow sprite.
def draw_logo():
    from PyQt5.QtGui import QFontDatabase, QFont, QPainterPath
    from PyQt5.QtCore import QPointF
    fid = QFontDatabase.addApplicationFont(FONT_PATH)
    fam = QFontDatabase.applicationFontFamilies(fid)[0]
    f = QFont(fam); f.setPixelSize(250)
    def glyph_polys(text):
        path = QPainterPath(); path.addText(QPointF(0, 0), f, text)
        return path.boundingRect(), path.toSubpathPolygons()
    ref = glyph_polys("HAUL")[0]
    sx = 900.0 / ref.width()
    pad = 70
    def placed(text):
        r, subs = glyph_polys(text)
        polys = [[((p.x() - r.x()) * sx + pad, (p.y() - r.y()) * sx + pad) for p in poly] for poly in subs]
        return polys, int(r.width() * sx + pad * 2), int(r.height() * sx + pad * 2)
    def inside_all(polys, x, y):
        return sum(1 for poly in polys if inside(poly, x, y)) % 2 == 1
    def fill(n, polys, brush_size, step, seed, margin=0):
        rs = random.Random(seed)
        flat = [pt for poly in polys for pt in poly]
        ys = [p[1] for p in flat]; xs = [p[0] for p in flat]
        y = min(ys) + 5
        while y < max(ys):
            cur = []
            x = min(xs)
            while x <= max(xs) + 4:
                if inside_all(polys, x, y): cur.append((x, y + wob(rs, 1.0)))
                elif cur:
                    if len(cur) > 1: stroke(n, [cur[0], cur[-1]], p0=0.8, pmid=1.0, p1=0.8, jitter=0.3, seed=int(y))
                    cur = []
                x += 3
            y += step
    def word(text, name, seed):
        polys, w, h = placed(text)
        def draw(d, n, v):
            brush(v, INK7, size=14, opacity=1.0, color=WHITE)
            fill(n, polys, 14, 7, seed)
            brush(v, INK3, size=6, opacity=1.0, color=WHITE)
            for poly in polys:
                stroke(n, poly + [poly[0]], p0=1.0, pmid=1.0, p1=1.0, jitter=0.4, seed=7)
        sprite(name, w, h, draw)
        # Shadow: the word's outline drawn with a fat dry brush, so a dark smear surrounds the lettering.
        def shadow(d, n, v):
            brush(v, DRY, size=46, opacity=1.0, color=WHITE)
            for poly in polys:
                stroke(n, poly + [poly[0]], p0=1.0, pmid=1.0, p1=1.0, jitter=3.0, seed=3)
            fill(n, polys, 46, 22, 8)
        sprite(name + "_Shadow", w, h, shadow)
    word("HAUL", "Logo_Haul", 4)
    word("HOP", "Logo_Hop", 6)
draw_logo()

# Vehicle icons for the lobby cards and the in-game hints: side view, facing right, 384x256, white on transparent.
def draw_vehicles():
    def ring(cx, cy, r, seed, size=16):
        return lambda n, v: line_stroke(n, v, [(cx + r * math.cos(2 * math.pi * i / 22 + 0.3), cy + r * math.sin(2 * math.pi * i / 22 + 0.3)) for i in range(24)], size, seed, p=(1, 1, 1))
    def truck(d, n, v):
        line_stroke(n, v, [(24, 176), (360, 172)], 14, 101, p=(0.9, 1, 0.8))                              # chassis
        line_stroke(n, v, [(246, 172), (248, 96), (298, 94), (338, 134), (356, 138), (358, 172)], 14, 102, p=(0.9, 1, 0.8))  # cab
        line_stroke(n, v, [(266, 112), (292, 112), (318, 136), (266, 136), (266, 114)], 10, 103, p=(0.9, 1, 0.8))             # window
        line_stroke(n, v, [(40, 154), (236, 152)], 12, 104, p=(0.8, 1, 0.8))                                # flatbed
        blob(n, v, 120, 146, 14, 105)                                                                       # crane turntable
        line_stroke(n, v, [(120, 142), (176, 70), (214, 44)], 16, 106, p=(0.9, 1, 0.9))                     # boom
        line_stroke(n, v, [(214, 48), (216, 112)], 7, 107, p=(0.9, 1, 0.9))                                 # cable
        line_stroke(n, v, [(198, 114), (234, 114), (230, 126), (202, 126), (198, 116)], 10, 108, p=(0.9, 1, 0.9))             # magnet
        for k, cx in enumerate((84, 154, 294)):
            ring(cx, 190, 30, 110 + k)(n, v)
            blob(n, v, cx, 190, 8, 120 + k)
    sprite("Icon_Truck", 384, 256, truck)
    def buggy(d, n, v):
        line_stroke(n, v, [(54, 166), (98, 142), (206, 140), (262, 156), (328, 164), (332, 190), (56, 190), (54, 168)], 14, 131, p=(0.9, 1, 0.8))  # body
        line_stroke(n, v, [(120, 142), (146, 84), (226, 82), (252, 150)], 12, 132, p=(0.9, 1, 0.8))         # roll cage
        line_stroke(n, v, [(146, 84), (150, 142)], 9, 133, p=(0.9, 1, 0.8))
        line_stroke(n, v, [(176, 112), (214, 110)], 9, 134, p=(0.9, 1, 0.8))                                 # seat
        for k, cx in enumerate((104, 276)):
            ring(cx, 202, 42, 140 + k, size=18)(n, v)
            ring(cx, 202, 18, 150 + k, size=10)(n, v)
            blob(n, v, cx, 202, 7, 160 + k)
    sprite("Icon_Buggy", 384, 256, buggy)
draw_vehicles()

result = results
