# Builds GUI/Textures/fleetlivery_board.png, the photographic wooden board behind the panel.
#
# Sources (both CC0, Poly Haven, https://polyhaven.com):
#   wood:  "Wood Floor Deck" by Dimitrios Savva      -> wood_floor_deck_diff_2k.jpg, wood_floor_deck_ao_2k.jpg
#   nails: "Rusty Metal 03"                           -> rusty_metal_03_diff_2k.jpg
# Download those three files into one folder, then run:
#     python make_board.py <folder with the downloads> [width height]
#
# The board is baked at twice the panel size (372x702 -> 744x1404) so it stays sharp on 4K screens.
import os, sys
import numpy as np
from PIL import Image, ImageFilter

SRC = sys.argv[1] if len(sys.argv) > 1 else '.'
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'GUI', 'Textures', 'fleetlivery_board.png')
W, H = (int(sys.argv[2]), int(sys.argv[3])) if len(sys.argv) > 3 else (744, 1404)
rng = np.random.default_rng(7)

def load(name):
    return np.asarray(Image.open(os.path.join(SRC, name)).convert('RGB'), dtype=np.float32) / 255.0

wood = load('wood_floor_deck_diff_2k.jpg')
ao = load('wood_floor_deck_ao_2k.jpg')[..., :1]
rust = load('rusty_metal_03_diff_2k.jpg')

# --- planks -----------------------------------------------------------------
# The photo tiles, so it can be rolled freely. Find the seams (dark rows) to know where the planks are.
Y0 = 40
src = np.roll(wood * (0.55 + 0.45 * ao), -Y0, axis=0)
rows = src[:H + 200, :, :].mean(axis=(1, 2))
seams = [y for y in range(6, H + 190) if rows[y] == rows[y - 6:y + 7].min() and rows[y] < np.median(rows) * 0.8]
merged = []
for y in seams:
    if not merged or y - merged[-1] > 60:
        merged.append(y)
seams = [y for y in merged if y < H]
bounds = [0] + seams + [H]

board = src[:H, :W].copy()
nails = []
for i in range(len(bounds) - 1):
    top, bot = bounds[i] + 5, bounds[i + 1] - 5
    if bot - top < 60:
        continue
    # butt joint: the plank on the right of it comes from another part of the photo
    jx = int(rng.integers(260, W - 260))
    shift = int(rng.integers(500, 1400))
    # only the plank face is swapped, so the seams above and below stay continuous
    board[top:bot, jx:W] = np.roll(src, -shift, axis=1)[top:bot, jx:W]
    board[top:bot, jx - 2:jx + 2] *= 0.18          # the gap
    board[top:bot, jx + 2:jx + 4] *= 0.75          # its shadowed edge
    board[top:bot, jx - 4:jx - 2] *= 1.12          # the lit edge
    mid = (top + bot) // 2
    for x in (34, W - 34, jx - 24, jx + 24):
        nails.append((x + int(rng.integers(-3, 4)), mid + int(rng.integers(-4, 5))))

# --- grade: a darker, older ship's wood so light text reads on it -------------
board = np.clip(board, 0, 1) ** 1.25
board *= np.array([0.88, 0.76, 0.66], dtype=np.float32)
lum = board.mean(axis=2, keepdims=True)
board = lum + (board - lum) * 0.85                 # a touch less saturated

# --- nails: forged iron heads, shaded as small domes ----------------------------
yy, xx = np.mgrid[-24:25, -24:25].astype(np.float32)
rust_small = np.asarray(Image.fromarray((rust * 255).astype(np.uint8)).resize((512, 512), Image.LANCZOS), dtype=np.float32) / 255.0

def blur(a, r):
    return np.asarray(Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(r)), dtype=np.float32) / 255.0

