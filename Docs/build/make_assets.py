# -*- coding: utf-8 -*-
"""
麻将素材生成器
1) 把 AI 生成的白底素材做透明通道处理（产品图抠底）
2) 程序化生成 34 张牌面 + 牌背 PNG（Unity 可直接导入）
3) 生成牌面总览图
"""
import os
from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = r"E:\Unity Project\TTMJ"
SRC = os.path.join(ROOT, "Assets", "Mahjong", "Art", "UI")
TILE_DIR = os.path.join(ROOT, "Assets", "Mahjong", "Art", "Tiles")
REF_DIR = os.path.join(ROOT, "Assets", "Mahjong", "Art", "Refs")
os.makedirs(TILE_DIR, exist_ok=True)
os.makedirs(REF_DIR, exist_ok=True)

KAI = r"C:\Windows\Fonts\simkai.ttf"
HEI = r"C:\Windows\Fonts\simhei.ttf"

IVORY_TOP = (252, 247, 233)
IVORY_BOT = (236, 224, 199)
EDGE_DARK = (196, 183, 158)
BLUE = (27, 58, 107)
RED = (178, 54, 42)
GREEN = (28, 118, 82)
DOT_RING = (26, 104, 90)


# ---------------------------------------------------------------- 通用工具
def rounded_mask(size, r):
    m = Image.new("L", size, 0)
    ImageDraw.Draw(m).rounded_rectangle([0, 0, size[0] - 1, size[1] - 1], r, fill=255)
    return m


def v_gradient(size, top, bot):
    g = Image.new("RGB", (1, size[1]))
    for y in range(size[1]):
        t = y / max(1, size[1] - 1)
        g.putpixel((0, y), tuple(int(top[i] + (bot[i] - top[i]) * t) for i in range(3)))
    return g.resize(size)


def paste_round(base, box, radius, fill_img):
    """把一张图按圆角矩形裁切后贴到 base 上"""
    w, h = box[2] - box[0], box[3] - box[1]
    m = rounded_mask((w, h), radius)
    base.paste(fill_img, box[:2], m)


# ---------------------------------------------------------------- 牌面绘制
TW, TH = 240, 330
R = 22

PIP_LAYOUT = {
    1: [[50, 50]],
    2: [[50, 28], [50, 72]],
    3: [[30, 25], [70, 25], [50, 73]],
    4: [[30, 30], [70, 30], [30, 70], [70, 70]],
    5: [[28, 28], [72, 28], [50, 50], [28, 72], [72, 72]],
    6: [[32, 22], [68, 22], [32, 50], [68, 50], [32, 78], [68, 78]],
    7: [[26, 26], [74, 26], [26, 50], [74, 50], [26, 74], [74, 74], [50, 50]],
    8: [[30, 16], [70, 16], [30, 38], [70, 38], [30, 62], [70, 62], [30, 84], [70, 84]],
    9: [[24, 22], [50, 22], [76, 22], [24, 50], [50, 50], [76, 50], [24, 78], [50, 78], [76, 78]],
}


def make_base():
    """牌基座：底部厚度 + 象牙面"""
    canvas = Image.new("RGBA", (TW + 12, TH + 16), (0, 0, 0, 0))
    sh = Image.new("RGBA", canvas.size, (0, 0, 0, 0))
    ImageDraw.Draw(sh).rounded_rectangle([6, 10, TW + 5, TH + 12], R + 2, fill=(30, 25, 18, 70))
    canvas = Image.alpha_composite(canvas, sh.filter(ImageFilter.GaussianBlur(4)))
    # 牌体
    body = Image.new("RGBA", (TW, TH + 8), (0, 0, 0, 0))
    ImageDraw.Draw(body).rounded_rectangle([0, 0, TW - 1, TH + 6], R, fill=EDGE_DARK + (255,))
    canvas.alpha_composite(body, (0, 0))
    face = v_gradient((TW, TH), IVORY_TOP, IVORY_BOT).convert("RGBA")
    d = ImageDraw.Draw(face)
    # 顶部高光 + 底部暗边
    d.rounded_rectangle([2, 2, TW - 3, TH - 3], R - 2, outline=(255, 255, 255, 210), width=2)
    d.rounded_rectangle([2, TH - 8, TW - 3, TH - 2], R - 4, fill=(214, 200, 173, 120))
    canvas.paste(face, (0, 0), rounded_mask((TW, TH), R))
    return canvas


