"""Render the installer artwork in the player's own palette.

The installer pages are built from these bitmaps plus real (crisp, localisable)
text controls on top, so the images carry only the chrome: background, card,
accent bar and the app icon.

Palette taken from the running player (screenshot sampling):
    window background  #222226
    card / panel       #2a2a30
    border             #3c3c46
    accent             #5662f6
"""

from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter

ROOT = Path(r"D:\rizumu-0.1.1\Rizumu Win v0.2")
ICON = ROOT / "src" / "Rizumu" / "Assets" / "icon.png"
OUT = ROOT / "installer" / "ui"

PAGE = (420, 224)

BG = (34, 34, 38)
CARD = (42, 42, 48)
BORDER = (60, 60, 70)
ACCENT = (86, 98, 246)
GLOW = (86, 98, 246)

# The last row of the page gradient, which is what the strip under the buttons
# continues - see build_footer.
FOOTER = (26, 26, 30)


def vertical_gradient(size, top, bottom):
    w, h = size
    img = Image.new("RGB", size, top)
    d = ImageDraw.Draw(img)
    for y in range(h):
        t = y / max(h - 1, 1)
        d.line(
            [(0, y), (w, y)],
            fill=(
                round(top[0] + (bottom[0] - top[0]) * t),
                round(top[1] + (bottom[1] - top[1]) * t),
                round(top[2] + (bottom[2] - top[2]) * t),
            ),
        )
    return img


def rounded_mask(size, box, radius):
    mask = Image.new("L", size, 0)
    ImageDraw.Draw(mask).rounded_rectangle(box, radius=radius, fill=255)
    return mask


def build_page(logo_box, accent=True):
    img = vertical_gradient(PAGE, (38, 38, 43), (26, 26, 30))

    # A soft accent glow in the top-left corner, the same indigo the player uses
    # for the progress bar.
    glow = Image.new("RGB", PAGE, (0, 0, 0))
    gd = ImageDraw.Draw(glow)
    gd.ellipse((-150, -180, 230, 190), fill=GLOW)
    glow = glow.filter(ImageFilter.GaussianBlur(90))
    img = Image.blend(img, Image.blend(img, glow, 0.35), 0.30)

    d = ImageDraw.Draw(img)

    # Card.
    card = (10, 8, PAGE[0] - 10, PAGE[1] - 8)
    mask = rounded_mask(PAGE, card, 12)
    card_layer = Image.new("RGB", PAGE, CARD)
    img = Image.composite(card_layer, img, mask)

    d = ImageDraw.Draw(img)
    d.rounded_rectangle(card, radius=12, outline=BORDER, width=1)

    if accent:
        # Accent bar down the left edge of the card, inset so it reads as a
        # detail rather than a frame.
        d.rounded_rectangle((card[0] + 1, card[1] + 14, card[0] + 4, card[3] - 14), radius=2, fill=ACCENT)

    # Icon.
    if ICON.exists():
        logo = Image.open(ICON).convert("RGBA")
        logo = logo.resize((logo_box[2], logo_box[3]), Image.LANCZOS)
        img.paste(logo, (logo_box[0], logo_box[1]), logo)

    return img


def save_bmp(img, path):
    # 24-bit BMP: NSIS static bitmaps do not take alpha, so flatten first.
    img.convert("RGB").save(path, "BMP")


def build_footer(width=420, height=48):
    """The band under the page, where the wizard keeps its buttons.

    NSIS draws that strip itself and it stays light no matter what the page
    paints, so the strip is covered with a child window of its own. A single flat
    colour, matching the last row of the page artwork, because the corners left
    outside a button's rounded face are filled with exactly this colour and a
    gradient would not match there.
    """
    return Image.new("RGB", (width, height), FOOTER)


def build_install_page(width=420, height=224):
    """Background for the install page.

    Deliberately a single flat colour rather than a gradient: the status line on
    that page is rewritten for every file, so it has to erase itself with an
    opaque fill, and only a flat background can match it exactly.
    """
    return Image.new("RGB", (width, height), BG)


def main():
    OUT.mkdir(parents=True, exist_ok=True)

    page = build_page((28, 22, 46, 46))
    save_bmp(page, OUT / "page.bmp")

    footer = build_footer()
    save_bmp(footer, OUT / "footer.bmp")

    install = build_install_page()
    save_bmp(install, OUT / "install.bmp")

    print("wrote", OUT / "page.bmp", page.size)
    print("wrote", OUT / "footer.bmp", footer.size)
    print("wrote", OUT / "install.bmp", install.size)


if __name__ == "__main__":
    main()