for (cx, cy) in nails:
    R = 12.5 + rng.uniform(-0.8, 0.8)
    ang = np.arctan2(yy, xx)
    # hand forged: not a perfect circle
    wob = 1 + 0.06 * np.sin(4 * ang + rng.uniform(0, 6.28)) + 0.04 * np.sin(7 * ang + rng.uniform(0, 6.28))
    d = np.sqrt(xx ** 2 + yy ** 2) / (R * wob)
    sl = np.s_[cy - 24:cy + 25, cx - 24:cx + 25]
    area = board[sl]

    # rust bleeding into the wood, mostly downwards
    stain = np.exp(-((xx / (R * 1.9)) ** 2 + (np.maximum(yy - 4, 0) / (R * 2.6)) ** 2 + (np.minimum(yy, 0) / (R * 1.6)) ** 2))
    stain *= 0.55 * (0.7 + 0.3 * blur(rng.random(xx.shape).astype(np.float32), 1.5))
    area *= 1 - stain[..., None] * np.array([0.35, 0.50, 0.62])
    # countersink and contact shadow
    ring = np.exp(-((d - 1.08) / 0.12) ** 2)
    shadow = blur(np.clip(1.25 - np.sqrt((xx - 2.5) ** 2 + (yy - 3) ** 2) / R, 0, 1), 2.5)
    area *= 1 - 0.55 * shadow[..., None] - 0.45 * ring[..., None]

    # the head itself
    ox, oy = int(rng.integers(0, 460)), int(rng.integers(0, 460))
    tex = rust_small[oy:oy + 49, ox:ox + 49]
    tl = tex.mean(axis=2, keepdims=True)
    rusty = np.clip((tex[..., :1] - tex[..., 2:3]) * 2.5, 0, 1)                 # where the photo is orange
    iron = (0.10 + 0.22 * tl) * np.array([0.95, 0.92, 0.90]) * (1 - rusty) + tex * np.array([0.62, 0.38, 0.22]) * rusty
    nz = np.sqrt(np.clip(1 - np.minimum(d, 1) ** 2, 0, 1)) * 0.75 + 0.25
    nx, ny = xx / (R * wob) * 0.85, yy / (R * wob) * 0.85
    L = np.array([-0.5, -0.6, 0.62]); L /= np.linalg.norm(L)
    lam = np.clip(nx * L[0] + ny * L[1] + nz * L[2], 0, 1)
    spec = lam ** 18
    hammer = blur(rng.random(xx.shape).astype(np.float32), 0.8) - 0.5        # hammer marks
    head = iron * (0.25 + 1.05 * lam[..., None]) + (0.22 * spec * (1 - rusty[..., 0]) + 0.05 * hammer)[..., None]
    mask = np.clip((1 - d) * R / 1.2, 0, 1)[..., None]                        # soft 1px edge
    area[:] = area * (1 - mask) + head * mask
    board[sl] = area

# --- age: an old, weathered deck. Most of the saturation gone, a grey-brown cast, same brightness ----
lum = (0.2126 * board[..., 0] + 0.7152 * board[..., 1] + 0.0722 * board[..., 2])[..., None]
board = lum + (board - lum) * 0.38
board = board * np.array([1.0, 0.99, 0.95])

# --- frame: darker at the edges, like an old varnished board ----------------------
vy = np.linspace(-1, 1, H)[:, None]; vx = np.linspace(-1, 1, W)[None, :]
edge = np.clip(np.maximum(np.abs(vx) * W, np.abs(vy) * H) - (np.minimum(W, H) - 90), 0, None) / 90
vign = 1 - 0.30 * (vx ** 2 * 0.6 + vy ** 2 * 0.4) - 0.35 * np.clip(edge, 0, 1) ** 1.5
board *= vign[..., None]

# Texture.LoadTextureFromPath hands the PNG to the UI with red and blue swapped,
# so the file is stored as BGR to come out right in game.
board = board[..., ::-1]
img = Image.fromarray((np.clip(board, 0, 1) * 255 + 0.5).astype(np.uint8), 'RGB')
os.makedirs(os.path.dirname(OUT), exist_ok=True)
img.save(OUT, optimize=True)
print('planks:', len(bounds) - 1, 'nails:', len(nails), '->', os.path.normpath(OUT))