def draw_dot(d, cx, cy, r, big=False):
    d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=DOT_RING)
    d.ellipse([cx - r + 4, cy - r + 4, cx + r - 4, cy + r - 4], fill=(248, 243, 230))
    d.ellipse([cx - r + 10, cy - r + 10, cx + r - 10, cy + r - 10], fill=DOT_RING)
    d.ellipse([cx - r + 16, cy - r + 16, cx + r - 16, cy + r - 16], fill=RED if big else (232, 226, 210))
    if big:
        d.ellipse([cx - 9, cy - 9, cx + 9, cy + 9], fill=(214, 176, 96))
    d.arc([cx - r + 2, cy - r + 2, cx + r - 2, cy + r - 2], 200, 340, fill=(255, 255, 255))


def tile_dots(n):
    img = make_base()
    d = ImageDraw.Draw(img)
    layout = PIP_LAYOUT[n]
    r = 54 if n == 1 else (40 if n <= 4 else (32 if n <= 6 else 26))
    for i, (x, y) in enumerate(layout):
        cx = TW * x / 100
        cy = 18 + (TH - 40) * (y - 12) / 80
        draw_dot(d, cx, cy, r, big=(n == 1))
    return img


def tile_bamboo(n):
    img = make_base()
    d = ImageDraw.Draw(img)
    if n == 1:
        # 幺鸡：扁平小雀
        cx, cy = TW / 2, TH / 2 + 6
        d.ellipse([cx - 52, cy - 24, cx + 34, cy + 52], fill=(34, 124, 88))       # 身
        d.ellipse([cx + 12, cy - 58, cx + 66, cy - 4], fill=(34, 124, 88))        # 头
        d.polygon([(cx + 64, cy - 30), (cx + 92, cy - 22), (cx + 64, cy - 12)], fill=(216, 142, 46))  # 喙
        d.ellipse([cx + 42, cy - 40, cx + 54, cy - 28], fill=(20, 20, 20))        # 眼
        d.ellipse([cx - 34, cy - 8, cx + 26, cy + 40], fill=(232, 214, 170))      # 翅
        d.arc([cx - 34, cy - 8, cx + 26, cy + 40], 200, 340, fill=(150, 120, 70), width=3)
        for i, dx in enumerate((-46, -30, -14)):                                   # 尾
            d.polygon([(cx + 8 + dx, cy + 34), (cx - 30 + dx, cy + 78), (cx + 16 + dx, cy + 52)],
                      fill=(34, 124, 88))
        d.line([(cx - 18, cy + 52), (cx - 18, cy + 74)], fill=(216, 142, 46), width=5)
        d.line([(cx + 6, cy + 52), (cx + 6, cy + 74)], fill=(216, 142, 46), width=5)
        return img

    layout = PIP_LAYOUT[n]
    stick_w = 26 if n <= 3 else (20 if n <= 6 else 15)
    stick_h = 116 if n <= 3 else (86 if n <= 6 else 64)
    for x, y in layout:
        cx = TW * x / 100
        cy = 18 + (TH - 40) * (y - 12) / 80
        box = [cx - stick_w / 2, cy - stick_h / 2, cx + stick_w / 2, cy + stick_h / 2]
        d.rounded_rectangle(box, stick_w / 2, fill=(32, 122, 86))
        d.rounded_rectangle([box[0] + 2, box[1] + 2, box[2] - 2, box[3] - 2], stick_w / 2 - 2,
                            fill=(52, 148, 106))
        mid = (box[1] + box[3]) / 2
        d.rounded_rectangle([box[0] + 1, mid - 4, box[2] - 1, mid + 4], 3, fill=(196, 62, 48))
        d.line([(box[0] + stick_w * .3, box[1] + 6), (box[0] + stick_w * .3, box[3] - 6)],
               fill=(150, 214, 176), width=2)
    return img


CN_NUM = "一二三四五六七八九"


def tile_wan(n):
    img = make_base()
    d = ImageDraw.Draw(img)
    f_big = ImageFont.truetype(KAI, 118)
    f_small = ImageFont.truetype(KAI, 96)
    s1 = CN_NUM[n - 1]
    s2 = "萬"
    # 上数字（蓝），下萬（红）
    bb = d.textbbox((0, 0), s1, font=f_big)
    d.text(((TW - (bb[2] - bb[0])) / 2 - bb[0], 34 - bb[1]), s1, font=f_big, fill=BLUE)
    bb2 = d.textbbox((0, 0), s2, font=f_small)
    d.text(((TW - (bb2[2] - bb2[0])) / 2 - bb2[0], 170 - bb2[1]), s2, font=f_small, fill=RED)
    return img


def tile_honor(code):
    img = make_base()
    d = ImageDraw.Draw(img)
    chars = {"z1": ("東", BLUE), "z2": ("南", BLUE), "z3": ("西", BLUE), "z4": ("北", BLUE),
             "z5": ("中", RED), "z6": ("發", GREEN)}
    if code == "z7":  # 白板：双框
        d.rounded_rectangle([34, 34, TW - 34, TH - 30], 12, outline=(52, 108, 88), width=7)
        d.rounded_rectangle([54, 54, TW - 54, TH - 50], 8, outline=(52, 108, 88), width=3)
        return img
    ch, color = chars[code]
    f = ImageFont.truetype(KAI, 150 if code in ("z5", "z6") else 138)
    bb = d.textbbox((0, 0), ch, font=f)
    d.text(((TW - (bb[2] - bb[0])) / 2 - bb[0], (TH - (bb[3] - bb[1])) / 2 - bb[1] - 6),
           ch, font=f, fill=color)
    return img


def tile_back():
    img = Image.new("RGBA", (TW + 12, TH + 16), (0, 0, 0, 0))
    sh = Image.new("RGBA", img.size, (0, 0, 0, 0))
    ImageDraw.Draw(sh).rounded_rectangle([6, 10, TW + 5, TH + 12], R + 2, fill=(20, 18, 14, 70))
    img = Image.alpha_composite(img, sh.filter(ImageFilter.GaussianBlur(4)))
    body = Image.new("RGBA", (TW, TH + 8), (0, 0, 0, 0))
    ImageDraw.Draw(body).rounded_rectangle([0, 0, TW - 1, TH + 6], R, fill=(18, 60, 46))
    img.alpha_composite(body, (0, 0))
    face = v_gradient((TW, TH), (30, 96, 74), (16, 62, 48)).convert("RGBA")
    d = ImageDraw.Draw(face)
    d.rounded_rectangle([10, 10, TW - 11, TH - 11], R - 8, outline=(198, 158, 84), width=3)
    d.rounded_rectangle([22, 22, TW - 23, TH - 23], R - 14, outline=(120, 190, 156, 90), width=2)
    # 暗纹：菱形网格
    for k in range(-TH, TW + TH, 26):
        d.line([(k, 30), (k + TH, TH + 30 - 60)], fill=(10, 46, 36, 60), width=2)
        d.line([(k, TH + 30 - 60), (k + TH, 30)], fill=(60, 140, 108, 40), width=1)
    img.paste(face, (0, 0), rounded_mask((TW, TH), R))
    return img


def label(img, text):
    out = Image.new("RGBA", (img.width, img.height + 26), (0, 0, 0, 0))
    out.alpha_composite(img, (0, 0))
    d = ImageDraw.Draw(out)
    f = ImageFont.truetype(HEI, 15)
    bb = d.textbbox((0, 0), text, font=f)
    d.text(((out.width - (bb[2] - bb[0])) / 2, img.height + 2), text, font=f, fill=(200, 200, 200))
    return out


def build_tiles():
    files = []
    for n in range(1, 10):
        p = os.path.join(TILE_DIR, f"万_{n}.png")
        tile_wan(n).save(p)
        files.append((p, f"萬{n}"))
    for n in range(1, 10):
        p = os.path.join(TILE_DIR, f"条_{n}.png")
        tile_bamboo(n).save(p)
        files.append((p, f"條{n}"))
    for n in range(1, 10):
        p = os.path.join(TILE_DIR, f"筒_{n}.png")
        tile_dots(n).save(p)
        files.append((p, f"筒{n}"))
    names = [("z1", "東"), ("z2", "南"), ("z3", "西"), ("z4", "北"),
             ("z5", "中"), ("z6", "發"), ("z7", "白")]
    for code, nm in names:
        p = os.path.join(TILE_DIR, f"字_{nm}.png")
        tile_honor(code).save(p)
        files.append((p, nm))
    pback = os.path.join(TILE_DIR, "牌背.png")
    tile_back().save(pback)
    files.append((pback, "牌背"))
    # 总览
    cols, pad = 9, 18
    cw, chh = TW + 12 + pad, TH + 16 + 26 + pad
    sheet = Image.new("RGBA", (cols * cw + pad, 5 * chh + pad), (26, 30, 28, 255))
    for i, (p, nm) in enumerate(files):
        r, c = i // cols, i % cols
        t = label(Image.open(p), nm)
        sheet.alpha_composite(t, (pad + c * cw, pad + r * chh))
    sheet.convert("RGB").save(os.path.join(REF_DIR, "牌面总览.png"))
    print("tiles:", len(files), "->", TILE_DIR)


# ---------------------------------------------------------------- 白底抠图
def white_to_alpha(src, dst, seeds=None, thresh=46, keep_shadow=True):
    im = Image.open(src).convert("RGBA")
    w, h = im.size
    if max(w, h) > 1100:
        k = 1100 / max(w, h)
        im = im.resize((int(w * k), int(h * k)), Image.LANCZOS)
        w, h = im.size
    pts = [(2, 2), (w - 3, 2), (2, h - 3), (w - 3, h - 3),
           (w // 2, 2), (w // 2, h - 3), (2, h // 2), (w - 3, h // 2)]
    if seeds:
        pts += [(int(x * w), int(y * h)) for x, y in seeds]
    for p in pts:
        try:
            ImageDraw.floodfill(im, p, (255, 255, 255, 0), thresh=thresh)
        except Exception:
            pass
    a = im.split()[3]
    # 收边 + 羽化，减少白边残留
    a = a.filter(ImageFilter.MinFilter(3)).filter(ImageFilter.GaussianBlur(1.1))
    im.putalpha(a)
    bbox = im.getbbox()
    if bbox:
        im = im.crop((max(0, bbox[0] - 6), max(0, bbox[1] - 6),
                      min(w, bbox[2] + 6), min(h, bbox[3] + 6)))
    im.save(dst)
    print("alpha:", os.path.basename(dst), im.size)


def build_alpha():
    jobs = [
        ("麻将牌_红中.png", "麻将牌_红中_透明.png", None),
        ("麻将牌_發.png", "麻将牌_發_透明.png", None),
        ("牌背.png", "牌背_透明.png", None),
        ("胡字特效.png", "胡字特效_透明.png", None),
        ("头像框.png", "头像框_透明.png", [(0.5, 0.5)]),
        ("段位徽章.png", "段位徽章_透明.png", None),
    ]
    for s, d, seeds in jobs:
        sp = os.path.join(SRC, s)
        if os.path.exists(sp):
            white_to_alpha(sp, os.path.join(SRC, d), seeds=seeds)


if __name__ == "__main__":
    build_tiles()
    build_alpha()
